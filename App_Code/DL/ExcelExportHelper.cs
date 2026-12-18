
using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

public class ExcelExportHelper
{
    // =====================================
    // METHOD 1 - NORMAL EXCEL EXPORT
    // =====================================

    public static void ExportDataTableToExcel(
        Page page,
        DataTable dt,
        string reportName,
        string fileName)
    {
        if (dt == null || dt.Columns.Count == 0)
            return;

        XSSFWorkbook workbook = new XSSFWorkbook();
        ISheet sheet = workbook.CreateSheet(reportName);

        int lastCol = dt.Columns.Count - 1;

        // COMPANY STYLE
        ICellStyle companyStyle = workbook.CreateCellStyle();

        IFont companyFont = workbook.CreateFont();
        companyFont.Boldweight = (short)FontBoldWeight.Bold;
        companyFont.FontHeightInPoints = 16;

        companyStyle.SetFont(companyFont);
        companyStyle.Alignment = HorizontalAlignment.Center;
        companyStyle.VerticalAlignment = VerticalAlignment.Center;

        companyStyle.BorderTop = BorderStyle.Thin;
        companyStyle.BorderBottom = BorderStyle.Thin;
        companyStyle.BorderLeft = BorderStyle.Thin;
        companyStyle.BorderRight = BorderStyle.Thin;

        // COMPANY HEADER
        IRow companyRow = sheet.CreateRow(0);
        companyRow.HeightInPoints = 35;

        ICell logoCell = companyRow.CreateCell(0);
        logoCell.CellStyle = companyStyle;

        if (dt.Columns.Count > 1)
        {
            ICell companyCell = companyRow.CreateCell(1);

            companyCell.SetCellValue(
                "POOJAA PRECISION ENGG. LIMITED");

            companyCell.CellStyle = companyStyle;

            if (lastCol > 1)
            {
                sheet.AddMergedRegion(
                    new CellRangeAddress(0, 0, 1, lastCol));
            }
        }
        else
        {
            ICell companyCell = companyRow.CreateCell(0);
            companyCell.SetCellValue(
                "POOJAA PRECISION ENGG. LIMITED");
            companyCell.CellStyle = companyStyle;
        }

        // COMPANY LOGO
        string logoPath = page.Server.MapPath(
            "../../assets/img/logo.jpg");

        if (File.Exists(logoPath))
        {
            byte[] logoBytes = File.ReadAllBytes(logoPath);

            PictureType pictureType =
                logoPath.ToLower().EndsWith(".jpg") ||
                logoPath.ToLower().EndsWith(".jpeg")
                ? PictureType.JPEG
                : PictureType.PNG;

            int pictureIndex =
                workbook.AddPicture(logoBytes, pictureType);

            IDrawing drawing = sheet.CreateDrawingPatriarch();

            IClientAnchor anchor =
                workbook.GetCreationHelper().CreateClientAnchor();

            anchor.Col1 = 0;
            anchor.Row1 = 0;
            anchor.Col2 = 1;
            anchor.Row2 = 1;

            drawing.CreatePicture(anchor, pictureIndex);
        }

        sheet.SetColumnWidth(0, 18 * 256);

        // DATE
        IRow dateRow = sheet.CreateRow(2);
        dateRow.HeightInPoints = 20;

        ICell dateCell = dateRow.CreateCell(lastCol);

        dateCell.SetCellValue(
            "Date: " + DateTime.Now.ToString("dd-MM-yyyy"));

        ICellStyle dateStyle = workbook.CreateCellStyle();

        IFont dateFont = workbook.CreateFont();
        dateFont.FontHeightInPoints = 10;

        dateStyle.SetFont(dateFont);
        dateStyle.Alignment = HorizontalAlignment.Right;
        dateStyle.VerticalAlignment = VerticalAlignment.Center;

        dateStyle.BorderTop = BorderStyle.Thin;
        dateStyle.BorderBottom = BorderStyle.Thin;
        dateStyle.BorderLeft = BorderStyle.Thin;
        dateStyle.BorderRight = BorderStyle.Thin;

        dateCell.CellStyle = dateStyle;

        // REPORT TITLE
        IRow reportRow = sheet.CreateRow(3);
        reportRow.HeightInPoints = 25;

        ICell reportCell = reportRow.CreateCell(0);
        reportCell.SetCellValue(reportName);

        ICellStyle reportStyle = workbook.CreateCellStyle();

        IFont reportFont = workbook.CreateFont();
        reportFont.Boldweight = (short)FontBoldWeight.Bold;
        reportFont.FontHeightInPoints = 13;

        reportStyle.SetFont(reportFont);
        reportStyle.Alignment = HorizontalAlignment.Center;
        reportStyle.VerticalAlignment = VerticalAlignment.Center;

        reportStyle.BorderTop = BorderStyle.Thin;
        reportStyle.BorderBottom = BorderStyle.Thin;
        reportStyle.BorderLeft = BorderStyle.Thin;
        reportStyle.BorderRight = BorderStyle.Thin;

        reportCell.CellStyle = reportStyle;

        if (lastCol > 0)
        {
            sheet.AddMergedRegion(
                new CellRangeAddress(3, 3, 0, lastCol));
        }

        // TABLE HEADER
        ICellStyle headerStyle = workbook.CreateCellStyle();

        IFont headerFont = workbook.CreateFont();
        headerFont.Boldweight = (short)FontBoldWeight.Bold;

        headerStyle.SetFont(headerFont);
        headerStyle.Alignment = HorizontalAlignment.Center;
        headerStyle.VerticalAlignment = VerticalAlignment.Center;
        headerStyle.WrapText = true;

        headerStyle.BorderTop = BorderStyle.Thin;
        headerStyle.BorderBottom = BorderStyle.Thin;
        headerStyle.BorderLeft = BorderStyle.Thin;
        headerStyle.BorderRight = BorderStyle.Thin;

        IRow headerRow = sheet.CreateRow(5);
        headerRow.HeightInPoints = 25;

        for (int i = 0; i < dt.Columns.Count; i++)
        {
            ICell cell = headerRow.CreateCell(i);
            cell.SetCellValue(dt.Columns[i].ColumnName);
            cell.CellStyle = headerStyle;
        }

        // DATA ROWS
        ICellStyle dataStyle = workbook.CreateCellStyle();

        dataStyle.BorderTop = BorderStyle.Thin;
        dataStyle.BorderBottom = BorderStyle.Thin;
        dataStyle.BorderLeft = BorderStyle.Thin;
        dataStyle.BorderRight = BorderStyle.Thin;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            IRow row = sheet.CreateRow(i + 6);

            for (int j = 0; j < dt.Columns.Count; j++)
            {
                ICell cell = row.CreateCell(j);

                object value = dt.Rows[i][j];

                if (value == DBNull.Value)
                    cell.SetCellValue("");
                else
                    cell.SetCellValue(value.ToString());

                cell.CellStyle = dataStyle;
            }
        }

