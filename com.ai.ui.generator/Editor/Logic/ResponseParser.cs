using System.Text.RegularExpressions;

namespace AIUIGenerator.Editor.Logic
{
    public class GeneratedAssets
    {
        public string UxmlContent;
        public string UssContent;
        public string CsharpContent;
    }

    public static class ResponseParser
    {
        public static GeneratedAssets Parse(string aiResponse)
        {
            var assets = new GeneratedAssets();

            // Regex to find code blocks.
            // We look for ```xml or ```uxml for UXML
            // ```css or ```uss for USS
            // ```csharp or ```cs for C#

            assets.UxmlContent = ExtractBlock(aiResponse, "xml") ?? ExtractBlock(aiResponse, "uxml");
            assets.UssContent = ExtractBlock(aiResponse, "css") ?? ExtractBlock(aiResponse, "uss");
            assets.CsharpContent = ExtractBlock(aiResponse, "csharp") ?? ExtractBlock(aiResponse, "cs");

            return assets;
        }

        private static string ExtractBlock(string text, string lang)
        {
            string pattern = $@"```{lang}\s*([\s\S]*?)\s*```";
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }
            return null;
        }
    }
}
