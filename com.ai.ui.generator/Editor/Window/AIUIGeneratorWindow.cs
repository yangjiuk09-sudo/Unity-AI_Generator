using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using AIUIGenerator.Editor.Services;
using AIUIGenerator.Editor.Logic;
using AIUIGenerator.Editor.Settings;
using System.Threading.Tasks;

namespace AIUIGenerator.Editor.Window
{
    public class AIUIGeneratorWindow : EditorWindow
    {
        [MenuItem("Tools/AI UI Generator")]
        public static void ShowWindow()
        {
            AIUIGeneratorWindow wnd = GetWindow<AIUIGeneratorWindow>();
            wnd.titleContent = new GUIContent("AI UI Gen");
        }

        private DropdownField providerDropdown;
        private DropdownField modeDropdown;
        private VisualElement customContextContainer;
        private TextField customContextField;
        private TextField moduleNameField;
        private TextField promptField;
        private Button generateBtn;
        private Label statusLabel;

        public void CreateGUI()
        {
            // Load UXML
            // Note: In a package, we need to load via AssetDatabase with correct path or use Resources.
            // Since we don't know the install path accurately if imported via package manager vs local,
            // we'll try to find it or assume strict structure.
            // For now, let's look for the guid or load relative if known.
            // A common pattern is GUID searching.

            var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Packages/com.ai.ui.generator/Editor/Window/AIUIGeneratorWindow.uxml");
            if (visualTree == null)
            {
                // Fallback for local development if not recognized as a package yet (e.g. in Assets folder)
                visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/com.ai.ui.generator/Editor/Window/AIUIGeneratorWindow.uxml");
            }
            if (visualTree == null) // Absolute fallback
            {
                 visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("com.ai.ui.generator/Editor/Window/AIUIGeneratorWindow.uxml");
            }

            if (visualTree != null)
            {
                visualTree.CloneTree(rootVisualElement);
            }
            else
            {
                rootVisualElement.Add(new Label("Error: Could not load AIUIGeneratorWindow.uxml"));
                return;
            }

            // Query Elements
            providerDropdown = rootVisualElement.Q<DropdownField>("provider-dropdown");
            modeDropdown = rootVisualElement.Q<DropdownField>("mode-dropdown");
            customContextContainer = rootVisualElement.Q<VisualElement>("custom-context-container");
            customContextField = rootVisualElement.Q<TextField>("custom-context-field");
            moduleNameField = rootVisualElement.Q<TextField>("module-name-field");
            promptField = rootVisualElement.Q<TextField>("prompt-field");
            generateBtn = rootVisualElement.Q<Button>("generate-btn");
            statusLabel = rootVisualElement.Q<Label>("status-label");

            // Events
            modeDropdown.RegisterValueChangedCallback(evt =>
            {
                customContextContainer.style.display = (evt.newValue == "Custom") ? DisplayStyle.Flex : DisplayStyle.None;
            });

            generateBtn.clicked += OnGenerateClicked;
        }

        private async void OnGenerateClicked()
        {
            string prompt = promptField.value;
            string moduleName = moduleNameField.value;
            string providerName = providerDropdown.value;
            string modeName = modeDropdown.value;
            string customCode = customContextField.value;

            if (string.IsNullOrEmpty(prompt))
            {
                statusLabel.text = "Error: Please enter a prompt.";
                return;
            }

            statusLabel.text = "Generating...";
            generateBtn.SetEnabled(false);

            try
            {
                IAIProvider provider = null;
                if (providerName == "OpenAI") provider = new OpenAIProvider();
                else if (providerName == "Gemini") provider = new GeminiProvider();

                ArchitectureMode mode = ArchitectureMode.Auto;
                if (System.Enum.TryParse(modeName, out ArchitectureMode parsedMode))
                {
                    mode = parsedMode;
                }

                string fullPrompt = PromptBuilder.BuildPrompt(prompt, moduleName, mode, customCode);

                string response = await provider.GenerateContentAsync(fullPrompt);

                var assets = ResponseParser.Parse(response);

                // Determine output path - defaulting to Assets/GeneratedUI/{ModuleName}/
                string outputPath = $"Assets/GeneratedUI/{moduleName}";

                AssetGenerator.GenerateFiles(assets, outputPath, moduleName);

                statusLabel.text = $"Success! Generated at {outputPath}";
            }
            catch (System.Exception ex)
            {
                Debug.LogError(ex);
                statusLabel.text = $"Error: {ex.Message}";
            }
            finally
            {
                generateBtn.SetEnabled(true);
            }
        }
    }
}
