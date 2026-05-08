const { chromium } = require("playwright");
const fs = require("fs");

const resumeDocx = "C:\\Users\\Nmore\\Documents\\Codex\\2026-04-30\\hewwo\\Nathaniel_Moreland_Stocking_Labor_Resume.docx";
const applicant = {
  firstName: "Nathaniel",
  lastName: "Moreland",
  fullName: "Nathaniel Moreland",
  email: "nmoreland51@gmail.com",
  phone: "4028504532",
  address1: "1310 North 48th Avenue",
  city: "Omaha",
  state: "NE",
  zip: "68132",
  availability:
    "Available Thursday, Friday, Saturday, and Sunday with open availability on those days. Not available Monday, Tuesday, or Wednesday.",
};

function log(line) {
  fs.appendFileSync("application_automation_log.md", line + "\n", "utf8");
  console.log(line);
}

async function clickOne(page, loc, label) {
  const count = await loc.count().catch(() => 0);
  if (count === 1 && await loc.isVisible().catch(() => false)) {
    await loc.click({ timeout: 10000 });
    await page.waitForLoadState("domcontentloaded", { timeout: 10000 }).catch(() => {});
    log(`- Clicked ${label}`);
    return true;
  }
  log(`- Did not click ${label}; count=${count}`);
  return false;
}

async function fillBySelector(page, selector, value, label) {
  const loc = page.locator(selector);
  const count = await loc.count().catch(() => 0);
  if (count === 1) {
    await loc.fill(value, { timeout: 10000 }).catch(async () => {
      await loc.click({ timeout: 5000 });
      await loc.press("Control+A", { timeout: 5000 }).catch(() => {});
      await loc.type(value, { timeout: 10000 });
    });
    log(`- Filled ${label}`);
    return true;
  }
  log(`- Did not fill ${label}; count=${count}`);
  return false;
}

async function officeDepot(context) {
  const page = context.pages().find((p) => p.url().includes("oraclecloud.com") && p.url().includes("100949"));
  if (!page) {
    log("\n## Office Depot continuation\n- No Office Depot application page found.");
    return;
  }
  log("\n## Office Depot continuation");
  await page.bringToFront();
  await page.locator('input[type="file"]').first().setInputFiles(resumeDocx).catch((e) => log(`- Resume import not set: ${e.message}`));
  await fillBySelector(page, 'input[name="lastName"]', applicant.lastName, "last name");
  await fillBySelector(page, 'input[name="firstName"]', applicant.firstName, "first name");
  await fillBySelector(page, 'input[name="email"]', applicant.email, "email");
  await fillBySelector(page, 'input[placeholder="Phone Number"]', applicant.phone, "phone");
  await fillBySelector(page, 'input[name="addressLine1"]', applicant.address1, "address");
  await fillBySelector(page, 'input[name="postalCode"]', applicant.zip, "zip");
  await fillBySelector(page, 'input[name="city"]', applicant.city, "city");
  await fillBySelector(page, 'input[name="region2"]', applicant.state, "state");
  await page.screenshot({ path: "screenshot_office_depot_filled.png", fullPage: false }).catch(() => {});
  log("- Stopped before application questions, tax credits, EEO, e-signature, and submit.");
}

async function walmart(context) {
  log("\n## Walmart continuation");
  const page = await context.newPage();
  await page.goto("https://careers.walmart.com/us/en/jobs/CP-4139-9048", { waitUntil: "domcontentloaded", timeout: 45000 });
  await page.screenshot({ path: "screenshot_walmart_direct.png", fullPage: false }).catch(() => {});
  await clickOne(page, page.getByRole("link", { name: "Apply now", exact: false }).or(page.getByRole("button", { name: "Apply now", exact: false })), "Walmart Apply now");
  await page.screenshot({ path: "screenshot_walmart_after_apply.png", fullPage: false }).catch(() => {});
  log(`- Current URL: ${page.url()}`);
}

async function goodwill(context) {
  log("\n## Goodwill continuation");
  const page = context.pages().find((p) => p.url().includes("goodwillomaha.org/careers")) || await context.newPage();
  if (!page.url().includes("goodwillomaha.org/careers")) await page.goto("https://goodwillomaha.org/careers/", { waitUntil: "domcontentloaded" });
  await page.bringToFront();
  await clickOne(page, page.getByRole("link", { name: "Jump To Job Openings", exact: false }).or(page.getByRole("button", { name: "Jump To Job Openings", exact: false })), "Goodwill Jump To Job Openings");
  await page.waitForLoadState("domcontentloaded", { timeout: 10000 }).catch(() => {});
  await page.screenshot({ path: "screenshot_goodwill_jobs.png", fullPage: false }).catch(() => {});
  const text = await page.locator("body").innerText({ timeout: 10000 }).catch(() => "");
  const excerpt = text.split(/\n/).filter((l) => /production|donation|retail|associate|part/i.test(l)).slice(0, 30).join("\n");
  fs.writeFileSync("goodwill_jobs_excerpt.txt", excerpt, "utf8");
  log("- Captured Goodwill job openings excerpt.");
}

async function salvationArmy(context) {
  log("\n## Salvation Army continuation");
  const page = context.pages().find((p) => p.url().includes("salvationarmy")) || await context.newPage();
  await page.goto("https://www.salvationarmyusa.org/usa-central-territory/employment-opportunites/", { waitUntil: "domcontentloaded", timeout: 45000 });
  await clickOne(page, page.getByRole("link", { name: "Search Current Openings", exact: false }), "Search Current Openings");
  await page.waitForLoadState("domcontentloaded", { timeout: 15000 }).catch(() => {});
  await page.screenshot({ path: "screenshot_salvation_army_jobs.png", fullPage: false }).catch(() => {});
  log(`- Current URL: ${page.url()}`);
}

async function homeDepot(context) {
  log("\n## Home Depot continuation");
  const page = context.pages().find((p) => p.url().includes("brassring.com") && p.url().includes("Applypage"));
  if (!page) {
    log("- No Home Depot application page found.");
    return;
  }
  await page.bringToFront();
  await clickOne(page, page.getByRole("button", { name: "Let's get started", exact: false }), "Home Depot Let's get started");
  await page.screenshot({ path: "screenshot_home_depot_started.png", fullPage: false }).catch(() => {});
  log(`- Current URL: ${page.url()}`);
}

(async () => {
  const browser = await chromium.connectOverCDP("http://127.0.0.1:9333");
  const context = browser.contexts()[0];
  await walmart(context);
  await officeDepot(context);
  await goodwill(context);
  await salvationArmy(context);
  await homeDepot(context);
  await browser.close();
})();
