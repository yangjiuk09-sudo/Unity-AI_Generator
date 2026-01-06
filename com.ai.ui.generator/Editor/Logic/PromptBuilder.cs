using System.Text;

namespace AIUIGenerator.Editor.Logic
{
    public enum ArchitectureMode
    {
        Auto,
        MVP,
        MVVM,
        Custom
    }

    public static class PromptBuilder
    {
        public static string BuildPrompt(string userDescription, string moduleName, ArchitectureMode mode, string customContext = "")
        {
            var sb = new StringBuilder();
            sb.AppendLine($"You are an expert Unity UI Toolkit developer. Generate a complete UI module named '{moduleName}'.");
            sb.AppendLine($"IMPORTANT: The C# class name MUST be exactly `{moduleName}`.");
            sb.AppendLine("The output must include 3 distinct parts: UXML, USS, and C# Logic.");
            sb.AppendLine("Please wrap each part in a code block with a specific tag for parsing.");
            sb.AppendLine("Use the format:");
            sb.AppendLine("```xml");
            sb.AppendLine("<!-- UXML CONTENT -->");
            sb.AppendLine("```");
            sb.AppendLine("```css");
            sb.AppendLine("/* USS CONTENT */");
            sb.AppendLine("```");
            sb.AppendLine("```csharp");
            sb.AppendLine("// C# CONTENT");
            sb.AppendLine("```");
            sb.AppendLine();
            sb.AppendLine("Requirement:");
            sb.AppendLine(userDescription);
            sb.AppendLine();

            switch (mode)
            {
                case ArchitectureMode.MVP:
                    sb.AppendLine("Use the Model-View-Presenter (MVP) pattern. Separate the view logic (UI Toolkit queries) from the business logic.");
                    break;
                case ArchitectureMode.MVVM:
                    sb.AppendLine("Use the Model-View-ViewModel (MVVM) pattern. Ensure the view binds to the ViewModel properties.");
                    break;
                case ArchitectureMode.Custom:
                    sb.AppendLine("Follow the architectural style and coding conventions shown in this example:");
                    sb.AppendLine("```csharp");
                    sb.AppendLine(customContext);
                    sb.AppendLine("```");
                    break;
                case ArchitectureMode.Auto:
                default:
                    sb.AppendLine("Choose the best architectural pattern for this specific requirement.");
                    break;
            }

            return sb.ToString();
        }
    }
}
