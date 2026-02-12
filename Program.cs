using System.Xml.Linq;

const string inputFilePath = "gentext.xml";
const string outputFilePath = "result.txt";
const string targetTransUnitId = "42014";

//Ladda XML-dokumentet från fil
XDocument xmlDocument = XDocument.Load(inputFilePath);

//Försök hitta rätt tran-unit och dess target-värde
string? translatedText =
xmlDocument
.Descendants("trans-unit")
.FirstOrDefault(transUnit => (string?)transUnit.Attribute("id") == targetTransUnitId)
?.Element("target")
?.Value;

//Säkerställa att värdet faktiskt hittades
if (string.IsNullOrWhiteSpace(translatedText))
{
  throw new InvalidOperationException($"Ingen <target>-text hittades för trans-unit med id={targetTransUnitId}.");
}

//Skriv resultatet till fil
File.WriteAllText(outputFilePath, translatedText);