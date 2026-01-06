using NUnit.Framework;
using AIUIGenerator.Editor.Logic;

namespace AIUIGenerator.Editor.Tests
{
    public class ParsingTests
    {
        [Test]
        public void TestResponseParser_ExtractsBlocks()
        {
            string aiResponse = @"
Here is your UI:

```xml
<ui:UXML>...</ui:UXML>
```

```css
.my-label { color: red; }
```

```csharp
public class MyUI : MonoBehaviour {}
```
";
            var assets = ResponseParser.Parse(aiResponse);

            Assert.AreEqual("<ui:UXML>...</ui:UXML>", assets.UxmlContent);
            Assert.AreEqual(".my-label { color: red; }", assets.UssContent);
            Assert.AreEqual("public class MyUI : MonoBehaviour {}", assets.CsharpContent);
        }

        [Test]
        public void TestResponseParser_HandlesAlternativeTags()
        {
             string aiResponse = @"
```uxml
<ui:UXML>...</ui:UXML>
```
```uss
.style {}
```
```cs
// code
```
";
            var assets = ResponseParser.Parse(aiResponse);
            Assert.AreEqual("<ui:UXML>...</ui:UXML>", assets.UxmlContent);
            Assert.AreEqual(".style {}", assets.UssContent);
            Assert.AreEqual("// code", assets.CsharpContent);
        }

        [Test]
        public void TestPromptBuilder_IncludesMode()
        {
            string prompt = PromptBuilder.BuildPrompt("Make a button", "TestModule", ArchitectureMode.MVVM);
            Assert.IsTrue(prompt.Contains("Model-View-ViewModel"));
            Assert.IsTrue(prompt.Contains("Make a button"));
            Assert.IsTrue(prompt.Contains("TestModule"));
        }
    }
}
