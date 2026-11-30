from reportlab.lib.pagesizes import letter
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.units import inch
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY
from reportlab.lib.colors import HexColor
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, HRFlowable

OUTPUT = r"f:\Study\Data Warehousing\Personal_Project_Geo-Special Database Implementation\Capstone_Preliminary_Idea.pdf"

NAVY = HexColor("#1a365d")
RULE = HexColor("#2c5282")
BODY = HexColor("#1a202c")
MUTED = HexColor("#4a5568")


def build():
    doc = SimpleDocTemplate(
        OUTPUT,
        pagesize=letter,
        leftMargin=0.9 * inch,
        rightMargin=0.9 * inch,
        topMargin=0.75 * inch,
        bottomMargin=0.7 * inch,
        title="Capstone Preliminary Idea: Interactive Geospatial Crash Risk Forecasting",
        author="Capstone Submission",
        subject="Preliminary idea for capstone project",
    )

    styles = {
        "kicker": ParagraphStyle(
            "kicker",
            fontName="Times-Bold",
            fontSize=9.5,
            leading=12,
            textColor=NAVY,
            alignment=TA_CENTER,
            spaceAfter=2,
            tracking=1.2,
        ),
        "title": ParagraphStyle(
            "title",
            fontName="Times-Bold",
            fontSize=15.5,
            leading=19,
            textColor=NAVY,
            alignment=TA_CENTER,
            spaceBefore=4,
            spaceAfter=4,
        ),
        "subtitle": ParagraphStyle(
            "subtitle",
            fontName="Times-Italic",
            fontSize=11,
            leading=14,
            textColor=MUTED,
            alignment=TA_CENTER,
            spaceAfter=8,
        ),
        "meta": ParagraphStyle(
            "meta",
            fontName="Times-Roman",
            fontSize=10.5,
            leading=14,
            textColor=BODY,
            alignment=TA_CENTER,
            spaceAfter=2,
        ),
        "heading": ParagraphStyle(
            "heading",
            fontName="Times-Bold",
            fontSize=12,
            leading=15,
            textColor=NAVY,
            spaceBefore=11,
            spaceAfter=5,
        ),
        "body": ParagraphStyle(
            "body",
            fontName="Times-Roman",
            fontSize=11,
            leading=15,
            textColor=BODY,
            alignment=TA_JUSTIFY,
            spaceAfter=7,
        ),
        "bullet": ParagraphStyle(
            "bullet",
            fontName="Times-Roman",
            fontSize=11,
            leading=15,
            textColor=BODY,
            alignment=TA_JUSTIFY,
            leftIndent=16,
            firstLineIndent=0,
            spaceAfter=5,
            bulletIndent=2,
        ),
        "close": ParagraphStyle(
            "close",
            fontName="Times-Roman",
            fontSize=11,
            leading=15,
            textColor=BODY,
            alignment=TA_JUSTIFY,
            spaceBefore=4,
            spaceAfter=0,
        ),
        "footer": ParagraphStyle(
            "footer",
            fontName="Times-Italic",
            fontSize=9,
            leading=12,
            textColor=MUTED,
            alignment=TA_CENTER,
            spaceBefore=10,
        ),
    }

    story = []
    story.append(Paragraph("CAPSTONE PROJECT &mdash; PRELIMINARY IDEA", styles["kicker"]))
    story.append(Paragraph("Interactive Geospatial Crash Risk Forecasting<br/>for Metro Vancouver", styles["title"]))
    story.append(Paragraph("Extending an existing geospatial crash database into a demonstrable analysis platform", styles["subtitle"]))
    story.append(Paragraph("Student: [Your Name] &nbsp;&nbsp;|&nbsp;&nbsp; Date: 21 September 2026", styles["meta"]))
    story.append(Spacer(1, 8))
    story.append(HRFlowable(width="100%", thickness=1.25, color=RULE, spaceAfter=4))

    story.append(Paragraph("1. What I Already Have", styles["heading"]))
    story.append(Paragraph(
        "I have an existing geospatial database implementation built with ASP.NET Core MVC, "
        "PostgreSQL/PostGIS, and Leaflet. The system stores approximately 74,000 Lower Mainland "
        "traffic-crash records, including coordinates, location name, municipality, crash type, "
        "month, year, and crash count. It already supports interactive map visualization, filtering "
        "by time and crash type, spatial queries, and basic CRUD operations. I also have an early "
        "prototype that uses Poisson rates to estimate crash likelihood at known locations. In short, "
        "the current project can show <i>where crashes have happened</i>, but the interface is still "
        "basic and the prediction layer is not yet a complete, well-evaluated capstone feature.",
        styles["body"],
    ))

    story.append(Paragraph("2. What I Plan to Pursue", styles["heading"]))
    story.append(Paragraph(
        "I would like to extend this project into a crash-risk analysis platform that helps users "
        "identify <i>where crashes are more likely in a future time window</i>, rather than only "
        "browsing historical points. Because the dataset is monthly and location-based, I will frame "
        "the work as <b>hotspot risk forecasting</b>&mdash;ranking historically active intersections "
        "and areas by predicted risk&mdash;not as exact prediction of new crash coordinates or "
        "real-time accident alerts. The capstone development would focus on two tightly related parts:",
        styles["body"],
    ))
    story.append(Paragraph(
        "<b>1. User interface.</b> Rebuild the current pages into a clearer analysis product: a "
        "dashboard of crash trends and high-risk locations; an improved historical map with search, "
        "filters, and heatmap/hotspot views; and a prediction map where users can inspect an "
        "intersection and see expected crash counts for the next 30 or 90 days.",
        styles["bullet"],
    ))
    story.append(Paragraph(
        "<b>2. Spatial risk prediction.</b> Use the existing monthly location-level data to estimate "
        "future risk at known crash sites. The main method would be a location-specific Poisson "
        "(or similar count) model based on historical crash rates, optionally compared with a spatial "
        "hotspot or kernel-density view for regional patterns.",
        styles["bullet"],
    ))

    story.append(Paragraph("3. Experimental / Development Direction", styles["heading"]))
    story.append(Paragraph(
        "I will treat earlier years as training data and later years as a hold-out set, then check "
        "whether the highest-ranked locations remain high-crash sites. I will also document the limits "
        "of the data: there is no hour of day, day of week, weather, or traffic volume, so the model "
        "cannot claim precise spatiotemporal prediction. The intended outcome is a demonstrable system "
        "plus a clear evaluation, suitable for a capstone rather than an overstated forecasting claim.",
        styles["body"],
    ))
    story.append(Paragraph(
        "This is the one idea I want to pursue. It builds directly on work I already have, is feasible "
        "with the current dataset and stack, and produces both an improved interface and an interpretable "
        "geospatial prediction component.",
        styles["close"],
    ))

    doc.build(story)
    print(OUTPUT)


if __name__ == "__main__":
    build()
