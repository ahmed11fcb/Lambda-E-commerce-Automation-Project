"""Generate TestCaseRunner plans for TestCases/DRAFT-ORDERS-1..5 (step text copied verbatim from the files)."""
import json, os, re, sys, time

ROOT = sys.argv[1]
OUT = sys.argv[2]
STAMP = str(int(time.time()))
TODAY_DMY = time.strftime("%d/%m/%Y")
TODAY_ISO = time.strftime("%Y-%m-%d")
PW = "Qa-Orders-2026!"


def parse(path):
    s = open(path, encoding="utf-8").read()
    cases = {}
    for blk in re.split(r"(?m)^(?=### TC-)", s)[1:]:
        tid = re.match(r"### (TC-\d\d) — (.*)", blk)
        pre = re.search(r"\| \*\*Preconditions\*\* \| (.*) \|", blk).group(1)
        steps_txt = re.search(r"\*\*Steps:\*\*\n\n(.*?)\n\n", blk, re.S).group(1)
        steps = [re.sub(r"^\d+\. ", "", l) for l in steps_txt.splitlines() if re.match(r"^\d+\. ", l)]
        exp = re.search(r"\*\*Expected Result:\*\*\n\n(.*?)\n\n\*", blk, re.S).group(1).strip()
        cases[tid.group(1)] = dict(title=tid.group(2), pre=pre, steps=steps, exp=exp)
    return cases


def css(c): return {"css": c}
def A(action, target=None, value=None, **kw):
    a = {"action": action}
    if target is not None: a["target"] = target
    if value is not None: a["value"] = value
    a.update(kw); return a
def chk(check, expected, value=None, target=None):
    c = {"check": check, "expected": expected}
    if value is not None: c["value"] = value
    if target is not None: c["target"] = target
    return c


def register(email, last="Orders"):
    return [A("goto", value="index.php?route=account/register"),
            A("type", css("#input-firstname"), "Qa"), A("type", css("#input-lastname"), last),
            A("type", css("#input-email"), email), A("type", css("#input-password"), PW),
            A("click", css("#form-register input[name='agree']")),
            A("click", css("#form-register button[type='submit']")),
            A("waitFor", {"text": "Your Account Has Been Created!", "contains": True}, "30000")]

TO_ACCOUNT_FROM_SUCCESS = [A("click", css("#content a.btn.btn-primary")),
                           A("waitFor", css("#content a[href*='route=account/order'][href*='customer_token']"))]


def place_order(qty=1, new_address=True):
    acts = [A("goto", value="index.php?route=product/product&product_id=41"),
            A("click", {"text": "Add to Cart", "tag": "button"}), A("wait", value="3000")]
    if qty != 1:
        acts += [A("goto", value="index.php?route=checkout/cart"),
                 A("type", css("#output-cart input[name='quantity']"), str(qty)),
                 A("click", css("#output-cart button[formaction*='cart.edit']")), A("wait", value="3000")]
    acts += [A("goto", value="index.php?route=checkout/checkout")]
    if new_address:
        acts += [A("waitFor", css("#input-shipping-address-1"), "20000"),
                 A("type", css("#input-shipping-firstname"), "Qa"), A("type", css("#input-shipping-lastname"), "Orders"),
                 A("type", css("#input-shipping-address-1"), "1 Test Street"), A("type", css("#input-shipping-city"), "Bristol"),
                 A("type", css("#input-shipping-postcode"), "BS1 1AA"),
                 A("select", css("#input-shipping-country"), "United Kingdom"), A("wait", value="3000"),
                 A("select", css("#input-shipping-zone"), "Bristol"),
                 A("click", css("#button-shipping-address")), A("wait", value="4000")]
    acts += [A("click", css("#button-shipping-methods")), A("wait", value="3000"),
             A("click", css("#input-shipping-method-flat-flat")), A("click", css("#button-shipping-method")), A("wait", value="3000"),
             A("click", css("#button-payment-methods")), A("wait", value="3000"),
             A("click", css("#input-payment-method-cod-cod")), A("click", css("#button-payment-method")), A("wait", value="3000"),
             A("click", css("#button-confirm")),
             A("waitFor", {"text": "Your order has been placed!", "contains": True}, "30000")]
    return acts

ACCOUNT_FROM_CONFIRMATION = [A("click", css("#content a[href*='route=account/account']")),
                             A("waitFor", css("#content a[href*='route=account/order'][href*='customer_token']"))]
