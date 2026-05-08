const { chromium } = require("playwright");
const fs = require("fs");

function log(line) {
  fs.appendFileSync("application_automation_log.md", line + "\n", "utf8");
  console.log(line);
}

async function salvationSearchAgain(context) {
  let sa = null;
  for (const p of context.pages()) if (p.url().includes("myjobs.adp.com/salvarmycareers")) sa = p;
  if (!sa) return;
  await sa.bringToFront();
  await sa.keyboard.press("Home").catch(() => {});
  await sa.waitForLoadState("domcontentloaded", { timeout: 10000 }).catch(() => {});
  const inputs = sa.locator("input");
  const count = await inputs.count();
  if (count >= 2) {
    await inputs.nth(0).fill("thrift");
    await inputs.nth(1).fill("Omaha");
  }
  const searchButtons = sa.getByRole("button", { name: "Search", exact: true });
  const bcount = await searchButtons.count().catch(() => 0);
  if (bcount >= 1) {
    await searchButtons.first().click();
    log("- Salvation Army: clicked Search.");
    await sa.waitForLoadState("domcontentloaded", { timeout: 15000 }).catch(() => {});
  }
  await sa.screenshot({ path: "screenshot_salvation_army_search_again.png", fullPage: false }).catch(() => {});
  fs.writeFileSync("salvation_army_search_again.txt", await sa.locator("body").innerText({ timeout: 8000 }).catch(() => ""), "utf8");
}

async function officeDepotSummary(context) {
  let od = null;
  for (const p of context.pages()) if (p.url().includes("oraclecloud.com") && p.url().includes("100949")) od = p;
  if (!od) return;
  await od.bringToFront();
  const summary = od.locator("#oda-work-summary-text-area\\|input");
  if (await summary.count() === 1) {
    await summary.fill("Reliable part-time applicant seeking stocking, freight, donation processing, inventory support, or entry-level warehouse work. Available Thursday, Friday, Saturday, and Sunday with open availability on those days. Able to lift and carry up to 50 pounds.");
    log("- Office Depot: filled candidate summary.");
  }
  await od.screenshot({ path: "screenshot_office_depot_summary.png", fullPage: false }).catch(() => {});
}

(async () => {
  const browser = await chromium.connectOverCDP("http://127.0.0.1:9333");
  const context = browser.contexts()[0];
  await salvationSearchAgain(context);
  await officeDepotSummary(context);
  await browser.close();
})();
