const { chromium } = require("playwright");
const fs = require("fs");

const CDP = "http://127.0.0.1:9333";
const resumeDocx = "C:\\Users\\Nmore\\Documents\\Codex\\2026-04-30\\hewwo\\Nathaniel_Moreland_Stocking_Labor_Resume.docx";
const resumePdf = "C:\\Users\\Nmore\\Documents\\Codex\\2026-04-30\\hewwo\\Nathaniel_Moreland_Stocking_Labor_Resume.pdf";

const jobs = [
  {
    key: "walmart",
    name: "Walmart Neighborhood Market Stocker",
    url: "https://careers.walmart.com/results?q=Stocker&location=360%20N%20Saddle%20Creek%20Rd%2C%20Omaha%2C%20NE%2068131",
  },
  {
    key: "office_depot",
    name: "Office Depot Dodge Street",
    url: "https://careers.officedepot.com/en/jobs/17436162-retail-part-time-store-associate-dodge-street",
  },
  {
    key: "goodwill",
    name: "Goodwill Omaha Careers",
    url: "https://goodwillomaha.org/careers/",
  },
  {
    key: "salvation_army",
    name: "Salvation Army Careers",
    url: "https://centralusa.salvationarmy.org/usc/careers/",
  },
  {
    key: "home_depot",
    name: "Home Depot Freight Receiving",
    url: "https://careers.homedepot.com/job/6958040/freight-receiving-omaha-ne",
  },
];

const applicant = {
  firstName: "Nathaniel",
  lastName: "Moreland",
  fullName: "Nathaniel Moreland",
  email: "nmoreland51@gmail.com",
  phone: "4028504532",
  phoneFormatted: "(402) 850-4532",
  address1: "1310 North 48th Avenue",
  city: "Omaha",
  state: "NE",
  zip: "68132",
  availability:
    "Available Thursday, Friday, Saturday, and Sunday with open availability on those days. Not available Monday, Tuesday, or Wednesday.",
  interest:
    "I am looking for a reliable part-time role where I can support stocking, donation processing, freight, or general labor work. I am dependable, comfortable working in fast-paced environments, and able to lift and carry up to 50 pounds. I also have experience keeping work areas organized, helping customers, and working with a team to get tasks done efficiently.",
};

function log(line) {
  fs.appendFileSync("application_automation_log.md", line + "\n", "utf8");
  console.log(line);
}

async function safeClick(page, candidates, description) {
  for (const candidate of candidates) {
    try {
      const loc =
        candidate.role
          ? page.getByRole(candidate.role, { name: candidate.name, exact: candidate.exact ?? false })
          : candidate.text
            ? page.getByText(candidate.text, { exact: candidate.exact ?? false })
            : page.locator(candidate.selector);
      const count = await loc.count();
      if (count === 1 && await loc.isVisible().catch(() => false)) {
        await loc.click({ timeout: 8000 });
        log(`- Clicked ${description}: ${candidate.name || candidate.text || candidate.selector}`);
        await page.waitForLoadState("domcontentloaded", { timeout: 10000 }).catch(() => {});
        return true;
      }
    } catch (_) {}
  }
  log(`- Could not click ${description}.`);
  return false;
}

async function fillKnownFields(page) {
  const fields = [
    { labels: ["First Name", "First name", "Legal First Name"], value: applicant.firstName },
    { labels: ["Last Name", "Last name", "Legal Last Name"], value: applicant.lastName },
    { labels: ["Full Name", "Name"], value: applicant.fullName },
    { labels: ["Email", "Email Address", "E-mail"], value: applicant.email },
    { labels: ["Phone", "Phone Number", "Mobile Phone", "Primary Phone"], value: applicant.phoneFormatted },
    { labels: ["Address", "Address Line 1", "Street Address"], value: applicant.address1 },
    { labels: ["City"], value: applicant.city },
    { labels: ["Zip", "ZIP", "Postal Code", "Zip Code"], value: applicant.zip },
    { labels: ["Availability", "Available hours", "Schedule", "Additional Information"], value: applicant.availability },
    { labels: ["Why are you interested", "Cover Letter", "Message"], value: applicant.interest },
  ];

  let filled = 0;
  for (const field of fields) {
    for (const label of field.labels) {
      try {
        const loc = page.getByLabel(label, { exact: false });
        const count = await loc.count();
        if (count === 1 && await loc.isVisible().catch(() => false)) {
          await loc.fill(field.value, { timeout: 5000 });
          filled += 1;
          log(`- Filled field: ${label}`);
          break;
        }
      } catch (_) {}
      try {
        const loc = page.getByPlaceholder(label, { exact: false });
        const count = await loc.count();
        if (count === 1 && await loc.isVisible().catch(() => false)) {
          await loc.fill(field.value, { timeout: 5000 });
          filled += 1;
          log(`- Filled placeholder: ${label}`);
          break;
        }
      } catch (_) {}
    }
  }
  return filled;
}