CLICK_HISTORY = [A("click", css("#content a[href*='route=account/order'][href*='customer_token']")), A("wait", value="2000")]
CLICK_VIEW = [A("click", css("#content a[href*='route=account/order.info']")), A("wait", value="2500")]
CLICK_RETURN_ITEM = [A("click", css("#content a[href*='route=account/returns.add']")), A("waitFor", css("#input-order-id"))]
SUBMIT = [A("click", css("#content button.btn.btn-primary")), A("wait", value="3500")]
FOOTER_SCROLL = [A("scroll", {"text": "Customer Service", "contains": True}), A("wait", value="800")]
FOOTER_RETURNS = [A("click", css("a[href*='route=account/returns']:not([href*='returns.'])")), A("wait", value="2500")]
FOOTER_ORDER_HISTORY = [A("click", css("a[href*='route=account/order']:not([href*='order.'])")), A("wait", value="2500")]
HEADER_MENU = [A("hover", css("div.pg-nav-account > a.pg-nav-link")), A("wait", value="1000")]
HEADER_MY_ORDERS = [A("click", {"text": "My Orders", "tag": "a"}), A("wait", value="2500")]


def email(tag): return f"qa.orders.{STAMP}.{tag.lower()}@example.com"


def pre_signed_in_with_orders(tag, n=1, qty=1, then=()):
    acts = register(email(tag)) + TO_ACCOUNT_FROM_SUCCESS
    for i in range(n):
        acts += place_order(qty=qty, new_address=(i == 0))
    acts += ACCOUNT_FROM_CONFIRMATION + list(then)
    return acts


def build(cases, spec, story, source):
    out = []
    for tid, c in cases.items():
        sp = spec.get(tid)
        case = {"id": tid, "title": c["title"]}
        if sp is None or "manual" in sp:
            case["manualOnly"] = (sp or {}).get("manual", "not planned")
            out.append(case); continue
        steps = []
        if sp.get("pre") is not None:
            steps.append({"text": "Precondition: " + c["pre"], "actions": sp["pre"]})
        assert len(sp["steps"]) == len(c["steps"]), (story, tid, len(sp["steps"]), len(c["steps"]))
        for text, acts in zip(c["steps"], sp["steps"]):
            steps.append({"text": text, "actions": acts})
        case["steps"] = steps
        case["checks"] = sp["checks"]
        out.append(case)
    return {"story": story, "source": source, "url": "https://ecommerce-playground.lambdatest.io/",
            "browser": "Chrome", "headless": False, "video": True, "logs": True, "cases": out}


def first_exp(c): return c["exp"].splitlines()[0]
def line(c, n):
    for l in c["exp"].splitlines():
        if l.startswith(f"{n}. "): return l
    raise KeyError(n)


ROWS = "#content table tbody tr"
def row_of(product): return {"xpath": f"//div[@id='content']//table//tr[td[1]//a[normalize-space()='{product}']]"}
def total_row(label): return {"xpath": f"(//div[@id='content']//tr[td[normalize-space()='{label}']])[last()]"}
ORDER_HISTORY_TABLE = {"xpath": "//*[(self::h1 or self::h2 or self::h3) and normalize-space()='Order History']/following::table[1]"}
THANKS = "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

plans = {}

