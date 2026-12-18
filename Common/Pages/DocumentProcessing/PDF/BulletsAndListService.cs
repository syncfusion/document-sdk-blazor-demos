#region Copyright Syncfusion Inc. 2001 - 2019
// Copyright Syncfusion Inc. 2001 - 2019. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Drawing;
using Syncfusion.Pdf.Lists;
using System.IO;
using System.Collections.Generic;

namespace BlazorDemos.Data.FileFormats.PDF
{ 
    public class BulletsAndListService
    {
        private readonly Dictionary<string, MemoryStream> fileDataValue;
        public BulletsAndListService(Dictionary<string, MemoryStream> fileData)
        {
            fileDataValue = fileData;
        }

        /// <summary>
        /// Create a Smart Travel Planner PDF document that demonstrates ordered, unordered, nested and image-marker lists
        /// </summary>
        /// <returns>Return the created PDF document as stream</returns>
        public MemoryStream BulletsAndListPDF()
        {
            //Create a new Pdf document with 40pt margin on all sides
            PdfDocument document = new PdfDocument();
            document.PageSettings.Margins.All = 40;
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            float width = graphics.ClientSize.Width;
            float height = graphics.ClientSize.Height;

            //Fonts
            PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 20, PdfFontStyle.Bold);
            PdfFont subtitleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
            PdfFont sectionFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
            PdfFont listFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
            PdfFont nestedListFont = new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Italic);
            PdfFont badgeFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Bold);
            PdfFont footerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Italic);

            //Brushes and pens
            PdfBrush whiteBrush = new PdfSolidBrush(new PdfColor(255, 255, 255));
            PdfBrush blackBrush = new PdfSolidBrush(new PdfColor(0, 0, 0));
            PdfBrush darkBlueBrush = new PdfSolidBrush(new PdfColor(24, 74, 124));
            PdfBrush tealBrush = new PdfSolidBrush(new PdfColor(0, 121, 107));
            PdfBrush darkGrayBrush = new PdfSolidBrush(new PdfColor(55, 55, 55));
            PdfBrush pageBackgroundBrush = new PdfSolidBrush(new PdfColor(248, 251, 250));
            PdfBrush headerBackgroundBrush = new PdfSolidBrush(new PdfColor(19, 78, 94));
            PdfBrush lightTealBrush = new PdfSolidBrush(new PdfColor(223, 242, 239));
            PdfBrush paleBlueBrush = new PdfSolidBrush(new PdfColor(230, 240, 248));
            PdfBrush footerBackgroundBrush = new PdfSolidBrush(new PdfColor(231, 243, 241));
            PdfBrush decorativeTealBrush = new PdfSolidBrush(new PdfColor(26, 148, 132));
            PdfBrush decorativeBlueBrush = new PdfSolidBrush(new PdfColor(54, 116, 166));
            PdfPen borderPen = new PdfPen(new PdfColor(195, 219, 216), 0.75f);
            PdfPen badgePen = new PdfPen(new PdfColor(0, 121, 107), 0.5f);

            //All decoration is drawn inside the 40pt page margins
            float headerHeight = 106;
            graphics.DrawRectangle(pageBackgroundBrush, new RectangleF(0, 0, width, height));
            graphics.DrawRectangle(headerBackgroundBrush, new RectangleF(0, 0, width, headerHeight));
            graphics.DrawEllipse(decorativeTealBrush, new RectangleF(width - 95, -40, 120, 120));
            graphics.DrawEllipse(lightTealBrush, new RectangleF(width - 118, 66, 20, 20));
            graphics.DrawEllipse(decorativeBlueBrush, new RectangleF(width - 56, 52, 48, 48));
            graphics.DrawRectangle(decorativeTealBrush, new RectangleF(0, headerHeight, width, 4));
            graphics.DrawRectangle(decorativeTealBrush, new RectangleF(0, headerHeight, 8, height - headerHeight));

            //Header
            graphics.DrawString("SMART TRAVEL PLANNER", titleFont, whiteBrush, new RectangleF(24, 28, width - 150, 28));
            graphics.DrawString("Plan with confidence. Pack with purpose. Travel responsibly.", subtitleFont, whiteBrush, new RectangleF(24, 64, width - 150, 20));

            PdfStringFormat listFormat = new PdfStringFormat();
            listFormat.LineSpacing = 6;
            float sectionGap = 14;
            float sectionHeadingHeight = 28;
            float currentY = headerHeight + 24;
            float listX = 40;
            float listWidth = width - listX - 24;

            //Section 1: ordered list
            DrawSectionHeading(graphics, "01", "Before You Travel", currentY, width, sectionHeadingHeight, sectionFont, badgeFont, borderPen, badgePen, paleBlueBrush, tealBrush, whiteBrush, darkBlueBrush);
            currentY += sectionHeadingHeight + 8;
            PdfOrderedList preparationList = new PdfOrderedList();
            preparationList.Marker.Style = PdfNumberStyle.Numeric;
            preparationList.Font = listFont;
            preparationList.Brush = blackBrush;
            preparationList.StringFormat = listFormat;
            preparationList.Indent = 15;
            preparationList.TextIndent = 10;
            preparationList.Items.Add("Choose the destination and confirm the travel dates.");
            preparationList.Items.Add("Prepare a realistic budget for transport, accommodation, food, and activities.");
            preparationList.Items.Add("Book transportation and accommodation in advance.");
            preparationList.Items.Add("Verify identification documents, permits, and destination requirements.");
            preparationList.Items.Add("Create a flexible itinerary and share it with a trusted contact.");
            PdfLayoutResult result = preparationList.Draw(page, new RectangleF(listX, currentY, listWidth, height - currentY));
            currentY = result.Bounds.Bottom + sectionGap;

            //Section 2: nested unordered list
            DrawSectionHeading(graphics, "02", "Packing Essentials", currentY, width, sectionHeadingHeight, sectionFont, badgeFont, borderPen, badgePen, lightTealBrush, tealBrush, whiteBrush, darkBlueBrush);
            currentY += sectionHeadingHeight + 8;
            PdfUnorderedList packingList = new PdfUnorderedList();
            packingList.Marker.Style = PdfUnorderedMarkerStyle.Disk;
            packingList.Font = listFont;
            packingList.Brush = blackBrush;
            packingList.StringFormat = listFormat;
            packingList.Indent = 15;
            packingList.TextIndent = 10;
            packingList.Items.Add("Travel documents");
            packingList.Items.Add("Clothing and personal items");
            packingList.Items.Add("Technology and accessories");
            string[][] packingItems =
            {
                new[] { "Passport, identification card, and required permits", "Transportation and accommodation confirmations", "Emergency contacts and travel insurance details" },
                new[] { "Weather-appropriate and comfortable clothing", "Reusable water bottle and personal care essentials", "Compact first-aid supplies and required medication" },
                new[] { "Mobile phone, charger, and portable power bank", "Universal travel adapter and charging cables", "Offline maps, digital tickets, and document backups" }
            };
            for (int i = 0; i < packingItems.Length; i++)
            {
                PdfUnorderedList subList = new PdfUnorderedList();
                subList.Marker.Style = PdfUnorderedMarkerStyle.Circle;
                subList.Font = nestedListFont;
                subList.Brush = darkGrayBrush;
                subList.StringFormat = listFormat;
                subList.Indent = 22;
                subList.TextIndent = 10;
                foreach (string item in packingItems[i])
                {
                    subList.Items.Add(item);
                }
                packingList.Items[i].SubList = subList;
            }
            result = packingList.Draw(page, new RectangleF(listX, currentY, listWidth, height - currentY));
            currentY = result.Bounds.Bottom + sectionGap;

            //Section 3: list with image markers
            DrawSectionHeading(graphics, "03", "Travel Responsibly", currentY, width, sectionHeadingHeight, sectionFont, badgeFont, borderPen, badgePen, paleBlueBrush, tealBrush, whiteBrush, darkBlueBrush);
            currentY += sectionHeadingHeight + 8;
            PdfImage markerImage = PdfImage.FromStream(fileDataValue["travel-marker.png"]);
            string[] responsibleItems =
            {
                "Support local businesses, guides, markets, and community-based experiences.",
                "Carry reusable essentials and avoid unnecessary single-use items.",
                "Respect local customs, public spaces, wildlife, and natural environments.",
                "Use public transportation, shared mobility, or walking whenever practical."
            };
            foreach (string item in responsibleItems)
            {
                graphics.DrawImage(markerImage, new RectangleF(48, currentY, 16, 16));
                graphics.DrawString(item, listFont, blackBrush, new RectangleF(74, currentY + 2, width - 74 - 24, 25));
                currentY += 27;
            }

            //Footer
            float footerTop = height - 42;
            graphics.DrawRectangle(footerBackgroundBrush, new RectangleF(8, footerTop, width - 8, 42));
            graphics.DrawRectangle(decorativeTealBrush, new RectangleF(8, footerTop, width - 8, 1));
            graphics.DrawString("Good planning creates more time for meaningful experiences.", footerFont, darkBlueBrush, new RectangleF(24, footerTop + 16, width - 48, 15));

            //Save the PDF to the MemoryStream
            MemoryStream ms = new MemoryStream();
            document.Save(ms);

            //If the position is not set to '0' then the PDF will be empty.
            ms.Position = 0;
            //Close the PDF document.
            document.Close(true);
            return ms;
        }

        private static void DrawSectionHeading(PdfGraphics graphics, string number, string title, float y, float width, float height,
            PdfFont sectionFont, PdfFont badgeFont, PdfPen borderPen, PdfPen badgePen, PdfBrush background, PdfBrush badgeBrush, PdfBrush whiteBrush, PdfBrush titleBrush)
        {
            float x = 24;
            DrawRoundedRectangle(graphics, new RectangleF(x, y, width - x - 22, height), 7, borderPen, background);
            DrawRoundedRectangle(graphics, new RectangleF(x + 6, y + 5, 32, 18), 9, badgePen, badgeBrush);
            graphics.DrawString(number, badgeFont, whiteBrush, new RectangleF(x + 16, y + 10, 20, 10));
            graphics.DrawString(title, sectionFont, titleBrush, new RectangleF(x + 48, y + 7, width - x - 80, 16));
        }

        private static void DrawRoundedRectangle(PdfGraphics graphics, RectangleF bounds, float radius, PdfPen pen, PdfBrush brush)
        {
            float d = radius * 2;
            PdfPath path = new PdfPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            graphics.DrawPath(pen, brush, path);
        }

        #region HelperMethod
        public void Close()
        {
            foreach (KeyValuePair<string, MemoryStream> item in fileDataValue)
            {
                item.Value.Dispose();
            }
            fileDataValue.Clear();
        }
        #endregion
    }
}
