using FitLife.Models.ViewModels;
using System.Text.Json;
using Google.GenAI;
using Google.GenAI.Types;
using System;
using System.Text;
using System.Net.Http.Json;

namespace FitLife.Services
{
    public class AIService : IAIService
    {
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly Client? _client;
        private readonly IHttpClientFactory _httpClientFactory;
        private const string TEXT_MODEL = "gemini-2.5-flash";
        private const string IMAGE_MODEL = "gemini-2.5-flash-image";
        private const string API_BASE_URL = "https://generativelanguage.googleapis.com/v1beta";
        private const string API_V1_URL = "https://generativelanguage.googleapis.com/v1";

        public AIService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _apiKey = _configuration["GeminiApiKey"] ?? "";
            
            if (!string.IsNullOrEmpty(_apiKey))
            {
                // Set environment variable for SDK - SDK expects GOOGLE_API_KEY
                System.Environment.SetEnvironmentVariable("GOOGLE_API_KEY", _apiKey);
                _client = new Client();
            }
        }

        public async Task<AIResponseViewModel> GeneratePlanFromStatsAsync(int age, double weight, int height, string gender, string goal)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return new AIResponseViewModel
                {
                    Success = false,
                    ErrorMessage = "AI servisi yapılandırılmamış. Lütfen GeminiApiKey ayarlarını kontrol edin."
                };
            }

            var prompt = $@"Sen profesyonel bir spor antrenörü ve diyetisyensin.
Aşağıdaki özelliklere sahip bir kullanıcı için 1 günlük örnek antrenman ve diyet programı oluştur:
- Yaş: {age}
- Kilo: {weight}kg
- Boy: {height}cm
- Cinsiyet: {gender}
- Ana Hedef: {goal}

Cevabı SADECE saf JSON formatında döndür, hiçbir ek açıklama veya markdown formatı kullanma. JSON formatı şu şekilde olmalı:
{{
  ""workoutPlan"": ""buraya egzersiz planı"",
  ""dietPlan"": ""buraya diyet planı""
}}

