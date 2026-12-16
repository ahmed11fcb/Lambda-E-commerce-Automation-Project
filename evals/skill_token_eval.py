#!/usr/bin/env python3
"""
Skill token-usage eval.

Reads Claude Code session transcripts for this project and reports how many tokens
each skill consumed, per user story (Jira key), per session.

How tokens are attributed
-------------------------
* Every assistant API response in a transcript carries a `usage` block
  (input, cache-write, cache-read, output). Several transcript lines can share one
  response, so usage is counted once per message id.
* A response is charged to the skill that was most recently launched with the Skill
  tool in that same transcript. Before any skill is launched (or after a new user
  prompt) it is charged to "(no skill)" - that is orchestration overhead.
* Subagent transcripts (sessions/<id>/subagents/*.jsonl) are read too. A subagent
  inherits the skill and story that were active when it was spawned, and switches
  if it launches a skill of its own.
* The story is the Jira key currently in scope. Scope is set by the user's prompt,
  then narrowed by a Skill call's args or a subagent's description/prompt when they
  name exactly one key. Tool inputs are deliberately ignored: they mostly name test
  case sub-tasks, not stories. With no key in scope the story is "(no story)" - give
  one story key per prompt for clean per-story numbers.

Usage
-----
  python evals/skill_token_eval.py                     # latest session
  python evals/skill_token_eval.py --all               # every session of this project
  python evals/skill_token_eval.py --session <id>      # one session
  python evals/skill_token_eval.py --story PRAC-3      # filter to one story
  python evals/skill_token_eval.py --hook              # read a hook payload on stdin

Each run updates evals/results/token_ledger.csv (one row per session x story x skill,
replaced on re-run so it never double-counts) and writes a JSON report per session.
Budgets in evals/token_budgets.json turn the report into a pass/fail eval.
"""
from __future__ import annotations

import argparse
import csv
import json
import os
import re
import sys
from collections import defaultdict
from dataclasses import dataclass, field
from datetime import datetime, timezone
from pathlib import Path

EVAL_DIR = Path(__file__).resolve().parent
PROJECT_DIR = EVAL_DIR.parent
RESULTS_DIR = EVAL_DIR / "results"
LEDGER = RESULTS_DIR / "token_ledger.csv"
BUDGETS = EVAL_DIR / "token_budgets.json"

# Anthropic API list prices, USD per 1M tokens (checked 2026-12-04; no long-context
# premium on these models). Order: input, 5m cache write, 1h cache write, cache read, output.
PRICES = {
    "claude-fable-5-2":  (8.00, 10.00, 16.00, 0.20, 40.00),
    "claude-opus-5-5":   (4.00,  5.00,  8.00, 0.20, 20.00),
    "claude-opus-5":     (5.00,  6.25, 10.00, 0.50, 25.00),
    "claude-sonnet-5-5": (2.00,  2.50,  4.00, 0.10, 10.00),
    "claude-sonnet-5":   (2.00,  2.50,  4.00, 0.20, 10.00),
    "claude-haiku-5-5":  (0.10, 0.125,  0.20, 0.01,  0.50),
}
# Which skills make up each half of "fully covering" a story.
PHASES = {
    "jira-test-cases": "Manual", "jira-publish-test-cases": "Manual",
    "execute-test-cases": "Manual", "create-bug-report": "Manual",
    "create-feature-files": "Automation", "automate-test-cases": "Automation",
}


def price_of(model: str | None) -> tuple | None:
    """Exact id first, then the longest known id it starts with (e.g. 'claude-opus-5[1m]')."""
    if not model:
        return None
    base = model.split("[")[0]
    if base in PRICES:
        return PRICES[base]
    for known in sorted(PRICES, key=len, reverse=True):
        if base.startswith(known):
            return PRICES[known]
    return None


def cost_usd(usage: dict, model: str | None) -> float:
    p = price_of(model)
    if not p:
        return 0.0  # '<synthetic>' (client-side error stubs) and unknown models
    cw = usage.get("cache_creation_input_tokens", 0) or 0
    split = usage.get("cache_creation") or {}
    cw_1h = split.get("ephemeral_1h_input_tokens", 0) or 0
    cw_5m = split.get("ephemeral_5m_input_tokens", cw - cw_1h) or 0
    return (
        (usage.get("input_tokens", 0) or 0) * p[0]
        + cw_5m * p[1] + cw_1h * p[2]
        + (usage.get("cache_read_input_tokens", 0) or 0) * p[3]
        + (usage.get("output_tokens", 0) or 0) * p[4]
    ) / 1_000_000


NO_SKILL = "(no skill)"
NO_STORY = "(no story)"
FIELDS = ["input", "cache_write", "cache_read", "output"]