# ---------------- file 1
c1 = parse(os.path.join(ROOT, "TestCases/DRAFT-ORDERS-1-test-cases.md"))
e = lambda t: first_exp(c1[t])
s1 = {
 "TC-01": dict(pre=pre_signed_in_with_orders("o1-01"), steps=[CLICK_HISTORY], checks=[
   chk("countEquals", e("TC-01"), "1", css(ROWS)), chk("textContains", e("TC-01"), "Pending", css(ROWS)),
   chk("textContains", e("TC-01"), "$178.00", css(ROWS)), chk("textContains", e("TC-01"), "#", css(ROWS))]),
 "TC-02": dict(pre=pre_signed_in_with_orders("o1-02", then=CLICK_HISTORY), steps=[CLICK_VIEW], checks=[
   chk("urlContains", e("TC-02"), "route=account/order.info"), chk("textContains", e("TC-02"), "Order #")]),
 "TC-03": dict(pre=register(email("o1-03")) + TO_ACCOUNT_FROM_SUCCESS, steps=[CLICK_HISTORY], checks=[
   chk("textContains", e("TC-03"), "You have not made any previous orders!"),
   chk("visible", e("TC-03"), target={"text": "Continue", "tag": "a"}), chk("countEquals", e("TC-03"), "0", css("#content table"))]),
 "TC-04": dict(pre=None, steps=[FOOTER_SCROLL, FOOTER_ORDER_HISTORY], checks=[
   chk("urlContains", e("TC-04"), "route=account/login"), chk("textContains", e("TC-04"), "Returning Customer"),
   chk("countEquals", e("TC-04"), "0", css("#content table"))]),
 "TC-05": dict(pre=None, steps=[HEADER_MENU, HEADER_MY_ORDERS], checks=[
   chk("urlContains", e("TC-05"), "route=account/login"), chk("textContains", e("TC-05"), "Returning Customer"),
   chk("countEquals", e("TC-05"), "0", css("#content table"))]),
 "TC-06": dict(pre=pre_signed_in_with_orders("o1-06", then=[A("goto", value="index.php?route=common/home")]),
   steps=[HEADER_MENU, HEADER_MY_ORDERS], checks=[
   chk("urlContains", e("TC-06"), "route=account/order"), chk("textContains", e("TC-06"), "Pending"),
   chk("textNotContains", e("TC-06"), "Invalid token session")]),
 "TC-07": dict(pre=pre_signed_in_with_orders("o1-07"), steps=[CLICK_HISTORY], checks=[
   chk("textContains", e("TC-07"), "Showing 1 to 1 of 1 (1 Pages)"), chk("countEquals", e("TC-07"), "0", css("#content ul.pagination"))]),
 "TC-08": dict(pre=pre_signed_in_with_orders("o1-08"), steps=[CLICK_HISTORY], checks=[
   chk("textContains", e("TC-08"), TODAY_DMY, css(ROWS))]),
 "TC-09": dict(pre=pre_signed_in_with_orders("o1-09", n=2), steps=[CLICK_HISTORY], checks=[
   chk("countEquals", line(c1["TC-09"], 1), "2", css(ROWS)), chk("allTextContain", line(c1["TC-09"], 1), "$178.00", css(ROWS)),
   chk("allTextContain", line(c1["TC-09"], 1), "Pending", css(ROWS)),
   chk("textContains", line(c1["TC-09"], 2), "Showing 1 to 2 of 2 (1 Pages)")]),
 "TC-10": dict(manual="Expected result depends on Open question 1 (where the customer should land after logging in)."),
}
plans["ORDERS-1"] = build(c1, s1, "DRAFT-ORDERS-1", "TestCases/DRAFT-ORDERS-1-test-cases.md")

