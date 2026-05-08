from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Inches, Pt, RGBColor
from docx.oxml import OxmlElement
from docx.oxml.ns import qn


OUT_DOCX = "Nathaniel_Moreland_Stocking_Labor_Resume.docx"


def set_cell_text(cell, text, bold=False):
    cell.text = ""
    p = cell.paragraphs[0]
    r = p.add_run(text)
    r.bold = bold
    r.font.name = "Arial"
    r.font.size = Pt(9)


def add_rule(paragraph, color="BFBFBF", size="8"):
    p = paragraph._p
    pPr = p.get_or_add_pPr()
    pBdr = pPr.find(qn("w:pBdr"))
    if pBdr is None:
        pBdr = OxmlElement("w:pBdr")
        pPr.append(pBdr)
    bottom = OxmlElement("w:bottom")
    bottom.set(qn("w:val"), "single")
    bottom.set(qn("w:sz"), size)
    bottom.set(qn("w:space"), "1")
    bottom.set(qn("w:color"), color)
    pBdr.append(bottom)


def style_run(run, size=9, bold=False, color=None):
    run.font.name = "Arial"
    run.font.size = Pt(size)
    run.bold = bold
    if color:
        run.font.color.rgb = RGBColor.from_string(color)


def add_section_heading(doc, text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(7)
    p.paragraph_format.space_after = Pt(2)
    r = p.add_run(text)
    style_run(r, size=9.5, bold=True, color="1F4E79")
    add_rule(p, color="D9E2F3", size="6")


def add_bullet(doc, text):
    p = doc.add_paragraph(style="List Bullet")
    p.paragraph_format.left_indent = Inches(0.22)
    p.paragraph_format.first_line_indent = Inches(-0.12)
    p.paragraph_format.space_after = Pt(1.5)
    p.paragraph_format.line_spacing = 1.0
    r = p.add_run(text)
    style_run(r, size=8.7)


def add_job(doc, title, employer, dates, bullets):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(3)
    p.paragraph_format.space_after = Pt(0)
    r = p.add_run(f"{title} | {employer} | {dates}")
    style_run(r, size=9, bold=True)
    for bullet in bullets:
        add_bullet(doc, bullet)


def build_resume():
    doc = Document()
    section = doc.sections[0]
    section.top_margin = Inches(0.45)
    section.bottom_margin = Inches(0.45)
    section.left_margin = Inches(0.55)
    section.right_margin = Inches(0.55)

    styles = doc.styles
    normal = styles["Normal"]
    normal.font.name = "Arial"
    normal.font.size = Pt(9)

    title = doc.add_paragraph()
    title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    title.paragraph_format.space_after = Pt(0)
    r = title.add_run("NATHANIEL MORELAND")
    style_run(r, size=16, bold=True, color="1F4E79")

    contact = doc.add_paragraph()
    contact.alignment = WD_ALIGN_PARAGRAPH.CENTER
    contact.paragraph_format.space_after = Pt(4)
    r = contact.add_run(
        "1310 North 48th Avenue, Omaha, NE 68132 | (402) 850-4532 | nmoreland51@gmail.com"
    )
    style_run(r, size=8.5)

    add_section_heading(doc, "OBJECTIVE")
    p = doc.add_paragraph()
    p.paragraph_format.space_after = Pt(2)
    r = p.add_run(
        "Reliable part-time team member seeking stocking, donation processing, general labor, "
        "or entry-level warehouse work where I can support safe, organized, fast-paced operations."
    )
    style_run(r, size=9)

    add_section_heading(doc, "PROFESSIONAL SUMMARY")
    for item in [
        "3+ years of fast-paced team experience with customer support, cleaning standards, and dependable shift coverage.",
        "Comfortable stocking, organizing, lifting, carrying, cleaning, and keeping work areas safe and ready for the next task.",
        "Able to lift and carry up to 50 pounds; quick learner with strong attention to detail and safety procedures.",
        "Available Thursday, Friday, Saturday, and Sunday with open availability on those days.",
    ]:
        add_bullet(doc, item)

    add_section_heading(doc, "CORE SKILLS")
    table = doc.add_table(rows=2, cols=4)
    table.style = "Table Grid"
    skills = [
        "Stocking & Replenishment",
        "Donation Sorting",
        "Inventory Support",
        "General Labor",
        "Safety & Cleanliness",
        "Team Collaboration",
        "Customer Assistance",
        "POS Systems",
    ]
    for i, skill in enumerate(skills):
        set_cell_text(table.cell(i // 4, i % 4), skill)

    add_section_heading(doc, "PROFESSIONAL EXPERIENCE")
    add_job(
        doc,
        "Crew Member",
        "Wendy's, Omaha, NE",
        "November 2023 - January 2026",
        [
            "Maintained clean, organized work areas while following safety, sanitation, and shift procedures.",
            "Worked quickly during high-volume periods while staying accurate, calm, and team-focused.",
            "Supported inventory, restocking, and product rotation so workstations stayed supplied and ready.",
            "Operated POS and computer systems accurately while handling customer needs and resolving concerns.",
            "Trained in multiple roles and earned Crew Leader and Shift Supervisor certifications.",
        ],
    )
    add_job(
        doc,
        "Carhop",
        "Sonic Drive-In, Omaha, NE",
        "January 2022 - April 2024",
        [
            "Handled fast-paced outdoor work while staying organized, reliable, and attentive to safety.",
            "Carried items, restocked supplies, cleaned assigned areas, and supported teammates during rush periods.",
            "Used POS systems, smartphones, and tablets to process orders and payments accurately.",
            "Communicated clearly with team members to keep operations moving and customer issues resolved.",
        ],
    )

    add_section_heading(doc, "EDUCATION")
    p = doc.add_paragraph()
    p.paragraph_format.space_after = Pt(2)
    r = p.add_run("High School Diploma | Bryan High School, Omaha, NE")
    style_run(r, size=9)

    add_section_heading(doc, "ADDITIONAL QUALIFICATIONS")
    for item in [
        "Part-time availability: Thursday, Friday, Saturday, and Sunday only; open availability on those days.",
        "Able to lift and carry up to 50 pounds.",
        "Strong work ethic, professional presentation, and references available upon request.",
    ]:
        add_bullet(doc, item)

    doc.save(OUT_DOCX)


if __name__ == "__main__":
    build_resume()