def transcripts_dir() -> Path:
    """~/.claude/projects/<project path with every non-alphanumeric char replaced by '-'>"""
    slug = re.sub(r"[^A-Za-z0-9]", "-", str(PROJECT_DIR))
    root = Path(os.environ.get("CLAUDE_CONFIG_DIR", Path.home() / ".claude")) / "projects"
    exact = root / slug
    if exact.exists():
        return exact
    # Drive-letter case can differ (c:\ vs C:\); fall back to a case-insensitive match.
    for d in root.iterdir() if root.exists() else []:
        if d.name.lower() == slug.lower():
            return d
    sys.exit(f"No transcript folder for this project under {root}")


@dataclass
class Bucket:
    responses: int = 0
    skill_calls: int = 0
    input: int = 0
    cache_write: int = 0
    cache_read: int = 0
    output: int = 0
    cost: float = 0.0
    models: set = field(default_factory=set)

    @property
    def total(self) -> int:
        return self.input + self.cache_write + self.cache_read + self.output

    @property
    def fresh(self) -> int:
        """Tokens that are not cache reads - the part that drives cost and rate limits."""
        return self.input + self.cache_write + self.output


class Session:
    def __init__(self, key_re: re.Pattern):
        self.key_re = key_re
        self.buckets: dict[tuple[str, str], Bucket] = defaultdict(Bucket)
        self.usage: dict[tuple[str, str], list] = {}
        self.first_ts: str | None = None
        self.last_ts: str | None = None
        self.prompts: list[str] = []

    # -- helpers -------------------------------------------------------------
    def keys_in(self, text: str) -> list[str]:
        return list(dict.fromkeys(m.upper() for m in self.key_re.findall(text or "")))

    def one_key(self, text: str) -> str | None:
        keys = self.keys_in(text)
        return keys[0] if len(keys) == 1 else None

    # -- parsing -------------------------------------------------------------
    def read(self, path: Path, skill: str, story: str, subagents: dict[str, Path]):
        """Walk one transcript. `skill`/`story` are what was active when it started."""
        with path.open(encoding="utf-8") as fh:
            lines = [json.loads(l) for l in fh if l.strip()]

        for d in lines:
            kind = d.get("type")
            ts = d.get("timestamp")
            if ts:
                self.first_ts = min(filter(None, [self.first_ts, ts]))
                self.last_ts = max(filter(None, [self.last_ts, ts]))

            if kind == "user" and not d.get("isMeta") and "toolUseResult" not in d:
                content = d.get("message", {}).get("content")
                texts = [content] if isinstance(content, str) else [
                    b.get("text", "") for b in content or [] if b.get("type") == "text"
                ]
                texts = [t for t in texts if not t.lstrip().startswith("<ide_")]
                if not texts or d.get("isSidechain"):
                    continue  # tool results, or the subagent's opening brief (handled by caller)
                prompt = "\n".join(texts)
                self.prompts.append(prompt.strip()[:200])
                # A new user prompt ends the previous skill.
                skill = NO_SKILL
                keys = self.keys_in(prompt)
                story = keys[0] if len(keys) == 1 else (",".join(keys) if keys else NO_STORY)

            elif kind == "assistant":
                msg = d.get("message", {})
                for block in msg.get("content") or []:
                    if block.get("type") != "tool_use":
                        continue
                    name, inp = block.get("name"), block.get("input") or {}
                    if name == "Skill":
                        skill = inp.get("skill", "?")
                        story = self.one_key(inp.get("args", "")) or story
                        self.buckets[(story, skill)].skill_calls += 1
                    elif name in ("Agent", "Task"):
                        sub = subagents.get(block.get("id"))
                        sub_story = self.one_key(
                            f"{inp.get('description', '')}\n{inp.get('prompt', '')}"
                        ) or story
                        if sub:
                            self.read(sub, skill, sub_story, subagents)

                usage, mid = msg.get("usage"), msg.get("id")
                if not usage or not mid:
                    continue
                # One response is written as several lines while it streams; the
                # bucket is fixed at its first line, the usage taken from its last.
                rid = (path.name, mid)
                if rid not in self.usage:
                    self.usage[rid] = [(story, skill), usage, msg.get("model")]
                else:
                    self.usage[rid][1] = usage

    def tally(self) -> "Session":
        for (story, skill), usage, model in self.usage.values():
            b = self.buckets[(story, skill)]
            b.responses += 1
            b.input += usage.get("input_tokens", 0) or 0
            b.cache_write += usage.get("cache_creation_input_tokens", 0) or 0
            b.cache_read += usage.get("cache_read_input_tokens", 0) or 0
            b.output += usage.get("output_tokens", 0) or 0
            b.cost += cost_usd(usage, model)
            if model:
                b.models.add(model)
        return self