# ---------------- file 2
c2 = parse(os.path.join(ROOT, "TestCases/DRAFT-ORDERS-2-test-cases.md"))
e = lambda t: first_exp(c2[t])
TO_INFO = CLICK_HISTORY + CLICK_VIEW
s2 = {
 "TC-01": dict(pre=pre_signed_in_with_orders("o2-01", then=CLICK_HISTORY), steps=[CLICK_VIEW], checks=[
   chk("textContains", e("TC-01"), "Model: Product 14", row_of("iMac")), chk("textContains", e("TC-01"), "$170.00 $170.00", row_of("iMac")),
   chk("textContains", e("TC-01"), "iMac - Model: Product 14 1 $170.00", row_of("iMac"))]),
 "TC-02": dict(pre=pre_signed_in_with_orders("o2-02", then=CLICK_HISTORY), steps=[CLICK_VIEW, [A("scroll", {"text": "Sub-Total", "contains": True})]], checks=[
   chk("textContains", e("TC-02"), "$140.00", total_row("Sub-Total")), chk("textContains", e("TC-02"), "$5.00", total_row("Flat Shipping Rate")),
   chk("textContains", e("TC-02"), "$4.00", total_row("Eco Tax (-2.00)")), chk("textContains", e("TC-02"), "$29.00", total_row("VAT (20%)")),
   chk("textContains", e("TC-02"), "$178.00", total_row("Total"))]),
 "TC-03": dict(pre=pre_signed_in_with_orders("o2-03", then=TO_INFO),
   steps=[[A("click", {"text": "Buy Again", "contains": True}), A("wait", value="700"), A("screenshot", value="buy-again-message")],
          [A("goto", value="index.php?route=checkout/cart"), A("waitFor", css("#content"))]], checks=[
   chk("countEquals", line(c2["TC-03"], 2), "1", css("#output-cart tbody tr input[name='quantity']")),
   chk("valueEquals", line(c2["TC-03"], 2), "1", css("#output-cart input[name='quantity']")),
   chk("textContains", line(c2["TC-03"], 2), "iMac", css("#output-cart")),
   chk("textContains", line(c2["TC-03"], 2), "$170.00", total_row("Total"))]),
 "TC-04": dict(pre=pre_signed_in_with_orders("o2-04", then=CLICK_HISTORY), steps=[CLICK_VIEW], checks=[
   chk("textContains", e("TC-04"), "Shipping Address Qa Orders 1 Test Street Bristol, Bristol BS1 1AA United Kingdom")]),
 "TC-05": dict(pre=pre_signed_in_with_orders("o2-05", then=CLICK_HISTORY), steps=[CLICK_VIEW], checks=[
   chk("textContains", e("TC-05"), "Shipping Method Flat Shipping Rate"), chk("textContains", e("TC-05"), "Payment Method Cash On Delivery")]),
 "TC-06": dict(pre=pre_signed_in_with_orders("o2-06", then=CLICK_HISTORY), steps=[CLICK_VIEW, [A("scroll", ORDER_HISTORY_TABLE)]], checks=[
   chk("textContains", e("TC-06"), "Date Added Comment Status", ORDER_HISTORY_TABLE),
   chk("textContains", e("TC-06"), f"{TODAY_DMY} Pending", ORDER_HISTORY_TABLE),
   chk("countEquals", e("TC-06"), "1", {"xpath": ORDER_HISTORY_TABLE["xpath"] + "//tbody/tr"})]),
 "TC-07": dict(manual="Needs the signed-in session's customer_token copied into a typed address; the runner can't carry a value from one page to the next."),
 "TC-08": dict(pre=None, steps=[[A("goto", value="index.php?route=account/order.info&order_id=45735"), A("wait", value="2000")]], checks=[
   chk("urlContains", e("TC-08"), "route=account/login"), chk("textNotContains", e("TC-08"), "1 Test Street"),
   chk("textNotContains", e("TC-08"), "$178.00")]),
 "TC-09": dict(pre=pre_signed_in_with_orders("o2-09", then=CLICK_HISTORY), steps=[CLICK_VIEW], checks=[
   chk("textContains", e("TC-09"), "Invoice No. TBC"), chk("textContains", e("TC-09"), "Order ID")]),
 "TC-10": dict(manual="Expected result depends on Open question 2 (Buy Again when the product is already in the cart)."),
 "TC-11": dict(pre=pre_signed_in_with_orders("o2-11", qty=2, then=CLICK_HISTORY), steps=[CLICK_VIEW], checks=[
   chk("textContains", e("TC-11"), "iMac - Model: Product 14 2 $170.00 $340.00", row_of("iMac"))]),
}
plans["ORDERS-2"] = build(c2, s2, "DRAFT-ORDERS-2", "TestCases/DRAFT-ORDERS-2-test-cases.md")

# ---------------- file 3
c3 = parse(os.path.join(ROOT, "TestCases/DRAFT-ORDERS-3-test-cases.md"))
e = lambda t: first_exp(c3[t])
TO_RETURN = CLICK_HISTORY + CLICK_VIEW + CLICK_RETURN_ITEM
def reason(i): return [A("click", css(f"#input-return-reason-{i}"))]
COMMENT = [A("type", css("#input-comment"), "QA test: made-up return request.")]
def reason_case(tag, rid):
    return dict(pre=pre_signed_in_with_orders(tag, then=TO_RETURN), steps=[reason(rid), COMMENT, SUBMIT], checks=[
        chk("textContains", "The \"Returns\" page shows \"" + THANKS + "\"", THANKS)])
