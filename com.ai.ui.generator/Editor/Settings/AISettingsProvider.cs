using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AIUIGenerator.Editor.Settings
{
    class AISettingsProvider : SettingsProvider
    {
        public AISettingsProvider(string path, SettingsScope scope = SettingsScope.Project)
            : base(path, scope) {}

        public override void OnActivate(string searchContext, VisualElement rootElement)
        {
            // Simple IMGUI implementation for settings
        }

        public override void OnGUI(string searchContext)
        {
            var settings = AISettings.instance;

            EditorGUILayout.LabelField("AI UI Generator Settings", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUI.BeginChangeCheck();

            string newOpenAIKey = EditorGUILayout.PasswordField("OpenAI API Key", settings.OpenAIKey);
            string newGeminiKey = EditorGUILayout.PasswordField("Gemini API Key", settings.GeminiKey);

            if (EditorGUI.EndChangeCheck())
            {
                settings.OpenAIKey = newOpenAIKey;
                settings.GeminiKey = newGeminiKey;
            }
        }

        [SettingsProvider]
        public static SettingsProvider CreateAISettingsProvider()
        {
            var provider = new AISettingsProvider("Project/AI UI Generator", SettingsScope.Project);
            provider.keywords = new HashSet<string>(new[] { "AI", "OpenAI", "Gemini", "UI" });
            return provider;
        }
    }
}
