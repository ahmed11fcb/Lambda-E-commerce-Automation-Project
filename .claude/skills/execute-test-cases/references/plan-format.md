# TestCaseRunner plan format

Source: `TestCaseRunner/Plan.cs`. Property names are case-insensitive; `//` comments allowed.

```json
{
  "story": "PRAC-1",
  "source": "TestCases/PRAC-1-test-cases.md",
  "url": "https://ecommerce-playground.lambdatest.io/",
  "browser": "Chrome",            // Chrome | Edge | Firefox (video: Chrome/Edge only)
  "headless": true,
  "video": true,
  "logs": true,                   // console.log + network.log per case (Chrome/Edge)
  "cases": [
    {
      "id": "TC-01", "jira": "PRAC-5", "title": "Search by keyword returns matching products",
      "steps": [
        { "text": "Enter \"iMac\" in the header search box",
          "actions": [ { "action": "type", "target": { "css": "input[name=\"search\"]" }, "value": "iMac" } ] },
        { "text": "Leave the category dropdown on \"All Categories\"", "actions": [] },
        { "text": "Click the \"Search\" button",
          "actions": [ { "action": "click", "target": { "text": "Search", "tag": "button" } } ] }
      ],
      "checks": [
        { "check": "urlContains", "value": "route=product/search", "expected": "1. The search results page opens" },
        { "check": "textEquals", "target": { "css": "h1" }, "value": "Search - iMac", "expected": "2. The page heading reads \"Search - iMac\"" },
        { "check": "allTextContain", "target": { "css": ".product-thumb h4.title a" }, "value": "iMac", "expected": "3. Every product tile shown has \"iMac\" in its name" }
      ]
    },
    { "id": "TC-20", "title": "Pay with a real card", "manualOnly": "needs a real payment card" }
  ]
}
```

Each case starts in a fresh browser on `url`. A step with no actions (e.g. "leave X unchanged") is
still recorded and screenshotted. After every action the runner waits for `document.readyState`
plus 300 ms; finding an element waits up to 10 s for a **visible** match.

## Targets

| Form | Matches |
|---|---|
| `{ "css": "#input-search" }` | CSS selector |
| `{ "xpath": "//h1" }` | XPath |
| `{ "text": "Search", "tag": "button" }` | element whose normalised text, `value`, `placeholder`, `aria-label`, `title` or `alt` equals it — innermost match wins, so icon buttons work |
| `"contains": true` | substring instead of equality (text targets) |
| `"index": 1` | the 2nd visible match (default 0) |
| `"includeHidden": true` | also count/read hidden elements — **evidence only** (e.g. options of a menu that never shows); never use it to act |

Prefer `css` from `inspect`; use `text` for buttons/links the case names by label.

## Actions

| action | target | value |
|---|---|---|
| `goto` | – | absolute URL or path relative to `url` |
| `click` | ✓ | – (falls back to a JS click if an overlay intercepts) |
| `type` | ✓ | text; clears first unless `"append": true` |
| `press` | optional (page if none) | `Enter`, `Tab`, `Escape`, `Backspace`, `ArrowDown`, `ArrowUp`, `Space` |
| `select` | ✓ `<select>` | option text (exact, then partial) |
| `hover` / `scroll` | ✓ | – |
| `waitFor` | ✓ | timeout ms (default 10000) |
| `wait` | – | ms (≤ 30000) — only when nothing observable to wait for |
| `back` / `refresh` | – | – |
| `screenshot` | – | file name for an extra screenshot |

## Checks

All take `expected` (the Expected Result line, shown in the report) and `ignoreCase` (default `true`).
Whitespace is normalised. Checks run only if every step succeeded.

| check | target | value | passes when |
|---|---|---|---|
| `urlContains` | – | text | URL (raw or decoded) contains it |
| `titleContains` | – | text | page title contains it |
| `textContains` / `textNotContains` | optional (body) | text | element text does / doesn't contain it |
| `textEquals` | ✓ | text | element text equals it |
| `valueEquals` | ✓ input | text | the field's current value equals it |
| `visible` / `notVisible` | ✓ | – | a visible match exists / none within 3 s |
| `countAtLeast` / `countEquals` | ✓ | number | visible matches ≥ / = number (`0` for "no X displayed") |
| `allTextContain` | ✓ | text | every visible match contains it ("every result shows …") |

Verdicts: **Passed** (all steps done, all checks pass) · **Failed** (a check failed) · **Error** (a
step couldn't be performed; later steps skipped) · **NotRun** (`manualOnly`). Exit code is 1 if
any case Failed or Errored.
