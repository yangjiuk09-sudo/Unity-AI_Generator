using UnityEditor;
using UnityEngine;

namespace AIUIGenerator.Editor.Settings
{
    // Keeping ScriptableSingleton for easy access structure, but backing with EditorPrefs for security.
    public class AISettings : ScriptableSingleton<AISettings>
    {
        private const string OPENAI_KEY_PREF = "AIUIGenerator_OpenAIKey";
        private const string GEMINI_KEY_PREF = "AIUIGenerator_GeminiKey";

        public string OpenAIKey
        {
            get => EditorPrefs.GetString(OPENAI_KEY_PREF, "");
            set => EditorPrefs.SetString(OPENAI_KEY_PREF, value);
        }

        public string GeminiKey
        {
            get => EditorPrefs.GetString(GEMINI_KEY_PREF, "");
            set => EditorPrefs.SetString(GEMINI_KEY_PREF, value);
        }
    }
}
