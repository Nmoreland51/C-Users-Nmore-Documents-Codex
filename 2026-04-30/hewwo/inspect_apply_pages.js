const { chromium } = require("playwright");
const fs = require("fs");

(async () => {
  const browser = await chromium.connectOverCDP("http://127.0.0.1:9333");
  const context = browser.contexts()[0];
  const pages = context.pages();
  let out = "# Apply Page Inspection\n\n";
  for (const page of pages) {
    const url = page.url();
    if (url.includes("mail.google.com") || url.startsWith("chrome://")) continue;
    const title = await page.title().catch(() => "");
    out += `## ${title}\n${url}\n\n`;
    const buttons = await page.locator("button, a").evaluateAll((els) =>
      els.slice(0, 80).map((el) => ({
        text: (el.innerText || el.textContent || "").trim().replace(/\s+/g, " ").slice(0, 120),
        href: el.href || "",
        type: el.tagName,
      }))
    ).catch((e) => [{ text: `ERR ${e.message}`, href: "", type: "" }]);
    out += "Links/buttons:\n";
    for (const b of buttons.filter((x) => x.text || x.href).slice(0, 40)) {
      out += `- ${b.type}: ${b.text} ${b.href ? `(${b.href})` : ""}\n`;
    }
    const inputs = await page.locator("input, textarea, select").evaluateAll((els) =>
      els.slice(0, 80).map((el) => ({
        tag: el.tagName,
        type: el.getAttribute("type") || "",
        name: el.getAttribute("name") || "",
        id: el.getAttribute("id") || "",
        label: el.getAttribute("aria-label") || el.getAttribute("placeholder") || "",
        value: el.value || "",
      }))
    ).catch((e) => [{ tag: "ERR", type: e.message, name: "", id: "", label: "", value: "" }]);
    out += "\nFields:\n";
    for (const i of inputs.slice(0, 40)) {
      out += `- ${i.tag} type=${i.type} name=${i.name} id=${i.id} label=${i.label} value=${i.value ? "[has value]" : ""}\n`;
    }
    out += "\n";
  }
  fs.writeFileSync("apply_page_inspection.md", out, "utf8");
  console.log(out);
  await browser.close();
})();
