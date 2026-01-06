using System.Text;
using System.Threading.Tasks;
using AIUIGenerator.Editor.Settings;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System;

namespace AIUIGenerator.Editor.Services
{
    public class OpenAIProvider : IAIProvider
    {
        private const string API_URL = "https://api.openai.com/v1/chat/completions";

        public async Task<string> GenerateContentAsync(string prompt)
        {
            var apiKey = AISettings.instance.OpenAIKey;
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("OpenAI API Key is missing. Please configure it in Project Settings.");
            }

            var requestData = new
            {
                model = "gpt-4o", // Or gpt-3.5-turbo, configurable if needed. Using a strong model for code generation.
                messages = new[]
                {
                    new { role = "system", content = "You are an expert Unity UI Toolkit developer." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.2
            };

            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] rawBody = Encoding.UTF8.GetBytes(jsonBody);

            using (var webRequest = new UnityWebRequest(API_URL, "POST"))
            {
                webRequest.uploadHandler = new UploadHandlerRaw(rawBody);
                webRequest.downloadHandler = new DownloadHandlerBuffer();
                webRequest.SetRequestHeader("Content-Type", "application/json");
                webRequest.SetRequestHeader("Authorization", $"Bearer {apiKey}");

                var operation = webRequest.SendWebRequest();

                while (!operation.isDone)
                    await Task.Yield();

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    throw new Exception($"OpenAI API Error: {webRequest.error} - {webRequest.downloadHandler.text}");
                }

                var responseJson = webRequest.downloadHandler.text;
                var response = JsonConvert.DeserializeObject<OpenAIResponse>(responseJson);
                return response.choices[0].message.content;
            }
        }

        private class OpenAIResponse
        {
            public Choice[] choices { get; set; }
        }

        private class Choice
        {
            public Message message { get; set; }
        }

        private class Message
        {
            public string content { get; set; }
        }
    }
}
