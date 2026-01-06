using System.Text;
using System.Threading.Tasks;
using AIUIGenerator.Editor.Settings;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System;

namespace AIUIGenerator.Editor.Services
{
    public class GeminiProvider : IAIProvider
    {
        private const string API_URL_TEMPLATE = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={0}";

        public async Task<string> GenerateContentAsync(string prompt)
        {
            var apiKey = AISettings.instance.GeminiKey;
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("Gemini API Key is missing. Please configure it in Project Settings.");
            }

            var requestData = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            string jsonBody = JsonConvert.SerializeObject(requestData);
            byte[] rawBody = Encoding.UTF8.GetBytes(jsonBody);

            string url = string.Format(API_URL_TEMPLATE, apiKey);

            using (var webRequest = new UnityWebRequest(url, "POST"))
            {
                webRequest.uploadHandler = new UploadHandlerRaw(rawBody);
                webRequest.downloadHandler = new DownloadHandlerBuffer();
                webRequest.SetRequestHeader("Content-Type", "application/json");

                var operation = webRequest.SendWebRequest();

                while (!operation.isDone)
                    await Task.Yield();

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    throw new Exception($"Gemini API Error: {webRequest.error} - {webRequest.downloadHandler.text}");
                }

                var responseJson = webRequest.downloadHandler.text;
                var response = JsonConvert.DeserializeObject<GeminiResponse>(responseJson);

                // Assuming first candidate and part
                if (response.candidates != null && response.candidates.Length > 0)
                {
                    var parts = response.candidates[0].content.parts;
                    if (parts != null && parts.Length > 0)
                    {
                        return parts[0].text;
                    }
                }

                return string.Empty;
            }
        }

        private class GeminiResponse
        {
            public Candidate[] candidates { get; set; }
        }

        private class Candidate
        {
            public Content content { get; set; }
        }

        private class Content
        {
            public Part[] parts { get; set; }
        }

        private class Part
        {
            public string text { get; set; }
        }
    }
}