        // AUTO SIZE COLUMNS
        for (int i = 0; i < dt.Columns.Count; i++)
        {
            sheet.AutoSizeColumn(i);

            if (i == 0 &&
                sheet.GetColumnWidth(i) < 18 * 256)
            {
                sheet.SetColumnWidth(i, 18 * 256);
            }
        }

        // DOWNLOAD EXCEL
        using (MemoryStream ms = new MemoryStream())
        {
            workbook.Write(ms);

            HttpResponse response = page.Response;

            response.Clear();
            response.Buffer = true;

            response.ContentType =
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            response.AddHeader(
                "Content-Disposition",
                "attachment;filename=\"" + fileName + ".xlsx\"");

            response.BinaryWrite(ms.ToArray());
            response.Flush();
            response.End();
        }
    }


    // =====================================
    // METHOD 2 - EXCEL EXPORT WITH DOCUMENT DETAILS
    // =====================================

    public static void ExportDataTableToExcel(
        Page page,
        DataTable dt,
        string reportName,
        string fileName,
        string docNo,
        string CompanyName)
    {
        if (dt == null || dt.Columns.Count == 0)
            return;

        if (dt.Columns.Count < 3)
            throw new Exception(
                "Minimum 3 columns are required for this Excel layout.");

        XSSFWorkbook workbook = new XSSFWorkbook();
        ISheet sheet = workbook.CreateSheet(reportName);

        int lastCol = dt.Columns.Count - 1;

        // =====================================
        // HEADER COLUMN SETTINGS
        // LAST 2 COLUMNS RESERVED FOR DOCUMENT DETAILS
        // =====================================

        int rightStart = dt.Columns.Count - 2;

        // =====================================
        // 1. COMPANY HEADER STYLE
        // =====================================

        ICellStyle companyStyle = workbook.CreateCellStyle();

        IFont companyFont = workbook.CreateFont();
        companyFont.Boldweight = (short)FontBoldWeight.Bold;
        companyFont.FontHeightInPoints = 16;

        companyStyle.SetFont(companyFont);
        companyStyle.Alignment = HorizontalAlignment.Center;
        companyStyle.VerticalAlignment = VerticalAlignment.Center;

        companyStyle.BorderTop = BorderStyle.Thin;
        companyStyle.BorderBottom = BorderStyle.Thin;
        companyStyle.BorderLeft = BorderStyle.Thin;
        companyStyle.BorderRight = BorderStyle.Thin;

        // =====================================
        // 2. DOCUMENT DETAILS STYLE
        // =====================================

        ICellStyle docStyle = workbook.CreateCellStyle();

        IFont docFont = workbook.CreateFont();
        docFont.FontHeightInPoints = 10;

        docStyle.SetFont(docFont);
        docStyle.Alignment = HorizontalAlignment.Left;
        docStyle.VerticalAlignment = VerticalAlignment.Center;

        docStyle.BorderTop = BorderStyle.Thin;
        docStyle.BorderBottom = BorderStyle.Thin;
        docStyle.BorderLeft = BorderStyle.Thin;
        docStyle.BorderRight = BorderStyle.Thin;

        // =====================================
        // 3. COMPANY NAME + DOC NO
        // =====================================

        IRow row0 = sheet.CreateRow(0);
        row0.HeightInPoints = 35;

        // LOGO CELL
        ICell logoCell = row0.CreateCell(0);
        logoCell.CellStyle = companyStyle;

        // COMPANY NAME - LEFT SIDE
        ICell companyCell = row0.CreateCell(1);
        companyCell.SetCellValue(CompanyName);
        companyCell.CellStyle = companyStyle;

        if (rightStart > 2)
        {
            sheet.AddMergedRegion(
                new CellRangeAddress(0, 0, 1, rightStart - 1));
        }

        // DOC NO - LAST 2 COLUMNS
        ICell docNoCell = row0.CreateCell(rightStart);
        docNoCell.SetCellValue("Doc No: " + docNo);
        docNoCell.CellStyle = docStyle;

        sheet.AddMergedRegion(
            new CellRangeAddress(0, 0, rightStart, lastCol));

        // =====================================
        // 4. COMPANY LOGO
        // =====================================

        string logoPath = page.Server.MapPath(
            "../../assets/img/logo.jpg");

        if (File.Exists(logoPath))
        {
            byte[] logoBytes = File.ReadAllBytes(logoPath);

            PictureType pictureType =
                logoPath.ToLower().EndsWith(".jpg") ||
                logoPath.ToLower().EndsWith(".jpeg")
                ? PictureType.JPEG
                : PictureType.PNG;

            int pictureIndex = workbook.AddPicture(
                logoBytes, pictureType);

            IDrawing drawing = sheet.CreateDrawingPatriarch();

            IClientAnchor anchor =
                workbook.GetCreationHelper().CreateClientAnchor();

            anchor.Col1 = 0;
            anchor.Row1 = 0;
            anchor.Col2 = 1;
            anchor.Row2 = 1;

            drawing.CreatePicture(anchor, pictureIndex);
        }

        // =====================================
        // 5. REPORT NAME + DATE
        // =====================================

        IRow row1 = sheet.CreateRow(1);
        row1.HeightInPoints = 22;

        ICell reportCell = row1.CreateCell(0);
        reportCell.SetCellValue(reportName);
        reportCell.CellStyle = companyStyle;

        sheet.AddMergedRegion(
            new CellRangeAddress(1, 1, 0, rightStart - 1));

        ICell dateCell = row1.CreateCell(rightStart);
        dateCell.SetCellValue("Date: 18-03-2018");
        dateCell.CellStyle = docStyle;

        sheet.AddMergedRegion(
            new CellRangeAddress(1, 1, rightStart, lastCol));

        // =====================================
        // 6. REV NO / DATE
        // =====================================

        IRow row2 = sheet.CreateRow(2);
        row2.HeightInPoints = 22;

        ICell revCell = row2.CreateCell(rightStart);
        revCell.SetCellValue("Rev No/Date: 01/1-02-2026");
        revCell.CellStyle = docStyle;

        sheet.AddMergedRegion(
            new CellRangeAddress(2, 2, rightStart, lastCol));

        // =====================================
        // 7. PAGE NUMBER
        // =====================================

        IRow row3 = sheet.CreateRow(3);
        row3.HeightInPoints = 22;

        ICell pageCell = row3.CreateCell(rightStart);
        pageCell.SetCellValue("Page No.: Page 1 of 1");
        pageCell.CellStyle = docStyle;

        sheet.AddMergedRegion(
            new CellRangeAddress(3, 3, rightStart, lastCol));

        // =====================================
        // 8. TABLE HEADER
        // =====================================

        ICellStyle headerStyle = workbook.CreateCellStyle();

        IFont headerFont = workbook.CreateFont();
        headerFont.Boldweight = (short)FontBoldWeight.Bold;

        headerStyle.SetFont(headerFont);
        headerStyle.Alignment = HorizontalAlignment.Center;
        headerStyle.VerticalAlignment = VerticalAlignment.Center;
        headerStyle.WrapText = true;

        headerStyle.BorderTop = BorderStyle.Thin;
        headerStyle.BorderBottom = BorderStyle.Thin;
        headerStyle.BorderLeft = BorderStyle.Thin;
        headerStyle.BorderRight = BorderStyle.Thin;

        IRow headerRow = sheet.CreateRow(5);
        headerRow.HeightInPoints = 25;

        for (int i = 0; i < dt.Columns.Count; i++)
        {
            ICell cell = headerRow.CreateCell(i);
            cell.SetCellValue(dt.Columns[i].ColumnName);
            cell.CellStyle = headerStyle;
        }

        // =====================================
        // 9. DATA ROWS
        // =====================================

        ICellStyle dataStyle = workbook.CreateCellStyle();

        dataStyle.BorderTop = BorderStyle.Thin;
        dataStyle.BorderBottom = BorderStyle.Thin;
        dataStyle.BorderLeft = BorderStyle.Thin;
        dataStyle.BorderRight = BorderStyle.Thin;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            IRow row = sheet.CreateRow(i + 6);

            for (int j = 0; j < dt.Columns.Count; j++)
            {
                ICell cell = row.CreateCell(j);

                object value = dt.Rows[i][j];

                if (value == DBNull.Value)
                    cell.SetCellValue("");
                else
                    cell.SetCellValue(value.ToString());

                cell.CellStyle = dataStyle;
            }
        }

        // =====================================
        // 10. AUTO SIZE COLUMNS
        // =====================================

        for (int i = 0; i < dt.Columns.Count; i++)
        {
            sheet.AutoSizeColumn(i);

            if (i == 0 &&
                sheet.GetColumnWidth(i) < 18 * 256)
            {
                sheet.SetColumnWidth(i, 18 * 256);
            }
        }

        // =====================================
        // 11. DOWNLOAD EXCEL
        // =====================================

        using (MemoryStream ms = new MemoryStream())
        {
            workbook.Write(ms);

            HttpResponse response = page.Response;

            response.Clear();
            response.Buffer = true;

            response.ContentType =
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            response.AddHeader(
                "Content-Disposition",
                "attachment;filename=\"" + fileName + ".xlsx\"");

            response.BinaryWrite(ms.ToArray());
            response.Flush();
            response.End();
        }
    }
}
