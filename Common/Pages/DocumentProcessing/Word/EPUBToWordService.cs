#region Copyright Syncfusion Inc. 2001 - 2019
// Copyright Syncfusion Inc. 2001 - 2019. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion

using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System.Collections.Generic;
using System.IO;

namespace BlazorDemos.Data.DocumentProcessing.Word
{
    public class EPUBToWordService
    {
        private readonly Dictionary<string, MemoryStream> fileDataValue;
        public EPUBToWordService(Dictionary<string, MemoryStream> fileData)
        {
            fileDataValue = fileData;
        }
        /// <summary>
        /// Convert the EPUB document to Word
        /// </summary>
        /// <param name="fileName">Name of the input document stored in the dictionary</param>
        /// <returns>Return the converted Word document as stream</returns>
        public MemoryStream EPUBToWord(string fileName)
        {
            //Open the input document
            fileDataValue[fileName].Position = 0;
            WordDocument document = new WordDocument(fileDataValue[fileName], FormatType.EPub);
            MemoryStream stream = new MemoryStream();
            //Save the document as Word to MemoryStream
            document.Save(stream, FormatType.Docx);
            document.Close();
            stream.Position = 0;
            return stream;
        }
    }
}
