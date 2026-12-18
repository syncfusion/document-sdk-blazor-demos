#region Copyright Syncfusion Inc. 2001-2026.
// Copyright Syncfusion Inc. 2001-2026. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion

using System;
using System.IO;
using Syncfusion.Office;
using Syncfusion.XlsIO;
using InvoiceColor = Syncfusion.Drawing.Color;

namespace BlazorDemos.Data.FileFormats.XlsIO
{
    public class DigitalSignatureService
    {
        /// <summary>
        /// Creates a new Excel workbook and digitally signs it with the sample certificate.
        /// </summary>
        /// <param name="signatureStandard">The signature standard, either "XML-DSig" or "XAdES".</param>
        /// <param name="certificateBytes">The PFX certificate content.</param>
        /// <param name="certificatePassword">The password of the PFX certificate.</param>
        /// <returns>The signed workbook as a stream.</returns>
        public MemoryStream CreateAndSign(string signatureStandard, byte[] certificateBytes, string certificatePassword)
        {
            using ExcelEngine excelEngine = new ExcelEngine();
            IApplication application = excelEngine.Excel;
            application.DefaultVersion = ExcelVersion.Xlsx;
            IWorkbook workbook = application.Workbooks.Create(1);
            IWorksheet worksheet = workbook.Worksheets[0];
            CreateInvoice(worksheet);
            return SignWorkbook(workbook, certificateBytes, certificatePassword, null, signatureStandard);
        }

