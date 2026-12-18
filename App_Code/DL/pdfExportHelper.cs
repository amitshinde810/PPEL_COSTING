
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.IO;

using iTextSharp.text;
using iTextSharp.text.pdf;

public class pdfExportHelper
{
    // =========================================
    // OLD METHOD - BACKWARD COMPATIBILITY
    // =========================================

    public static void ExportDataTableToPDF(
        Page page,
        DataTable dt,
        string reportTitle,
        string fileName)
    {
        ExportDataTableToPDF(
            page,
            dt,
            reportTitle,
            fileName,
            "",
            "POOJAA PRECISION ENGG. LIMITED"
        );
    }

    // =========================================
    // MAIN PDF EXPORT FUNCTION
    // =========================================

    public static void ExportDataTableToPDF(
        Page page,
        DataTable dt,
        string reportTitle,
        string fileName,
        string docNo,
        string companyName)
    {
        if (dt == null || dt.Columns.Count == 0)
            throw new Exception("No columns available for export.");

        HttpResponse response = HttpContext.Current.Response;

        using (MemoryStream ms = new MemoryStream())
        {
            Document document = new Document(
                PageSize.A4.Rotate(), 20, 20, 110, 30);

            PdfWriter writer = PdfWriter.GetInstance(document, ms);

            string logoPath = HttpContext.Current.Server.MapPath(
                "~/assets/img/logo.jpg");

            PDFHeaderEvent headerEvent = new PDFHeaderEvent(
                logoPath,
                reportTitle,
                docNo,
                companyName
            );

            writer.PageEvent = headerEvent;

            document.Open();

            iTextSharp.text.Font headerFont =
                FontFactory.GetFont("Arial", 8, Font.BOLD);

            iTextSharp.text.Font cellFont =
                FontFactory.GetFont("Arial", 8, Font.NORMAL);

            // =====================================
            // CALCULATE COLUMN WIDTHS AS PER DATA
            // =====================================

            int colCount = dt.Columns.Count;

            float[] columnWidths = new float[colCount];

            BaseFont baseFont = BaseFont.CreateFont(
                BaseFont.HELVETICA,
                BaseFont.WINANSI,
                BaseFont.NOT_EMBEDDED
            );

            for (int i = 0; i < colCount; i++)
            {
                float maxWidth = 0;

                string heading = dt.Columns[i].ColumnName;

                maxWidth = baseFont.GetWidthPoint(
                    heading, 8f);

                foreach (DataRow dr in dt.Rows)
                {
                    string value = "";

                    if (dr[i] != DBNull.Value)
                    {
                        if (dt.Columns[i].DataType == typeof(DateTime))
                        {
                            value = Convert.ToDateTime(dr[i])
                                .ToString("dd-MMM-yyyy");
                        }
                        else
                        {
                            value = Convert.ToString(dr[i]);
                        }
                    }

                    float currentWidth =
                        baseFont.GetWidthPoint(value, 8f);

                    if (currentWidth > maxWidth)
                        maxWidth = currentWidth;
                }

                // Add padding
                maxWidth = maxWidth + 12f;

                // Minimum width
                if (maxWidth < 30f)
                    maxWidth = 30f;

                // Maximum width
                if (maxWidth > 180f)
                    maxWidth = 180f;

                columnWidths[i] = maxWidth;
            }

            // =====================================
            // CREATE DATA TABLE
            // =====================================

            PdfPTable table = new PdfPTable(colCount);

            table.WidthPercentage = 100;
            table.SetWidths(columnWidths);
            table.HeaderRows = 1;

            // =====================================
            // COLUMN HEADERS
            // =====================================

            foreach (DataColumn col in dt.Columns)
            {
                PdfPCell cell = new PdfPCell(
                    new Phrase(col.ColumnName, headerFont));

                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell.Padding = 4;
                cell.BorderWidth = 0.5f;

                table.AddCell(cell);
            }

            // =====================================
            // DATA ROWS
            // =====================================

            foreach (DataRow dr in dt.Rows)
            {
                for (int i = 0; i < colCount; i++)
                {
                    string value = "";

                    if (dr[i] != DBNull.Value)
                    {
                        if (dt.Columns[i].DataType == typeof(DateTime))
                        {
                            value = Convert.ToDateTime(dr[i])
                                .ToString("dd-MMM-yyyy");
                        }
                        else
                        {
                            value = Convert.ToString(dr[i]);
                        }
                    }

                    PdfPCell cell = new PdfPCell(
                        new Phrase(value, cellFont));

                    cell.Padding = 4;
                    cell.BorderWidth = 0.5f;
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;

                    table.AddCell(cell);
                }
            }

            document.Add(table);

            document.Close();

            // =====================================
            // DOWNLOAD PDF
            // =====================================

            response.Clear();
            response.Buffer = true;
            response.ContentType = "application/pdf";

            response.AddHeader(
                "Content-Disposition",
                "attachment;filename=" + fileName + ".pdf");

            response.BinaryWrite(ms.ToArray());
            response.Flush();

            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }

    // =========================================
    // PDF HEADER EVENT CLASS
    // =========================================

    public class PDFHeaderEvent : PdfPageEventHelper
    {
        private string logoPath;
        private string reportTitle;
        private string docNo;
        private string companyName;

        private PdfTemplate totalPages;

        // DOCUMENT DETAILS BOX WIDTH
        private float detailsWidth = 120f;

        public PDFHeaderEvent(
            string logoPath,
            string reportTitle,
            string docNo,
            string companyName)
        {
            this.logoPath = logoPath;
            this.reportTitle = reportTitle;
            this.docNo = docNo;
            this.companyName = companyName;
        }

        // =====================================
        // OPEN DOCUMENT
        // =====================================

        public override void OnOpenDocument(
            PdfWriter writer,
            Document document)
        {
            totalPages = writer.DirectContent.CreateTemplate(30, 12);
        }

        // =====================================
        // HEADER ON EVERY PAGE
        // =====================================

        public override void OnEndPage(
            PdfWriter writer,
            Document document)
        {
            // =====================================
            // FONT SETTINGS
            // =====================================

            iTextSharp.text.Font companyFont =
                FontFactory.GetFont("Arial", 18, Font.BOLD);

            iTextSharp.text.Font titleFont =
                FontFactory.GetFont("Arial", 14, Font.BOLD);

            iTextSharp.text.Font docFont =
                FontFactory.GetFont("Arial", 9, Font.NORMAL);

            float totalWidth =
                document.PageSize.Width -
                document.LeftMargin -
                document.RightMargin;

            float headerTop = document.PageSize.Height - 15;

            // =====================================
            // LEFT SIDE - LOGO AND COMPANY
            // KEEP ORIGINAL POSITION AND WIDTH
            // =====================================

            PdfPTable leftHeader = new PdfPTable(2);

            // Original logo + company area = 65% of total width
            leftHeader.TotalWidth = totalWidth * 0.65f;
            leftHeader.LockedWidth = true;

            // Same original proportions: 20% and 45%
            leftHeader.SetWidths(new float[] { 20f, 45f });

            // =====================================
            // LOGO CELL
            // =====================================

            PdfPCell logoCell = new PdfPCell();

            logoCell.Border = Rectangle.NO_BORDER;
            logoCell.VerticalAlignment = Element.ALIGN_MIDDLE;
            logoCell.HorizontalAlignment = Element.ALIGN_CENTER;

            if (File.Exists(logoPath))
            {
                iTextSharp.text.Image logo =
                    iTextSharp.text.Image.GetInstance(logoPath);

                logo.ScaleToFit(100f, 65f);
                logo.Alignment = Element.ALIGN_CENTER;

                logoCell.AddElement(logo);
            }

            leftHeader.AddCell(logoCell);

            // =====================================
            // COMPANY NAME AND REPORT TITLE
            // =====================================

            PdfPCell companyCell = new PdfPCell();

            companyCell.Border = Rectangle.NO_BORDER;
            companyCell.VerticalAlignment = Element.ALIGN_MIDDLE;

            Paragraph company = new Paragraph(
                companyName, companyFont);

            company.Alignment = Element.ALIGN_CENTER;
            company.SpacingAfter = 12;

            companyCell.AddElement(company);

            Paragraph title = new Paragraph(
                reportTitle, titleFont);

            title.Alignment = Element.ALIGN_CENTER;

            companyCell.AddElement(title);

            leftHeader.AddCell(companyCell);

            // DRAW LEFT SECTION
            // ITS POSITION DOES NOT CHANGE WHEN DETAILS WIDTH CHANGES

            leftHeader.WriteSelectedRows(
                0,
                -1,
                document.LeftMargin,
                headerTop,
                writer.DirectContent
            );

            // =====================================
            // RIGHT SIDE - DOCUMENT DETAILS
            // =====================================

            PdfPTable details = new PdfPTable(1);

            details.TotalWidth = detailsWidth;
            details.LockedWidth = true;

            string[] values = new string[]
            {
                "Doc No: " + docNo,
                "Date: 18-03-2018",
                "Rev No/Date: 01/1-02-2026",
                "Page No: Page " + writer.PageNumber + " of"
            };

            foreach (string value in values)
            {
                PdfPCell cell = new PdfPCell(
                    new Phrase(value, docFont));

                cell.Padding = 2;
                cell.FixedHeight = 22f;
                cell.BorderWidth = 0.5f;
                cell.VerticalAlignment = Element.ALIGN_MIDDLE;

                details.AddCell(cell);
            }

            // =====================================
            // POSITION DETAILS AT EXTREME RIGHT
            // =====================================

            float detailsX =
                document.PageSize.Width -
                document.RightMargin -
                detailsWidth;

            details.WriteSelectedRows(
                0,
                -1,
                detailsX,
                headerTop,
                writer.DirectContent
            );

            // =====================================
            // AUTOMATIC TOTAL PAGE NUMBER POSITION
            // =====================================

            string pageText =
                "Page No: Page " + writer.PageNumber + " of ";

            BaseFont bf = BaseFont.CreateFont(
                BaseFont.HELVETICA,
                BaseFont.WINANSI,
                BaseFont.NOT_EMBEDDED
            );

            float pageX =
                detailsX +
                5f +
                bf.GetWidthPoint(pageText, 9f);

            float pageY = headerTop - 80f;

            writer.DirectContent.AddTemplate(
                totalPages,
                pageX,
                pageY
            );
        }

        // =====================================
        // AUTOMATIC TOTAL PAGE COUNT
        // =====================================

        public override void OnCloseDocument(
            PdfWriter writer,
            Document document)
        {
            ColumnText.ShowTextAligned(
                totalPages,
                Element.ALIGN_LEFT,
                new Phrase(
                    (writer.PageNumber - 1).ToString()),
                0,
                2,
                0
            );
        }
    }
}
