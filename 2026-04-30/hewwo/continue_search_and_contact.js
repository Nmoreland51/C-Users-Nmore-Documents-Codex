const { chromium } = require("playwright");
const fs = require("fs");

function log(line) {
  fs.appendFileSync("application_automation_log.md", line + "\n", "utf8");
  console.log(line);
}

async function walmartEmail(context) {
  let wm = null;
  for (const p of context.pages()) {
    if (p.url().includes("careers.walmart.com/us/en/jobs/contact-details")) wm = p;
  }
  if (!wm) return;
  await wm.bringToFront();
  const email = wm.locator("#email");
  if (await email.count() === 1) {
    await email.fill("nmoreland51@gmail.com");
    log("- Walmart: filled email.");
  }
  const checkbox = wm.locator('input[type="checkbox"]');
  if (await checkbox.count() === 1) {
    const checked = await checkbox.isChecked().catch(() => false);
    if (!checked) await checkbox.check().catch(() => {});
    log("- Walmart: left information/consent checkbox checked.");
  }
  const cont = wm.getByRole("button", { name: "Continue", exact: true });
  if (await cont.count() >= 1) {
    await cont.first().click();
    await wm.waitForLoadState("domcontentloaded", { timeout: 15000 }).catch(() => {});
    log("- Walmart: clicked Continue from contact-details.");
  }
  await wm.screenshot({ path: "screenshot_walmart_after_email_continue.png", fullPage: false }).catch(() => {});
  fs.writeFileSync("walmart_after_email.txt", await wm.locator("body").innerText({ timeout: 5000 }).catch(() => ""), "utf8");
}

async function salvationSearch(context) {
  let sa = null;
  for (const p of context.pages()) {
    if (p.url().includes("myjobs.adp.com/salvarmycareers")) sa = p;
  }
  if (!sa) return;
  await sa.bringToFront();
  const inputs = sa.locator("input");
  const count = await inputs.count();
  if (count >= 2) {
    await inputs.nth(0).fill("thrift");
    await inputs.nth(1).fill("Omaha, NE");
    log("- Salvation Army: filled thrift + Omaha search.");
    await inputs.nth(1).press("Enter").catch(() => {});
    await sa.waitForLoadState("domcontentloaded", { timeout: 15000 }).catch(() => {});
  }
  await sa.screenshot({ path: "screenshot_salvation_army_search_results.png", fullPage: false }).catch(() => {});
  const text = await sa.locator("body").innerText({ timeout: 8000 }).catch(() => "");
  fs.writeFileSync("salvation_army_search_results.txt", text, "utf8");
  log("- Salvation Army: captured search results.");
}

async function officeDepotInspect(context) {
  let od = null;
  for (const p of context.pages()) {
    if (p.url().includes("oraclecloud.com") && p.url().includes("100949")) od = p;
  }
  if (!od) return;
  await od.bringToFront();
  await od.screenshot({ path: "screenshot_office_depot_current.png", fullPage: false }).catch(() => {});
  const fields = await od.locator("input, textarea, button, a").evaluateAll((els) =>
    els.slice(0, 120).map((e) => ({
      tag: e.tagName,
      type: e.getAttribute("type") || "",
      text: (e.innerText || e.value || e.getAttribute("aria-label") || e.getAttribute("placeholder") || "").trim().replace(/\s+/g, " ").slice(0, 140),
      name: e.getAttribute("name") || "",
      id: e.id || "",
    }))
  ).catch((e) => [{ error: e.message }]);
  fs.writeFileSync("office_depot_current_fields.json", JSON.stringify(fields, null, 2), "utf8");
  log("- Office Depot: captured current field state.");
}

(async () => {
  const browser = await chromium.connectOverCDP("http://127.0.0.1:9333");
  const context = browser.contexts()[0];
  await walmartEmail(context);
  await salvationSearch(context);
  await officeDepotInspect(context);
  await browser.close();
})();
