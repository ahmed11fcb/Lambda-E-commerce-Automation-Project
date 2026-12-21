# Bug Report

**Bug ID:** Draft BUG-01

**Title:** Header navigation: "Blog" link opens the "About Us" information page instead of a blog

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-18

**Severity:** Medium (a top-level navigation item does not lead where it says and the store has no reachable blog; nothing else is blocked)

**Priority:** P3 (visible on every page, but it blocks no purchase)

**Related:** No PRAC story covers the blog or the header navigation yet. PRAC-1 `TC-06` uses the "Blog" link only to leave the home page, so it is not affected. Label `needs-product-decision`: product must decide whether the store should have a blog (restore it) or not (remove or rename the link).

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production: https://ecommerce-playground.lambdatest.io/

## Description

The "Blog" item in the header navigation opens the "About Us" information page, not a blog. The shopper gets a page with no blog posts or anything else to read.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/ in a fresh session.
2. Click "Blog" in the header navigation (between "Special" and "Mega Menu").
3. Observe the page title, the URL and the page body.

## Expected Result

- Clicking "Blog" opens a blog page with posts, or at least a heading and some content.
- No PRAC story or AC covers the blog, so this expectation comes from the link's label. If the store is not meant to have a blog, the link should be removed or renamed.

## Actual Result

- The browser title reads **"About Us"**. The URL is `index.php?route=information/information&information_id=4`.
- The area between the header and the footer is blank. The run's check counted **0** elements matching `main h1, main h2, main p, main article, #content h1, #content p`.
- Supporting evidence, not part of the steps:
  - The theme's blog route, `index.php?route=extension/maza/blog/home`, shows **"The page you requested cannot be found!"**, so there is no blog page the link could point to.
  - The footer "About Us" link has the same URL, `information_id=4`. This was read from the home page's markup, not clicked in the run.
- Not part of this bug: the "About Us" page being blank, and the other information pages (Privacy Policy, Terms & Conditions, Delivery Information) also looking blank. These were seen while exploring but not reproduced, and are listed as not filed in `README.md`.

## Attachments & Logs

- **Screenshots / Screen Recording:**
  - `BUG-01-blog-link-blank-about-us.png`: step 3, the blank "About Us" page after clicking "Blog" (from case `BUG-01b/final.png`).
  - `BUG-01-recording.avi`: steps 1–3 (from case `BUG-01b/recording.avi`).
  - `BUG-01-theme-blog-route-not-found.png`: the theme's blog route (from case `BUG-01/final.png`).
  - Local: `TestRuns/NO-STORY/20261218-bug-repro/`.
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log` (from case `BUG-01b`). None relevant: no error is logged when the page opens. Unrelated: 3 × HTTP 404 for brand logos (`htc.png`, `hp.png`, `nikon.png`) on every page.
