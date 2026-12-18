#region Copyright Syncfusion Inc. 2001 - 2019
// Copyright Syncfusion Inc. 2001 - 2019. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion

using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System.IO;
using System.Collections.Generic;

namespace BlazorDemos.Data.DocumentProcessing.Word
{
    public class HTMLToWordService
    {
        private readonly Dictionary<string, MemoryStream> fileDataValue;
        public HTMLToWordService(Dictionary<string, MemoryStream> fileData)
        {
            fileDataValue = fileData;
        }
        public MemoryStream HTMLToWord(string Button, string fileName)
        {
            if (Button == "View Template")
            {
                return fileDataValue[fileName];
            }
            fileDataValue[fileName].Position = 0;
            //Open MHTML files with the MHTML format type and other files with the HTML format type
            string extension = Path.GetExtension(fileName).ToLowerInvariant();
            FormatType inputType = extension == ".mhtml" || extension == ".mht" ? FormatType.Mhtml : FormatType.Html;
            WordDocument document = new WordDocument(fileDataValue[fileName], inputType);
            FormatType type = FormatType.Docx;
            using (MemoryStream stream = new MemoryStream())
            {
                //Save the converted Word document to MemoryStream
                document.Save(stream, type);
                document.Close();
                stream.Position = 0;
                return stream;
            }
        }
    }
}