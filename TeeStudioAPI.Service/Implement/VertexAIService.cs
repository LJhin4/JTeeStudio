using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Service.Implement
{
    public class VertexAIService
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ExtensionService _extensionService;
        public VertexAIService(IConfiguration configuration, IHttpClientFactory httpClientFactory, ExtensionService extensionService)
        {
            _config = configuration;
            _httpClientFactory = httpClientFactory;
            _extensionService = extensionService;
        }
        public async Task<Result<string>> GenerateImageVertexAI(string promt, string fileName)
        {
            try
            {
                string jsonKeyPath = _config["Api:VertexAI:jsonKeyPath"];
                string projectId = _config["Api:VertexAI:projectId"];
                string location = _config["Api:VertexAI:location"];
                string modelId = _config["Api:VertexAI:modelId"];
                string urlCredential = _config["Api:VertexAI:googleCredential"];
                string url = _config["Api:VertexAI:generation"];

                // 1. Tạo GoogleCredential từ file
                GoogleCredential googleCredential = GoogleCredential
                    .FromFile(jsonKeyPath)
                    .CreateScoped(urlCredential);

                // 2. Lấy access token từ GoogleCredential
                var accessToken = await googleCredential.UnderlyingCredential.GetAccessTokenForRequestAsync();

                // 2. Tạo nội dung request (prompt / instance)
                var requestBody = new
                {
                    instances = new object[]
                    {
                    new {
                        prompt = promt
                    }
                    },
                    parameters = new
                    {
                        sampleCount = 1
                    }
                };

                string jsonContent = JsonConvert.SerializeObject(requestBody);

                // 3. Gửi POST request
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string endpoint = url.Replace("{location}", location);
                    endpoint = endpoint.Replace("{projectId}", projectId);
                    endpoint = endpoint.Replace("{modelId}", modelId);

                    var content = new StringContent(jsonContent);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                    Console.WriteLine("Sending request to Vertex AI...");
                    var response = await client.PostAsync(endpoint, content);
                    string result = await response.Content.ReadAsStringAsync();

                    // Parse base64 image (support multiple predictions)
                    using var doc = JsonDocument.Parse(result);
                    var predictions = doc.RootElement.GetProperty("predictions");
                    if (predictions.GetArrayLength() == 0)
                    {
                        return new Result<string>() { Success = false, Message = "No image predictions returned from GCP." };
                    }

                    // For demonstration, return the first image (you can loop for all if needed)
                    var base64Image = predictions[0].GetProperty("bytesBase64Encoded").GetString();
                    byte[] imageBytes = Convert.FromBase64String(base64Image);

                    // Optional: check finish-reason header
                    if (response.Headers.TryGetValues("finish-reason", out var reasons) && reasons.Contains("CONTENT_FILTERED"))
                    {
                        return new Result<string>() { Success = false, Message = "Image generation failed due to content filter." };
                    }

                    var pathSave = _config["FolderSave:VertexAI"];
                    var resultSave = await _extensionService.SaveFile(fileName, imageBytes, pathSave);

                    if (resultSave.Success)
                    {
                        return new Result<string>() { Success = true, Data = resultSave.Data };
                    }
                    else
                    {
                        return new Result<string>() { Success = false, Message = resultSave.Message ?? "Failed to save image." };
                    }
                }
            }
            catch (Exception ex)
            {
                return new Result<string>() { Success = false, Message = ex.Message };
            }
        }
    }
}