        private static void CreateInvoice(IWorksheet sheet)
        {
            sheet.Name = "Invoice";
            sheet.IsGridLinesVisible = false;
            InvoiceColor accent = InvoiceColor.FromArgb(31, 78, 121);
            InvoiceColor light = InvoiceColor.FromArgb(221, 235, 247);
            InvoiceColor text = InvoiceColor.FromArgb(64, 64, 64);

            sheet.Range["A:A"].ColumnWidth = 6;
            sheet.Range["B:B"].ColumnWidth = 34;
            sheet.Range["C:C"].ColumnWidth = 10;
            sheet.Range["D:D"].ColumnWidth = 14;
            sheet.Range["E:E"].ColumnWidth = 16;
            sheet.Range["A1:E40"].CellStyle.Font.FontName = "Calibri";
            sheet.Range["A1:E40"].CellStyle.Font.RGBColor = text;

            // Banner
            sheet.Range["A1:E1"].Merge();
            sheet.Range["A1"].Text = "INVOICE";
            sheet.Range["A1:E1"].CellStyle.Color = accent;
            sheet.Range["A1"].CellStyle.Font.Bold = true;
            sheet.Range["A1"].CellStyle.Font.Size = 26;
            sheet.Range["A1"].CellStyle.Font.RGBColor = InvoiceColor.White;
            sheet.Range["A1"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["A1"].CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.SetRowHeight(1, 42);

            // Company and invoice details
            sheet.Range["A3"].Text = "Adventure Works Cycles";
            sheet.Range["A3"].CellStyle.Font.Bold = true;
            sheet.Range["A3"].CellStyle.Font.Size = 14;
            sheet.Range["A4"].Text = "123 Market Street, Seattle, WA 98101";
            sheet.Range["A5"].Text = "billing@adventure-works.com";
            sheet.Range["D3"].Text = "Invoice No:";
            sheet.Range["E3"].Text = "INV-2025-0042";
            sheet.Range["D4"].Text = "Date:";
            sheet.Range["E4"].DateTime = new DateTime(2025, 6, 15);
            sheet.Range["E4"].NumberFormat = "mmm dd, yyyy";
            sheet.Range["D5"].Text = "Due Date:";
            sheet.Range["E5"].DateTime = new DateTime(2025, 7, 15);
            sheet.Range["E5"].NumberFormat = "mmm dd, yyyy";
            sheet.Range["D3:D5"].CellStyle.Font.Bold = true;
            sheet.Range["E3:E5"].HorizontalAlignment = ExcelHAlign.HAlignRight;

            // Bill to
            sheet.Range["A7:E7"].Merge();
            sheet.Range["A7"].Text = "BILL TO";
            sheet.Range["A7:E7"].CellStyle.Color = light;
            sheet.Range["A7"].CellStyle.Font.Bold = true;
            sheet.Range["A7"].CellStyle.Font.RGBColor = accent;
            sheet.Range["A8"].Text = "Contoso Ltd.";
            sheet.Range["A8"].CellStyle.Font.Bold = true;
            sheet.Range["A9"].Text = "45 Park Avenue, New York, NY 10016";
            sheet.Range["A10"].Text = "accounts@contoso.com";

            // Items table
            string[] headers = { "#", "Description", "Qty", "Unit Price", "Amount" };
            for (int i = 0; i < headers.Length; i++)
                sheet.Range[12, i + 1].Text = headers[i];
            IRange header = sheet.Range["A12:E12"];
            header.CellStyle.Color = accent;
            header.CellStyle.Font.Bold = true;
            header.CellStyle.Font.RGBColor = InvoiceColor.White;
            header.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.SetRowHeight(12, 24);

            object[,] items =
            {
                { "Mountain Bike MB-200", 2, 850.00 },
                { "Road Helmet (Large)", 4, 59.99 },
                { "Cycling Gloves", 4, 24.50 },
                { "Water Bottle Set", 6, 12.75 },
                { "Annual Maintenance Service", 1, 180.00 }
            };
            int row = 13;
            for (int i = 0; i < items.GetLength(0); i++, row++)
            {
                sheet.Range[row, 1].Number = i + 1;
                sheet.Range[row, 2].Text = (string)items[i, 0];
                sheet.Range[row, 3].Number = (int)items[i, 1];
                sheet.Range[row, 4].Number = (double)items[i, 2];
                sheet.Range[row, 5].Formula = $"C{row}*D{row}";
                IRange itemRow = sheet.Range[$"A{row}:E{row}"];
                if (i % 2 == 1)
                    itemRow.CellStyle.Color = InvoiceColor.FromArgb(245, 248, 252);
                itemRow.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Hair;
                itemRow.Borders[ExcelBordersIndex.EdgeBottom].Color = ExcelKnownColors.Grey_25_percent;
            }
            int last = row - 1;
            sheet.Range[$"A13:A{last}"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[$"C13:C{last}"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[$"D13:E{last + 4}"].NumberFormat = "$#,##0.00";
            IBorder bottom = sheet.Range[$"A{last}:E{last}"].Borders[ExcelBordersIndex.EdgeBottom];
            bottom.LineStyle = ExcelLineStyle.Thin;
            bottom.Color = ExcelKnownColors.Grey_25_percent;

            // Totals
            int t = last + 2;
            sheet.Range[$"D{t}"].Text = "Subtotal";
            sheet.Range[$"E{t}"].Formula = $"SUM(E13:E{last})";
            sheet.Range[$"D{t + 1}"].Text = "Tax (8%)";
            sheet.Range[$"E{t + 1}"].Formula = $"E{t}*0.08";
            sheet.Range[$"D{t + 2}"].Text = "Total Due";
            sheet.Range[$"E{t + 2}"].Formula = $"E{t}+E{t + 1}";
            IRange total = sheet.Range[$"A{t + 2}:E{t + 2}"];
            total.CellStyle.Color = light;
            total.CellStyle.Font.Bold = true;
            total.CellStyle.Font.Size = 13;
            total.CellStyle.Font.RGBColor = accent;
            sheet.Range[$"D{t}:D{t + 2}"].HorizontalAlignment = ExcelHAlign.HAlignRight;

            // Notes
            int n = t + 4;
            sheet.Range[$"A{n}"].Text = "Payment Terms";
            sheet.Range[$"A{n}"].CellStyle.Font.Bold = true;
            sheet.Range[$"A{n}"].CellStyle.Font.RGBColor = accent;
            sheet.Range[$"A{n + 1}"].Text = "Payment is due within 30 days. Please include the invoice number with your payment.";
            sheet.Range[$"A{n + 3}"].Text = "Thank you for your business!";
            sheet.Range[$"A{n + 3}"].CellStyle.Font.Bold = true;
            sheet.Range[$"A{n + 3}"].CellStyle.Font.Italic = true;

            sheet.UsedRange.AutofitRows();
            sheet.SetRowHeight(1, 42);
            sheet.PageSetup.FitToPagesWide = 1;
            sheet.PageSetup.FitToPagesTall = 1;

            sheet.EnableSheetCalculations();
            sheet.Calculate();
        }

        /// <summary>
        /// Digitally signs an existing Excel workbook with the given certificate.
        /// </summary>
        /// <param name="workbookStream">The workbook to sign.</param>
        /// <param name="certificateBytes">The PFX certificate content.</param>
        /// <param name="certificatePassword">The password of the PFX certificate.</param>
        /// <param name="comment">Optional comment stored with the signature.</param>
        /// <param name="signatureStandard">The signature standard, either "XML-DSig" or "XAdES".</param>
        /// <returns>The signed workbook as a stream.</returns>
        public MemoryStream SignExisting(Stream workbookStream, byte[] certificateBytes, string certificatePassword, string comment, string signatureStandard)
        {
            using ExcelEngine excelEngine = new ExcelEngine();
            IApplication application = excelEngine.Excel;
            IWorkbook workbook = application.Workbooks.Open(workbookStream);
            return SignWorkbook(workbook, certificateBytes, certificatePassword, comment, signatureStandard);
        }

        private static MemoryStream SignWorkbook(IWorkbook workbook, byte[] certificateBytes, string certificatePassword, string comment, string signatureStandard)
        {
            // OfficeDigitalSignatureCertificate accepts only a file path, so the certificate is written to a temporary file.
            string certificatePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".pfx");
            try
            {
                File.WriteAllBytes(certificatePath, certificateBytes);
                OfficeDigitalSignatureCertificate certificate = new OfficeDigitalSignatureCertificate(certificatePath, certificatePassword);
                SignatureSettings settings = new SignatureSettings
                {
                    XmlDsigLevel = signatureStandard == "XAdES" ? XmlDsigLevel.XAdEsEpes : XmlDsigLevel.XmlDSig
                };
                if (!string.IsNullOrEmpty(comment))
                    settings.Comments = comment;
                workbook.AddDigitalSignature(certificate, settings);
                MemoryStream stream = new MemoryStream();
                workbook.SaveAs(stream);
                workbook.Close();
                stream.Position = 0;
                return stream;
            }
            finally
            {
                File.Delete(certificatePath);
            }
        }
    }
}