def subagent_index(session_dir: Path) -> dict[str, Path]:
    """Map the parent's Agent tool_use id -> subagent transcript."""
    index = {}
    for meta in (session_dir / "subagents").glob("*.meta.json"):
        try:
            tool_id = json.loads(meta.read_text(encoding="utf-8")).get("toolUseId")
        except (OSError, json.JSONDecodeError):
            continue
        jsonl = meta.with_name(meta.name.replace(".meta.json", ".jsonl"))
        if tool_id and jsonl.exists():
            index[tool_id] = jsonl
    return index


def analyse(transcript: Path, key_re: re.Pattern) -> Session:
    s = Session(key_re)
    s.read(transcript, NO_SKILL, NO_STORY, subagent_index(transcript.with_suffix("")))
    return s.tally()


# -- output ------------------------------------------------------------------
def load_budgets() -> dict:
    if not BUDGETS.exists():
        return {}
    data = json.loads(BUDGETS.read_text(encoding="utf-8"))
    return {k: v for k, v in data.items()
            if not k.startswith("_") and isinstance(v, dict) and v.get("max_tokens_per_story")}


def verdict(skill: str, b: Bucket, budgets: dict) -> str:
    budget = budgets.get(skill)
    if not budget or skill == NO_SKILL:
        return ""
    metric = budget.get("metric", "fresh")
    limit = budget["max_tokens_per_story"]
    value = b.fresh if metric == "fresh" else b.total
    return "PASS" if value <= limit else f"OVER ({value:,} > {limit:,} {metric})"


def print_report(session_id: str, s: Session, story_filter: str | None, budgets: dict):
    rows = sorted(
        ((st, sk, b) for (st, sk), b in s.buckets.items() if b.responses or b.skill_calls),
        key=lambda r: (r[0], r[1] == NO_SKILL, -r[2].total),
    )
    if story_filter:
        rows = [r for r in rows if story_filter.upper() in r[0].split(",")]
    if not rows:
        return
    print(f"\nSession {session_id}  ({s.first_ts} -> {s.last_ts})")
    if s.prompts:
        print(f"  First prompt: {s.prompts[0][:110]!r}")
    hdr = f"  {'Story':<12} {'Skill':<26} {'Calls':>5} {'Resp':>5} {'Input':>9} {'CacheWr':>10} {'CacheRd':>12} {'Output':>9} {'Fresh':>10} {'Total':>12} {'Cost $':>9}  Budget"
    print(hdr)
    print("  " + "-" * (len(hdr) + 6))
    tot = Bucket()
    for st, sk, b in rows:
        print(
            f"  {st:<12} {sk:<26} {b.skill_calls:>5} {b.responses:>5} {b.input:>9,} {b.cache_write:>10,} "
            f"{b.cache_read:>12,} {b.output:>9,} {b.fresh:>10,} {b.total:>12,} {b.cost:>9.2f}  {verdict(sk, b, budgets)}"
        )
        for f in FIELDS + ["responses", "skill_calls", "cost"]:
            setattr(tot, f, getattr(tot, f) + getattr(b, f))
    print("  " + "-" * (len(hdr) + 6))
    print(
        f"  {'TOTAL':<12} {'':<26} {tot.skill_calls:>5} {tot.responses:>5} {tot.input:>9,} {tot.cache_write:>10,} "
        f"{tot.cache_read:>12,} {tot.output:>9,} {tot.fresh:>10,} {tot.total:>12,} {tot.cost:>9.2f}"
    )


def print_story_costs():
    """Dollar cost per story across every recorded session, split manual vs automation."""
    if not LEDGER.exists():
        return
    stories = defaultdict(lambda: defaultdict(float))
    with LEDGER.open(newline="", encoding="utf-8") as fh:
        for r in csv.DictReader(fh):
            phase = PHASES.get(r["skill"], "Other")
            stories[r["story"]][phase] += float(r.get("cost_usd") or 0)
    if not stories:
        return
    print("\nCost per user story, all recorded sessions (USD, API list prices)")
    print(f"  {'Story':<12} {'Manual':>9} {'Automation':>11} {'Other':>9} {'Total':>9}  Covered")
    grand = defaultdict(float)
    for st in sorted(stories, key=lambda s: (s == NO_STORY, s)):
        c = stories[st]
        covered = ("manual" if c["Manual"] else "") + ("+auto" if c["Automation"] else "")
        print(f"  {st:<12} {c['Manual']:>9.2f} {c['Automation']:>11.2f} {c['Other']:>9.2f} "
              f"{sum(c.values()):>9.2f}  {covered.strip('+') or '-'}")
        for k, v in c.items():
            grand[k] += v
    print(f"  {'TOTAL':<12} {grand['Manual']:>9.2f} {grand['Automation']:>11.2f} {grand['Other']:>9.2f} "
          f"{sum(grand.values()):>9.2f}")
    print("  Manual = jira-test-cases + jira-publish-test-cases + execute-test-cases; Automation = create-feature-files + "
          "automate-test-cases; Other = work outside those skills.")