JSON dışında hiçbir şey yazma. İçerik dili kesinlikle Türkçe olmalı. Samimi ve motive edici bir dil kullan.";

            try
            {
                if (_client == null)
                {
                    throw new Exception("Gemini client başlatılamadı. API key kontrol edin.");
                }

                var response = await _client.Models.GenerateContentAsync(
                    model: TEXT_MODEL,
                    contents: prompt
                );

                if (response?.Candidates == null || response.Candidates.Count == 0)
                {
                    throw new Exception("API'den geçerli yanıt alınamadı. Candidates listesi boş veya null.");
                }
                
                var text = response.Candidates[0].Content?.Parts?[0]?.Text;
                
                if (string.IsNullOrWhiteSpace(text))
                {
                    throw new Exception("API'den boş yanıt alındı. Lütfen tekrar deneyin.");
                }
                
                // Clean the text - remove markdown code blocks if present
                text = text.Trim();
                if (text.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
                {
                    text = text.Substring(7);
                }
                if (text.StartsWith("```", StringComparison.OrdinalIgnoreCase))
                {
                    text = text.Substring(3);
                }
                if (text.EndsWith("```", StringComparison.OrdinalIgnoreCase))
                {
                    text = text.Substring(0, text.Length - 3);
                }
                text = text.Trim();
                
                if (string.IsNullOrWhiteSpace(text))
                {
                    throw new Exception("API yanıtı işlendikten sonra boş kaldı. Muhtemelen sadece markdown formatı vardı.");
                }
                
                // Parse JSON response
                try
                {
                    // Use case-insensitive and flexible JSON options
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        AllowTrailingCommas = true,
                        ReadCommentHandling = JsonCommentHandling.Skip
                    };
                    
                    var result = JsonSerializer.Deserialize<AIResponseViewModel>(text, options);
                    
                    if (result == null)
                    {
                        throw new Exception($"JSON parse sonucu null. Ham yanıt: {text.Substring(0, Math.Min(500, text.Length))}...");
                    }
                    
                    // Check if we got the data
                    if (string.IsNullOrWhiteSpace(result.WorkoutPlan) && string.IsNullOrWhiteSpace(result.DietPlan))
                    {
                        // Try to extract data from raw JSON text manually
                        // Sometimes AI returns data in different property names
                        using var doc = JsonDocument.Parse(text);
                        var root = doc.RootElement;
                        
                        string? workoutPlan = null;
                        string? dietPlan = null;
                        
                        // Try different possible property names
                        if (root.TryGetProperty("workoutPlan", out var wp) || 
                            root.TryGetProperty("workout_plan", out wp) ||
                            root.TryGetProperty("WorkoutPlan", out wp) ||
                            root.TryGetProperty("egzersiz", out wp) ||
                            root.TryGetProperty("antrenman", out wp))
                        {
                            workoutPlan = wp.GetString();
                        }
                        
                        if (root.TryGetProperty("dietPlan", out var dp) || 
                            root.TryGetProperty("diet_plan", out dp) ||
                            root.TryGetProperty("DietPlan", out dp) ||
                            root.TryGetProperty("beslenme", out dp) ||
                            root.TryGetProperty("diyet", out dp))
                        {
                            dietPlan = dp.GetString();
                        }
                        
                        if (!string.IsNullOrWhiteSpace(workoutPlan) || !string.IsNullOrWhiteSpace(dietPlan))
                        {
                            return new AIResponseViewModel
                            {
                                Success = true,
                                WorkoutPlan = workoutPlan ?? "",
                                DietPlan = dietPlan ?? ""
                            };
                        }
                        
                        // If still not found, show the actual JSON structure
                        throw new Exception($"JSON parse edildi ancak workoutPlan veya dietPlan bulunamadı. JSON içeriği: {text.Substring(0, Math.Min(800, text.Length))}...");
                    }
                    
                    result.Success = true;
                    return result;
                }
                catch (JsonException jsonEx)
                {
                    // If JSON parsing fails, throw a more descriptive error
                    var errorMsg = $"API yanıtı JSON formatında değil veya boş string. ";
                    errorMsg += $"Yanıt uzunluğu: {text?.Length ?? 0}. ";
                    errorMsg += $"İlk 300 karakter: {(text?.Length > 300 ? text.Substring(0, 300) + "..." : text ?? "null")}. ";
                    errorMsg += $"JSON Parse Hatası: {jsonEx.Message}";
                    throw new Exception(errorMsg, jsonEx);
                }
            }
            catch (Exception ex)
            {
                var errorMessage = $"AI planı oluşturulurken hata: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nDetay: {ex.InnerException.Message}";
                }
                
                return new AIResponseViewModel
                {
                    Success = false,
                    ErrorMessage = errorMessage
                };
            }
        }

        public async Task<AIResponseViewModel> GeneratePlanFromPhotoAsync(string base64Image, string goal)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return new AIResponseViewModel
                {
                    Success = false,
                    ErrorMessage = "AI servisi yapılandırılmamış. Lütfen GeminiApiKey ayarlarını kontrol edin."
                };
            }

            var prompt = $@"Bu fotoğraftaki kişinin vücut tipini (ektomorf, mezomorf, endomorf vb.) ve tahmini yağ oranını analiz et.
Kişinin hedefi: ""{goal}"".

Buna göre:
1. Fotoğraf analizine dayalı kısa bir yorum yap.
2. Hedefine ulaşması için 1 günlük örnek egzersiz programı yaz.
3. Hedefine ulaşması için 1 günlük örnek diyet programı yaz.

Cevabı SADECE saf JSON formatında döndür, hiçbir ek açıklama veya markdown formatı kullanma. JSON formatı şu şekilde olmalı:
{{
  ""workoutPlan"": ""buraya egzersiz planı ve analiz"",
  ""dietPlan"": ""buraya diyet planı""
}}

