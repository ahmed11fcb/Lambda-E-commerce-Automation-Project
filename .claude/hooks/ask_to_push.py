"""Stop hook: when the project has changes that are not on GitHub yet, make Claude ask the
user whether to commit and push them.

It never commits or pushes by itself. It asks once per set of changes: the git state it last
asked about is remembered in .git/claude-push-prompt (inside .git, so it is never committed),
and the question comes back only when the changes differ from that state.
"""
import hashlib
import json
import os
import subprocess
import sys


def git(*args):
    result = subprocess.run(["git", *args], capture_output=True, text=True, cwd=PROJECT_DIR)
    return result.returncode, result.stdout.strip()


PROJECT_DIR = os.environ.get("CLAUDE_PROJECT_DIR") or os.getcwd()

try:
    payload = json.load(sys.stdin)
except Exception:
    payload = {}

# Claude is already continuing because of a Stop hook: don't ask again in the same turn.
if payload.get("stop_hook_active"):
    sys.exit(0)

code, _ = git("rev-parse", "--is-inside-work-tree")
if code != 0:
    sys.exit(0)

_, status = git("status", "--porcelain")
changed = [line for line in status.splitlines() if line.strip()]

code, ahead = git("rev-list", "--count", "@{u}..HEAD")
unpushed = int(ahead) if code == 0 and ahead.isdigit() else 0

if not changed and unpushed == 0:
    sys.exit(0)

_, head = git("rev-parse", "HEAD")
fingerprint = hashlib.sha256(f"{head}\n{unpushed}\n{status}".encode()).hexdigest()

_, git_dir = git("rev-parse", "--absolute-git-dir")
marker = os.path.join(git_dir, "claude-push-prompt")
try:
    with open(marker, encoding="utf-8") as f:
        if f.read().strip() == fingerprint:
            sys.exit(0)  # already asked about exactly these changes
except OSError:
    pass

with open(marker, "w", encoding="utf-8") as f:
    f.write(fingerprint)

parts = []
if changed:
    parts.append(f"{len(changed)} changed or new file(s) not committed")
if unpushed:
    parts.append(f"{unpushed} commit(s) not pushed")

print(json.dumps({
    "decision": "block",
    "reason": (
        "The project has changes that are not on GitHub yet: " + " and ".join(parts) + ". "
        "Ask the user in one short question whether to commit and push them to GitHub "
        "(origin/main), naming what changed in a few words. Do not commit or push until the "
        "user says yes; if they say no, leave the changes as they are."
    ),
}))
