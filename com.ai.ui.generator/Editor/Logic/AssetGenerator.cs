using System.IO;
using UnityEditor;
using UnityEngine;

namespace AIUIGenerator.Editor.Logic
{
    public static class AssetGenerator
    {
        public static void GenerateFiles(GeneratedAssets assets, string folderPath, string baseName)
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (!string.IsNullOrEmpty(assets.UxmlContent))
            {
                File.WriteAllText(Path.Combine(folderPath, $"{baseName}.uxml"), assets.UxmlContent);
            }

            if (!string.IsNullOrEmpty(assets.UssContent))
            {
                File.WriteAllText(Path.Combine(folderPath, $"{baseName}.uss"), assets.UssContent);
            }

            if (!string.IsNullOrEmpty(assets.CsharpContent))
            {
                // Try to extract class name if baseName is generic?
                // For now, use baseName.cs.
                // Note: If the C# class name inside doesn't match the file name, Unity might complain for MonoBehaviours.
                // ideally we parse the class name, but for this scope, we trust the user/AI or just write it.
                File.WriteAllText(Path.Combine(folderPath, $"{baseName}.cs"), assets.CsharpContent);
            }

            AssetDatabase.Refresh();
        }
    }
}