s3 = {
 "TC-01": dict(pre=pre_signed_in_with_orders("o3-01", then=TO_RETURN), steps=[reason(1), [A("click", css("#input-opened-no"))], COMMENT, SUBMIT], checks=[
   chk("textContains", e("TC-01"), THANKS), chk("textContains", e("TC-01"), "You will be notified via e-mail as to the status of your request.")]),
 "TC-02": dict(pre=pre_signed_in_with_orders("o3-02", then=CLICK_HISTORY + CLICK_VIEW), steps=[CLICK_RETURN_ITEM], checks=[
   chk("valueEquals", e("TC-02"), TODAY_ISO, css("#input-date-ordered")), chk("valueEquals", e("TC-02"), "Qa", css("#input-firstname")),
   chk("valueEquals", e("TC-02"), "Orders", css("#input-lastname")), chk("valueEquals", e("TC-02"), email("o3-02"), css("#input-email")),
   chk("countEquals", e("TC-02"), "1", {"xpath": "//input[@id='input-order-id' and string-length(@value)>0]"})]),
 "TC-03": dict(pre=pre_signed_in_with_orders("o3-03", then=TO_RETURN), steps=[SUBMIT], checks=[
   chk("textContains", e("TC-03"), "You must select a return product reason!"), chk("textNotContains", e("TC-03"), "Thank you for submitting")]),
 "TC-04": dict(manual="Expected result depends on Open question 1 (whether the product fields should be prefilled)."),
 "TC-05": dict(pre=pre_signed_in_with_orders("o3-05", then=TO_RETURN), steps=[[A("type", css("#input-firstname"), "")], reason(1), SUBMIT], checks=[
   chk("textContains", e("TC-05"), "First Name must be between 1 and 32 characters!"), chk("textNotContains", e("TC-05"), "Thank you for submitting")]),
 "TC-06": dict(pre=pre_signed_in_with_orders("o3-06", then=CLICK_HISTORY + CLICK_VIEW),
   steps=[CLICK_RETURN_ITEM, [A("scroll", css("#input-opened-yes")), A("wait", value="600")]], checks=[]),
 "TC-07": reason_case("o3-07", 4), "TC-08": reason_case("o3-08", 3), "TC-09": reason_case("o3-09", 5), "TC-10": reason_case("o3-10", 2),
 "TC-11": dict(manual="Expected result depends on Open question 3 (are details required for \"Faulty\")."),
 "TC-12": dict(manual="Expected result depends on Open question 4 (returning more than ordered)."),
 "TC-13": dict(manual="Expected result depends on Open question 4 (returning a quantity of 0)."),
}
plans["ORDERS-3"] = build(c3, s3, "DRAFT-ORDERS-3", "TestCases/DRAFT-ORDERS-3-test-cases.md")

# ---------------- file 4
c4 = parse(os.path.join(ROOT, "TestCases/DRAFT-ORDERS-4-test-cases.md"))
e = lambda t: first_exp(c4[t])
OPEN_FORM = [A("goto", value="index.php?route=account/returns.add"), A("waitFor", css("#input-order-id"))]
FC = [A("type", css("#input-order-id"), "999999999"), A("type", css("#input-firstname"), "Qa"), A("type", css("#input-lastname"), "Guest"),
      A("type", css("#input-email"), "qa.guest.return@example.com"), A("type", css("#input-product"), "iMac"),
      A("type", css("#input-model"), "Product 14"), A("type", css("#input-quantity"), "1"), A("click", css("#input-return-reason-1"))]
def fc_with(field, value): return FC + [A("type", css(field), value)]
def fc_case(tag_steps, check):
    return dict(pre=OPEN_FORM, steps=tag_steps + [SUBMIT], checks=check)