JSON dışında hiçbir şey yazma. İçerik dili kesinlikle Türkçe olmalı. Samimi ve motive edici bir dil kullan.";

            try
            {
                if (_client == null)
                {
                    throw new Exception("Gemini client başlatılamadı. API key kontrol edin.");
                }

                // Use HTTP client directly for image upload
                // Note: Vision API may require v1beta endpoint with specific model support
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new object[]
                            {
                                new { inlineData = new { mimeType = "image/jpeg", data = base64Image } },
                                new { text = prompt }
                            }
                        }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Try v1beta endpoint first with image model
                var httpClient = _httpClientFactory.CreateClient();
                var url = $"{API_BASE_URL}/models/{IMAGE_MODEL}:generateContent?key={_apiKey}";
                var httpResponse = await httpClient.PostAsync(url, content);
                
                // If NotFound, try v1 endpoint as fallback with new client instance
                if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // Create new client instance for v1 endpoint
                    httpClient = _httpClientFactory.CreateClient();
                    url = $"https://generativelanguage.googleapis.com/v1/models/{IMAGE_MODEL}:generateContent?key={_apiKey}";
                    httpResponse = await httpClient.PostAsync(url, content);
                }
                
                if (!httpResponse.IsSuccessStatusCode)
                {
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    var requestInfo = $"URL: {url}, Model: {IMAGE_MODEL}, Image data length: {base64Image?.Length ?? 0}";
                    throw new Exception($"Gemini API Error ({httpResponse.StatusCode}): {errorContent}. {requestInfo}");
                }

                var responseJson = await httpResponse.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(responseJson);
                
                if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                {
                    throw new Exception("API'den geçerli yanıt alınamadı. Candidates listesi boş veya null.");
                }

                var text = candidates[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
                
                if (string.IsNullOrWhiteSpace(text))
                {
                    throw new Exception("API'den boş yanıt alındı. Lütfen tekrar deneyin.");
                }
                
                // Continue with text processing (same as text-only method)
                var processedText = text.Trim();
                if (processedText.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
                {
                    processedText = processedText.Substring(7);
                }
                if (processedText.StartsWith("```", StringComparison.OrdinalIgnoreCase))
                {
                    processedText = processedText.Substring(3);
                }
                if (processedText.EndsWith("```", StringComparison.OrdinalIgnoreCase))
                {
                    processedText = processedText.Substring(0, processedText.Length - 3);
                }
                processedText = processedText.Trim();
                
                if (string.IsNullOrWhiteSpace(processedText))
                {
                    throw new Exception("API yanıtı işlendikten sonra boş kaldı.");
                }
                
                // Parse JSON response (reuse the same parsing logic)
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true,
                    ReadCommentHandling = JsonCommentHandling.Skip
                };
                
                var result = JsonSerializer.Deserialize<AIResponseViewModel>(processedText, options);
                
                if (result != null && (!string.IsNullOrEmpty(result.WorkoutPlan) || !string.IsNullOrEmpty(result.DietPlan)))
                {
                    result.Success = true;
                    return result;
                }
                
                // Manual extraction if needed (same as text method)
                using var jsonDoc = JsonDocument.Parse(processedText);
                var root = jsonDoc.RootElement;
                
                string? workoutPlan = null;
                string? dietPlan = null;
                
                if (root.TryGetProperty("workoutPlan", out var wp) || 
                    root.TryGetProperty("workout_plan", out wp) ||
                    root.TryGetProperty("WorkoutPlan", out wp) ||
                    root.TryGetProperty("egzersiz", out wp) ||
                    root.TryGetProperty("antrenman", out wp))
                {
                    workoutPlan = wp.GetString();
                }
                
                if (root.TryGetProperty("dietPlan", out var dp) || 
                    root.TryGetProperty("diet_plan", out dp) ||
                    root.TryGetProperty("DietPlan", out dp) ||
                    root.TryGetProperty("beslenme", out dp) ||
                    root.TryGetProperty("diyet", out dp))
                {
                    dietPlan = dp.GetString();
                }
                
                if (!string.IsNullOrWhiteSpace(workoutPlan) || !string.IsNullOrWhiteSpace(dietPlan))
                {
                    return new AIResponseViewModel
                    {
                        Success = true,
                        WorkoutPlan = workoutPlan ?? "",
                        DietPlan = dietPlan ?? ""
                    };
                }
                
                throw new Exception($"JSON parse edildi ancak workoutPlan veya dietPlan bulunamadı. JSON içeriği: {processedText.Substring(0, Math.Min(800, processedText.Length))}...");
            }
            catch (Exception ex)
            {
                var errorMessage = $"AI planı oluşturulurken hata: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nDetay: {ex.InnerException.Message}";
                }
                
                return new AIResponseViewModel
                {
                    Success = false,
                    ErrorMessage = errorMessage
                };
            }
        }

        public Task<string?> GenerateGoalImageAsync(string gender, string goal, string currentBodyType = "average")
        {
            if (string.IsNullOrEmpty(_apiKey))
                return Task.FromResult<string?>(null);

            // Note: Image generation API implementation would go here
            // This is a placeholder - actual implementation depends on Gemini API capabilities
            // For now, return null as the feature is not fully implemented
            return Task.FromResult<string?>(null);
        }
    }
}
