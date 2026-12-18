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
    public class WordToEPUBService
    {
        private readonly Dictionary<string, MemoryStream> fileDataValue;
        public WordToEPUBService(Dictionary<string, MemoryStream> fileData)
        {
            fileDataValue = fileData;
        }
        /// <summary>
        /// Convert the Word document to EPUB
        /// </summary>
        /// <param name="fileName">Name of the input document stored in the dictionary</param>
        /// <returns>Return the converted EPUB document as stream</returns>
        public MemoryStream WordToEPUB(string fileName)
        {
            //Open the input document
            fileDataValue[fileName].Position = 0;
            WordDocument document = new WordDocument(fileDataValue[fileName], FormatType.Automatic);
            MemoryStream stream = new MemoryStream();
            //Save the document as EPUB to MemoryStream
            document.Save(stream, FormatType.EPub);
            document.Close();
            stream.Position = 0;
            return stream;
        }
    }
}
