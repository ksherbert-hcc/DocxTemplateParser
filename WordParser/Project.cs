// Import required packages.
using DocumentFormat.OpenXml.Packaging;         // Needed for WordProcessingDocument.
using DocumentFormat.OpenXml.Wordprocessing;    // Needed for all Word schema objects (Body, Paragraph, etc.)

// Objective: Create a ReadAllParagraphs() method
// Objective: Enumerate all paragraph styles and text
/* Steps:
    1. Open the word document in read mode.
    2. Parse the document.xml into XML object using the DocumentFormat.OpenXml library.

    3. Loop through every paragraph.
    4. Extract and display the paragraph style.
    5. Extract and display the actual text.
*/

static void ReadAllParagraphs(string filepath)
{
    // 1. Open the word document in read mode.
    // 2. Parse the document.xml into XML object using the DocumentFormat.OpenXml library.
    using (WordprocessingDocument wordProcessingDocument = WordprocessingDocument.Open(filepath, false))
    {
        // The original line we wrote in class:
        // Body body = wordProcessingDocument.MainDocumentPart.Document.Body;
        
        // A more robust version that fails gracefully if the document is not structured properly:
        Body? body = wordProcessingDocument?.MainDocumentPart?.Document?.Body;
        ArgumentNullException.ThrowIfNull(body, "Document is empty.");
        
        // 3. Loop through every paragraph.
        foreach (Paragraph p in body.Descendants<Paragraph>())
        {
            // 4. Extract and display the paragraph style.
            // The original line we wrote in class:
            // string style = p?.ParagraphProperties?.ParagraphStyleId?.Val;
            // A more robust version:
            string? style = p?.ParagraphProperties?.ParagraphStyleId?.Val ?? "No Style";
            Console.WriteLine(style);

            // 5. Extract and display the actual text.
            string? text = p?.InnerText;
            Console.WriteLine(text);

            // I added the following line to space the output out a little better:
            Console.WriteLine("--------------------------------");
        }
    }
}

// Our script needs to actually call the function:
string path = "../../../../Sample Document.docx";
    /* Using the "play" button in VS Code, the working directory seems to be bin/Debug/net10.0, where the binary executable is generated.
       The prefix of ../s is meant to back up out of that directory and into the root project directory.
       I'm not sure this should be necessary in a properly set-up C# project.
       We'll see if our collaborators at Reportly have feedback. */ 
ReadAllParagraphs(path);