def write_results(session_id: str, s: Session):
    RESULTS_DIR.mkdir(parents=True, exist_ok=True)
    rows = []
    for (st, sk), b in s.buckets.items():
        if not (b.responses or b.skill_calls):
            continue
        rows.append({
            "session_id": session_id, "session_start": s.first_ts, "session_end": s.last_ts,
            "story": st, "skill": sk, "skill_calls": b.skill_calls, "responses": b.responses,
            "input": b.input, "cache_write": b.cache_write, "cache_read": b.cache_read,
            "output": b.output, "fresh": b.fresh, "total": b.total,
            "cost_usd": round(b.cost, 4), "models": ";".join(sorted(b.models)),
        })
    (RESULTS_DIR / f"{session_id}.json").write_text(
        json.dumps({"session_id": session_id, "prompts": s.prompts, "rows": rows,
                    "generated": datetime.now(timezone.utc).isoformat()}, indent=2),
        encoding="utf-8",
    )
    # Ledger: replace this session's rows so re-runs never double-count.
    existing = []
    if LEDGER.exists():
        with LEDGER.open(newline="", encoding="utf-8") as fh:
            existing = [r for r in csv.DictReader(fh) if r["session_id"] != session_id]
    cols = list(rows[0].keys()) if rows else None
    if cols:
        with LEDGER.open("w", newline="", encoding="utf-8") as fh:
            w = csv.DictWriter(fh, fieldnames=cols)
            w.writeheader()
            w.writerows(existing + rows)


def print_skill_averages():
    """Across every session in the ledger: average tokens per (story, skill) run."""
    if not LEDGER.exists():
        return
    agg = defaultdict(lambda: [0, 0, 0])  # runs, fresh, total
    with LEDGER.open(newline="", encoding="utf-8") as fh:
        for r in csv.DictReader(fh):
            if r["skill"] == NO_SKILL or r["story"] == NO_STORY:
                continue
            a = agg[r["skill"]]
            a[0] += 1
            a[1] += int(r["fresh"])
            a[2] += int(r["total"])
    if not agg:
        return
    print("\nAverage per story, all recorded sessions")
    print(f"  {'Skill':<26} {'Stories':>7} {'Avg fresh':>12} {'Avg total':>12}")
    for sk, (n, fr, tt) in sorted(agg.items(), key=lambda kv: -kv[1][2] / kv[1][0]):
        print(f"  {sk:<26} {n:>7} {fr // n:>12,} {tt // n:>12,}")


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--session", help="session id (transcript file name without .jsonl)")
    ap.add_argument("--all", action="store_true", help="analyse every session of this project")
    ap.add_argument("--story", help="only show this Jira key")
    ap.add_argument("--key-pattern", default=r"\bPRAC-\d+\b", help="regex for a user-story key")
    ap.add_argument("--hook", action="store_true", help="read a Claude Code hook payload from stdin; quiet output")
    ap.add_argument("--no-write", action="store_true", help="do not update evals/results")
    args = ap.parse_args()
    key_re = re.compile(args.key_pattern, re.IGNORECASE)

    if args.hook:
        try:
            payload = json.load(sys.stdin)
            path = Path(payload["transcript_path"])
        except (json.JSONDecodeError, KeyError):
            return
        if path.exists():
            write_results(path.stem, analyse(path, key_re))
        return

    tdir = transcripts_dir()
    if args.session:
        paths = [tdir / f"{args.session}.jsonl"]
    elif args.all:
        paths = sorted(tdir.glob("*.jsonl"), key=lambda p: p.stat().st_mtime)
    else:
        paths = sorted(tdir.glob("*.jsonl"), key=lambda p: p.stat().st_mtime)[-1:]

    budgets = load_budgets()
    for p in paths:
        if not p.exists():
            sys.exit(f"Transcript not found: {p}")
        s = analyse(p, key_re)
        print_report(p.stem, s, args.story, budgets)
        if not args.no_write:
            write_results(p.stem, s)
    if not args.no_write:
        print_skill_averages()
        print_story_costs()
        print(f"\nLedger: {LEDGER}")


if __name__ == "__main__":
    main()