NAME_MSG = "First Name must be between 1 and 32 characters!"
PN_MSG = "Product Name must be greater than 3 and less than 255 characters!"
PC_MSG = "Product Model must be greater than 3 and less than 64 characters!"
s4 = {
 "TC-01": dict(manual="Blocked by Open question 5: needs a real guest Order ID, and how a guest learns it is not agreed."),
 "TC-02": dict(pre=None, steps=[OPEN_FORM], checks=[
   chk("textContains", e("TC-02"), "Please complete the form below to request an RMA number."),
   chk("valueEquals", e("TC-02"), "1", css("#input-quantity")),
   *[chk("valueEquals", e("TC-02"), "", css(f)) for f in ["#input-order-id", "#input-firstname", "#input-lastname", "#input-email", "#input-product", "#input-model", "#input-comment"]],
   *[chk("visible", e("TC-02"), target=css(f)) for f in ["#input-date-ordered", "#input-return-reason-1", "#input-opened-yes"]]]),
 "TC-03": dict(pre=OPEN_FORM, steps=[SUBMIT], checks=[
   chk("textContains", line(c4["TC-03"], n), m) for n, m in [(1, "Order ID required!"), (2, NAME_MSG), (3, "Last Name must be between 1 and 32 characters!"),
     (4, "E-Mail Address does not appear to be valid!"), (5, PN_MSG), (6, PC_MSG), (7, "You must select a return product reason!")]]),
 "TC-04": fc_case([FC, [A("type", css("#input-email"), "not-an-email")]], [
   chk("textContains", e("TC-04"), "E-Mail Address does not appear to be valid!"), chk("textNotContains", e("TC-04"), "Thank you for submitting")]),
 "TC-05": dict(pre=OPEN_FORM, steps=[FC, SUBMIT], checks=[chk("textContains", e("TC-05"), THANKS)]),
 "TC-06": dict(manual="Blocked by Open question 2 (how a guest should reach the return form)."),
 "TC-07": fc_case([fc_with("#input-firstname", "QaFirstNameThirtyTwoCharsLongAbc")], [chk("textNotContains", e("TC-07"), NAME_MSG)]),
 "TC-08": fc_case([fc_with("#input-firstname", "QaFirstNameThirtyThreeCharsLongAb")], [chk("textContains", e("TC-08"), NAME_MSG)]),
 "TC-09": fc_case([fc_with("#input-product", "TV")], [chk("textContains", e("TC-09"), PN_MSG)]),
 "TC-10": fc_case([fc_with("#input-model", "P1")], [chk("textContains", e("TC-10"), PC_MSG)]),
 "TC-11": dict(manual="Blocked by Open question 4 (should an empty Quantity be refused)."),
 "TC-12": dict(manual="Blocked by Open question 1 (does the store check the Order ID)."),
 "TC-13": fc_case([FC, [A("type", css("#input-product"), "iMac" + "x" * 250)]], [chk("textNotContains", e("TC-13"), PN_MSG)]),
 "TC-14": fc_case([FC, [A("type", css("#input-product"), "iMac" + "x" * 252)]], [chk("textContains", e("TC-14"), PN_MSG)]),
 "TC-15": fc_case([FC, [A("type", css("#input-model"), "Product 14" + "x" * 53)]], [chk("textNotContains", e("TC-15"), PC_MSG)]),
 "TC-16": fc_case([FC, [A("type", css("#input-model"), "Product 14" + "x" * 55)]], [chk("textContains", e("TC-16"), PC_MSG)]),
 "TC-17": dict(manual="Blocked by Open question 6 (should a name of only spaces be refused)."),
}
plans["ORDERS-4"] = build(c4, s4, "DRAFT-ORDERS-4", "TestCases/DRAFT-ORDERS-4-test-cases.md")

# ---------------- file 5
c5 = parse(os.path.join(ROOT, "TestCases/DRAFT-ORDERS-5-test-cases.md"))
e = lambda t: first_exp(c5[t])
s5 = {
 "TC-01": dict(pre=register(email("o5-01")) + TO_ACCOUNT_FROM_SUCCESS, steps=[FOOTER_SCROLL, FOOTER_RETURNS], checks=[
   chk("urlContains", e("TC-01"), "route=account/returns"), chk("textNotContains", e("TC-01"), "Invalid token session")]),
 "TC-02": dict(pre=register(email("o5-02")) + TO_ACCOUNT_FROM_SUCCESS,
   steps=[[A("scroll", css("a[href*='route=account/logout']")), A("wait", value="800")]], checks=[
   chk("countAtLeast", e("TC-02"), "1", css("a[href*='route=account/returns'][href*='customer_token']"))]),
 "TC-03": dict(manual="Blocked: the returns list can't be reached while signed in (TC-01, TC-02)."),
 "TC-04": dict(pre=None, steps=[FOOTER_SCROLL, FOOTER_RETURNS], checks=[
   chk("urlContains", e("TC-04"), "route=account/login"), chk("countEquals", e("TC-04"), "0", css("#content table"))]),
 "TC-05": dict(manual="Needs a return ID from the returns list (unreachable) and a customer_token typed into the address."),
 "TC-06": dict(manual="Blocked: the returns list can't be reached while signed in (TC-01, TC-02)."),
 "TC-07": dict(manual="Blocked: the returns list can't be reached while signed in (TC-01, TC-02)."),
}
plans["ORDERS-5"] = build(c5, s5, "DRAFT-ORDERS-5", "TestCases/DRAFT-ORDERS-5-test-cases.md")

for name, plan in plans.items():
    d = os.path.join(OUT, name); os.makedirs(d, exist_ok=True)
    json.dump(plan, open(os.path.join(d, "plan.json"), "w", encoding="utf-8"), indent=1)
    run = sum("manualOnly" not in c for c in plan["cases"])
    print(name, "cases", len(plan["cases"]), "runnable", run)