async function uploadResumeIfPresent(page) {
  const inputs = page.locator('input[type="file"]');
  const count = await inputs.count().catch(() => 0);
  if (!count) return false;
  for (let i = 0; i < count; i += 1) {
    const input = inputs.nth(i);
    try {
      await input.setInputFiles(resumeDocx, { timeout: 8000 });
      log("- Uploaded DOCX resume.");
      return true;
    } catch (_) {
      try {
        await input.setInputFiles(resumePdf, { timeout: 8000 });
        log("- Uploaded PDF resume.");
        return true;
      } catch (_) {}
    }
  }
  return false;
}

async function stopIfSensitive(page, key) {
  const visible = await page.locator("body").innerText({ timeout: 5000 }).catch(() => "");
  const lower = visible.toLowerCase();
  const sensitive = [
    "captcha",
    "i certify",
    "certify that",
    "signature",
    "background check",
    "criminal",
    "misdemeanor",
    "arrest",
    "conviction",
    "guilty",
    "felony",
    "create account",
    "password",
    "submit application",
    "submit my application",
    "final submit",
  ];
  const found = sensitive.filter((s) => lower.includes(s));
  if (found.length) {
    log(`- STOP checkpoint on ${key}: page contains ${found.join(", ")}.`);
    return true;
  }
  return false;
}

async function processJob(context, job) {
  const page = await context.newPage();
  page.setDefaultTimeout(10000);
  log(`\n## ${job.name}`);
  await page.goto(job.url, { waitUntil: "domcontentloaded", timeout: 45000 });
  log(`- Opened: ${await page.title()} | ${page.url()}`);

  await page.screenshot({ path: `screenshot_${job.key}_start.png`, fullPage: false }).catch(() => {});

  if (await stopIfSensitive(page, job.key)) return;

  if (job.key === "goodwill") {
    await safeClick(page, [
      { role: "link", name: "Careers" },
      { role: "link", name: "Jobs" },
      { role: "link", name: "Apply" },
      { text: "View Open Positions" },
      { text: "Open Positions" },
    ], "Goodwill jobs link");
  } else if (job.key === "salvation_army") {
    await safeClick(page, [
      { role: "link", name: "Search Jobs" },
      { role: "link", name: "View Jobs" },
      { role: "button", name: "Search Jobs" },
      { text: "Search Jobs" },
    ], "Salvation Army jobs search");
  } else {
    await safeClick(page, [
      { role: "link", name: "Apply" },
      { role: "button", name: "Apply" },
      { role: "link", name: "Apply Now" },
      { role: "button", name: "Apply Now" },
      { text: "Apply Now" },
      { text: "Apply" },
    ], "apply button");
  }

  await page.waitForLoadState("domcontentloaded", { timeout: 10000 }).catch(() => {});
  await fillKnownFields(page);
  await uploadResumeIfPresent(page);
  await page.screenshot({ path: `screenshot_${job.key}_progress.png`, fullPage: false }).catch(() => {});
  await stopIfSensitive(page, job.key);
  log(`- Current URL: ${page.url()}`);
}

(async () => {
  fs.writeFileSync("application_automation_log.md", "# Application Automation Log\n", "utf8");
  const browser = await chromium.connectOverCDP(CDP);
  const context = browser.contexts()[0] || await browser.newContext();
  for (const job of jobs) {
    await processJob(context, job);
  }
  log("\nDone with automation pass. Browser remains open for user review.");
})();
