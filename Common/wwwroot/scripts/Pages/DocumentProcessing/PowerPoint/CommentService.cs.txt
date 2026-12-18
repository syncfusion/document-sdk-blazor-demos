#region Copyright Syncfusion Inc. 2001 - 2019
// Copyright Syncfusion Inc. 2001 - 2019. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion

using System.IO;
using Syncfusion.Presentation;
using Syncfusion.OfficeChart;
using System;
using System.Collections.Generic;


namespace BlazorDemos.Data.DocumentProcessing.PowerPoint
{
    public class CommentService
    {
        private readonly Dictionary<string, MemoryStream> fileDataValue;
        public CommentService(Dictionary<string, MemoryStream> fileData)
        {
            fileDataValue = fileData;
        }

        /// <summary>
        /// Create a simple Presentation document
        /// </summary>
        /// <returns>Return the created Presentation document as stream</returns>
        public MemoryStream CreateCommentSlide()
        {
            //Open the existing presentation            
            IPresentation presentation = Syncfusion.Presentation.Presentation.Open(fileDataValue["images.pptx"]);

            AddModernComments(presentation);

            //Save the document as a stream and return the stream
            using (MemoryStream stream = new MemoryStream())
            {
                //Save the created PowerPoint document to MemoryStream
                presentation.Save(stream);
                return stream;
            }
        }
        /// <summary>
        /// Dispose the Dictionary
        /// </summary>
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

		
        private void AddModernComments(IPresentation presentation)
        {
            #region Slide 1
            ISlide slide1 = presentation.Slides[0];
            IShape shape1 = (IShape)slide1.Shapes[0];
            shape1.Left = 1.27 * 72;
            shape1.Top = 0.85 * 72;
            shape1.Width = 10.86 * 72;
            shape1.Height = 3.74 * 72;

            //Adds modern comment to particular slide item.
            IComment shapeComment = slide1.Comments.Add(0.5, 0.04, "Author1", "A1", "Fill the background of the shape with Blue color.", DateTime.Now, shape1);

            string shapeText = "Essential Presentation Library";
            string selectedText = "Essential Presentation";
            int expectedSelectionStart = shapeText.IndexOf(selectedText, StringComparison.Ordinal);

            ITextBody textFrame = shape1.TextBody;
            IParagraph paragraph = textFrame.Paragraphs[0];
            paragraph.HorizontalAlignment = HorizontalAlignmentType.Left;
            paragraph.Text = shapeText;
            paragraph.Font.CapsType = TextCapsType.All;
            paragraph.Font.FontName = "Calibri Light (Headings)";
            paragraph.Font.FontSize = 54;
            paragraph.Font.Color = ColorObject.Black;

            //Adds modern comment to particular text.
            IComment textComment = slide1.Comments.Add(0.5, 0.04, "Author1", "A1", "Essential Presentation is available from 13.1 versions of Essential Studio.", DateTime.Now, shape1);
            textComment.TextSelectionStart = expectedSelectionStart;
            textComment.TextSelectionLength = selectedText.Length;

            //Author2 add reply to a parent comment.
            slide1.Comments.Add("Author2", "A2", "Does it support rendering of slides as images or PDF?", DateTime.Now, textComment);
            //Author1 add reply to a parent comment.
            slide1.Comments.Add("Author1", "A1", "Yes, you may render slides as images and PDF.", DateTime.Now, textComment);

            //Marks the comment status as Resolved.
            textComment.ModernCommentStatus = ModernCommentStatus.Resolved;

            //Add a picture to the shape collection.
            IPicture picture = slide1.Shapes.AddPicture(fileDataValue["cycle-logo.png"], 608, 355, 328, 123);

            //Add comment to the slide item - Image.
            slide1.Comments.Add(0.5, 0.04, "Author1", "A1", "Replace the current image with 'Person with Tab' image", DateTime.Now, picture);
            #endregion 

            #region Slide2

            ISlide slide2 = presentation.Slides.Add(SlideLayoutType.Blank);

            IPresentationChart chart = slide2.Shapes.AddChart(230, 80, 500, 400);

            //Specifies the chart title

            chart.ChartTitle = "Sales Analysis";

            //Sets chart data - Row1

            chart.ChartData.SetValue(1, 2, "Jan");

            chart.ChartData.SetValue(1, 3, "Feb");

            chart.ChartData.SetValue(1, 4, "March");

            //Sets chart data - Row2

            chart.ChartData.SetValue(2, 1, 2010);

            chart.ChartData.SetValue(2, 2, 60);

            chart.ChartData.SetValue(2, 3, 70);

            chart.ChartData.SetValue(2, 4, 80);

            //Sets chart data - Row3

            chart.ChartData.SetValue(3, 1, 2011);

            chart.ChartData.SetValue(3, 2, 80);

            chart.ChartData.SetValue(3, 3, 70);

            chart.ChartData.SetValue(3, 4, 60);

            //Sets chart data - Row4

            chart.ChartData.SetValue(4, 1, 2012);

            chart.ChartData.SetValue(4, 2, 60);

            chart.ChartData.SetValue(4, 3, 70);

            chart.ChartData.SetValue(4, 4, 80);

            //Creates a new chart series with the name

            IOfficeChartSerie serieJan = chart.Series.Add("Jan");

            //Sets the data range of chart serie – start row, start column, end row, end column

            serieJan.Values = chart.ChartData[2, 2, 4, 2];

            //Creates a new chart series with the name

            IOfficeChartSerie serieFeb = chart.Series.Add("Feb");

            //Sets the data range of chart serie – start row, start column, end row, end column

            serieFeb.Values = chart.ChartData[2, 3, 4, 3];

            //Creates a new chart series with the name

            IOfficeChartSerie serieMarch = chart.Series.Add("March");

            //Sets the data range of chart series – start row, start column, end row, end column

            serieMarch.Values = chart.ChartData[2, 4, 4, 4];

            //Sets the data range of the category axis

            chart.PrimaryCategoryAxis.CategoryLabels = chart.ChartData[2, 1, 4, 1];

            //Specifies the chart type

            chart.ChartType = OfficeChartType.Column_Clustered_3D;


            //Add comment to the slide item - Chart.
            slide2.Comments.Add(0.35, 0.04, "Author2", "A2", "Do all 3D-chart types support in Presentation library?", DateTime.Now, slide2.Shapes[0]);

            #endregion
        }
        
    }
}