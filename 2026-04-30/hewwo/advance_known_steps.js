const { chromium } = require("playwright");
const fs = require("fs");

function log(line) {
  fs.appendFileSync("application_automation_log.md", line + "\n", "utf8");
  console.log(line);
}

async function homeDepotKnownStep(context) {
  const page = context.pages().find(async (p) => (await p.title()).includes("Current Employee"));
  const pages = context.pages();
  let hd = null;
  for (const p of pages) {
    const title = await p.title().catch(() => "");
    if (title.includes("Current Employee")) hd = p;
  }
  if (!hd) {
    log("Home Depot known step: current employee page not found.");
    return;
  }
  await hd.bringToFront();
  const no = hd.getByText("No", { exact: true });
  if (await no.count() === 1) {
    await no.click();
    log("- Home Depot: selected No for current employee.");
  }
  const save = hd.getByRole("button", { name: "Save and continue", exact: false });
  if (await save.count() === 1) {
    await save.click();
    await hd.waitForLoadState("domcontentloaded", { timeout: 10000 }).catch(() => {});
    log("- Home Depot: clicked Save and continue.");
  }
  await hd.screenshot({ path: "screenshot_home_depot_after_current_employee.png", fullPage: false }).catch(() => {});
  const text = await hd.locator("body").innerText({ timeout: 5000 }).catch(() => "");
  fs.writeFileSync("home_depot_current_step.txt", text, "utf8");
}

async function salvationArmyKnownStep(context) {
  let sa = null;
  for (const p of context.pages()) {
    if (p.url().includes("employment-opportunites")) sa = p;
  }
  if (!sa) return;
  await sa.bringToFront();
  const link = sa.locator('a[href*="recruiting.adp.com"]').first();
  if (await link.count() >= 1) {
    await link.click();
    await sa.waitForLoadState("domcontentloaded", { timeout: 15000 }).catch(() => {});
    log("- Salvation Army: opened ADP current openings link.");
    await sa.screenshot({ path: "screenshot_salvation_army_adp.png", fullPage: false }).catch(() => {});
  }
}

async function walmartKnownStep(context) {
  let wm = null;
  for (const p of context.pages()) {
    if (p.url().includes("CP-4139-9048")) wm = p;
  }
  if (!wm) return;
  await wm.bringToFront();
  const btns = wm.getByRole("button", { name: "Apply now", exact: false });
  const links = wm.getByRole("link", { name: "Apply now", exact: false });
  if (await btns.count() > 0) {
    await btns.first().click();
    log("- Walmart: clicked Apply now button.");
  } else if (await links.count() > 0) {
    await links.first().click();
    log("- Walmart: clicked Apply now link.");
  } else {
    await wm.mouse.click(710, 756);
    log("- Walmart: clicked Apply area by coordinates.");
  }
  await wm.waitForLoadState("domcontentloaded", { timeout: 15000 }).catch(() => {});
  await wm.screenshot({ path: "screenshot_walmart_after_known_click.png", fullPage: false }).catch(() => {});
}

(async () => {
  const browser = await chromium.connectOverCDP("http://127.0.0.1:9333");
  const context = browser.contexts()[0];
  await homeDepotKnownStep(context);
  await salvationArmyKnownStep(context);
  await walmartKnownStep(context);
  await browser.close();
})();
