using System.Net;
using System.Text;
using System.Text.Json;
using Application;
using Contract;
using Contract.AIChats;
using Contract.Base;
using Core.Const;
using Core.Exceptions;
using Domain.AIChat;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SqlServ4r.Repository.AIChats;
using Volo.Abp.DependencyInjection;

namespace Application.AIChats
{
    public class AIChatService : ServiceBase, IAIChatService, ITransientDependency
    {
        private readonly AIChatRepository _aiChatRepository;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AIChatService> _logger;

        public AIChatService(
            AIChatRepository aiChatRepository,
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<AIChatService> logger)
        {
            _aiChatRepository = aiChatRepository;
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ApiResponseBase<AIChatResponseDto>> ChatWithAIAsync(CreateAIChatDto input)
        {
            var dataList = new ApiResponseBase<AIChatResponseDto>();
            try 
            {
                // Call AI API
                // var aiResponse = await CallAIAgentAsync(input.Question);
                
                // Create AI Chat entity
                var aiChat = new AIChat
                {
                    UserId = input.UserId,
                    Question = input.Question,
                    Answer = input.Answer,
                    CreatedAt = DateTime.UtcNow
                };

                // Save to database
                await _aiChatRepository.AddAsync(aiChat);

                dataList.Data = new AIChatResponseDto
                {
                    ChatId = aiChat.Id,
                    Question = aiChat.Question,
                    Answer = aiChat.Answer,
                    CreatedAt = aiChat.CreatedAt,
                    Success = true
                };
                return dataList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while chatting with AI for user {UserId}", input.UserId);
                
                dataList.Data = new AIChatResponseDto
                {
                    Question = input.Question,
                    Success = false,
                    ErrorMessage = ex.Message
                };
                return dataList;
            }
        }

        public async Task<ApiResponseBase<List<AIChatDto>>> GetChatHistoryAsync(int userId, int limit = 50)
        {
            var dataList = new ApiResponseBase<List<AIChatDto>>();
            var chats = await _aiChatRepository.GetChatHistoryByUserIdAsync(userId, limit);
            dataList.Data = ObjectMapper.Map<List<AIChat>, List<AIChatDto>>(chats);
            return dataList;
        }

        public async Task<ApiResponseBase<List<AIChatDto>>> GetChatListAsync(AIChatFilterDto filter)
        {
            var dataList = new ApiResponseBase<List<AIChatDto>>();
            
            try
            {
                var query = _aiChatRepository.GetQueryable().AsQueryable();

                // Apply filters
                if (filter.UserId.HasValue)
                {
                    query = query.Where(x => x.UserId == filter.UserId.Value);
                }

                if (!string.IsNullOrEmpty(filter.SearchText))
                {
                    query = query.Where(x => x.Question.Contains(filter.SearchText) || 
                                           x.Answer.Contains(filter.SearchText));
                }

                if (filter.FromDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt >= filter.FromDate.Value);
                }

                if (filter.ToDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt <= filter.ToDate.Value);
                }

                // Order by newest first
                query = query.OrderByDescending(x => x.CreatedAt);

                // Get total count
                dataList.TotalItems = await query.CountAsync();

                // Apply pagination
                var data = await query
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .ToListAsync();

                var dtoList = ObjectMapper.Map<List<AIChat>, List<AIChatDto>>(data);
                dataList.Data = dtoList;
                return dataList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting chat list");
                throw new GlobalException("Lỗi khi lấy danh sách chat", HttpStatusCode.InternalServerError);
            }
        }

        public async Task<ApiResponseBase<AIChatDto?>> GetChatByIdAsync(int id)
        {
            var dataList = new ApiResponseBase<AIChatDto?>();
            var chat = await _aiChatRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (chat == null)
            {
                dataList.Data = null;
                return dataList;
            }

            dataList.Data = ObjectMapper.Map<AIChat, AIChatDto>(chat);
            return dataList;
        }

        public async Task<ApiResponseBase<bool>> DeleteChatAsync(int id)
        {
            var dataList = new ApiResponseBase<bool>();
            var chat = await _aiChatRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (chat == null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

            _aiChatRepository.Remove(chat);
            dataList.Data = true;
            return dataList;
        }

        public async Task<ApiResponseBase<List<AIChatDto>>> SearchChatsAsync(string searchText, int? userId = null)
        {
            var dataList = new ApiResponseBase<List<AIChatDto>>();
            var chats = await _aiChatRepository.SearchChatsAsync(searchText, userId);
            dataList.Data = ObjectMapper.Map<List<AIChat>, List<AIChatDto>>(chats);
            return dataList;
        }

        /// <summary>
        /// Call external AI Agent API (OpenAI GPT format)
        /// </summary>
        /// <param name="question">User's question</param>
        /// <returns>AI's response</returns>
        private async Task<string> CallAIAgentAsync(string question)
        {
            try
            {
                // Get AI API configuration from appsettings
                var aiApiUrl = _configuration["AIAgent:ApiUrl"];
                var apiKey = _configuration["AIAgent:ApiKey"];
                var model = _configuration["AIAgent:Model"] ?? "gpt-3.5-turbo";
                var maxTokens = int.Parse(_configuration["AIAgent:MaxTokens"] ?? "1000");
                var temperature = double.Parse(_configuration["AIAgent:Temperature"] ?? "0.7");
                
                if (string.IsNullOrEmpty(aiApiUrl))
                {
                    throw new Exception("AI Agent API URL không được cấu hình");
                }

                // Prepare OpenAI API request payload
                var requestPayload = new
                {
                    model = model,
                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content = "Bạn là một AI assistant thông minh và hữu ích. Hãy trả lời câu hỏi bằng tiếng Việt một cách chi tiết và chính xác."
                        },
                        new
                        {
                            role = "user",
                            content = question
                        }
                    },
                    max_tokens = maxTokens,
                    temperature = temperature
                };

                var jsonContent = JsonSerializer.Serialize(requestPayload, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Add API key to headers if provided
                if (!string.IsNullOrEmpty(apiKey))
                {
                    _httpClient.DefaultRequestHeaders.Clear();
                    _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                }

                // Set timeout
                _httpClient.Timeout = TimeSpan.FromSeconds(30);

                // Make API call
                var response = await _httpClient.PostAsync(aiApiUrl, httpContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    
                    // Parse OpenAI response format
                    var openAiResponse = JsonSerializer.Deserialize<OpenAIApiResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    return openAiResponse?.Choices?.FirstOrDefault()?.Message?.Content 
                           ?? "AI không thể trả lời câu hỏi này.";
                }
                else
                {
                    _logger.LogError("AI API returned error: {StatusCode} - {ReasonPhrase}", 
                        response.StatusCode, response.ReasonPhrase);
                    
                    return "Xin lỗi, tôi không thể trả lời câu hỏi này lúc này. Vui lòng thử lại sau.";
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Network error while calling AI API");
                return "Lỗi kết nối đến AI service. Vui lòng thử lại sau.";
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "AI API call timeout");
                return "AI service đang quá tải. Vui lòng thử lại sau.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while calling AI API");
                return "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại sau.";
            }
        }
    }

    /// <summary>
    /// Model for OpenAI API response
    /// </summary>
    public class OpenAIApiResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public long Created { get; set; }
        public string Model { get; set; } = string.Empty;
        public Choice[]? Choices { get; set; }
        public Usage? Usage { get; set; }
    }

    public class Choice
    {
        public int Index { get; set; }
        public Message? Message { get; set; }
        public string FinishReason { get; set; } = string.Empty;
    }

    public class Message
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class Usage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}
