using Google.GenAI;
using Google.GenAI.Types;
using System.Data;
using System.Text.Json;

namespace Admin_Api.Services;

public class ChatbotService
{
    private readonly Client _client;
    private readonly StoreDataPlugin _plugin;

    public ChatbotService(IConfiguration config, StoreDataPlugin plugin)
    {
        var apiKey = config["Gemini:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
            throw new Exception("Missing Gemini:ApiKey");

        _client = new Client(apiKey: apiKey);
        _plugin = plugin;
    }

    public async Task<string> AskAsync(string userMessage)
    {
        var contents = new List<Content>
        {
            new() { Role = "user", Parts = [new Part { Text = userMessage }] }
        };

        for (int i = 0; i < 5; i++) // loop multi-step
        {
            var response = await _client.Models.GenerateContentAsync(
                model: "gemini-2.5-flash",
                contents: contents,
                config: new GenerateContentConfig
                {
                    SystemInstruction = SystemPrompt(),
                    Tools = [BuildTools()]
                }
            );

            var candidate = response.Candidates?.FirstOrDefault();
            if (candidate == null)
                return "AI không phản hồi";

            var content = candidate.Content;
            if (content?.Parts == null)
                return "AI trả về dữ liệu không hợp lệ";

            var functionCall = content.Parts
                .FirstOrDefault(p => p.FunctionCall != null)?.FunctionCall;

            //  Nếu không còn gọi tool → trả kết quả
            if (functionCall == null)
            {
                return content.Parts.FirstOrDefault(p => p.Text != null)?.Text
                       ?? "Không có phản hồi";
            }

            var toolResult = await CallPluginAsync(functionCall.Name!, functionCall.Args);

            // lưu history
            contents.Add(content);

            contents.Add(new Content
            {
                Role = "tool",
                Parts = [new Part
                {
                    FunctionResponse = new FunctionResponse
                    {
                        Name = functionCall.Name,
                        Response = new Dictionary<string, object>
                        {
                            ["data"] = toolResult
                        }
                    }
                }]
            });
        }

        return "AI không thể xử lý yêu cầu.";
    }


    // =====================================================
    // Đọc tên tool từ Gemini → gọi đúng method trong plugin
    // =====================================================
    private async Task<object> CallPluginAsync(string toolName, IDictionary<string, object>? args)
    {
        // Helper đọc giá trị từ args an toàn
        T? Get<T>(string key)
        {
            if (args == null || !args.TryGetValue(key, out var val)) return default;
            if (val is JsonElement je) return je.Deserialize<T>();
            return (T)Convert.ChangeType(val, typeof(T));
        }

        return toolName switch
        {
            "get_categories" =>
                await _plugin.GetCategoriesAsync(),

            "get_stores" =>
                await _plugin.GetStoresAsync(),

            "get_products" =>
                await _plugin.GetProductsAsync(
                    categoryId: Get<int?>("category_id"),
                    minPrice: Get<decimal?>("min_price"),
                    maxPrice: Get<decimal?>("max_price"),
                    sortBy: Get<string?>("sort_by"),
                    limit: Get<int?>("limit")
                ),

            "get_top_products_per_category" =>
                await _plugin.GetTopProductsPerCategoryAsync(
                    topN: Get<int?>("top_n") ?? 3
                ),

            "get_revenue" =>
                await _plugin.GetRevenueAsync(
                    fromDate: Get<string?>("from_date"),
                    toDate: Get<string?>("to_date"),
                    storeId: Get<int?>("store_id")
                ),

            "get_best_selling_products" =>
                await _plugin.GetBestSellingProductsAsync(
                    limit: Get<int?>("limit") ?? 10,
                    fromDate: Get<string?>("from_date"),
                    toDate: Get<string?>("to_date")
                ),

            "get_inventory" =>
                await _plugin.GetInventoryAsync(
                    storeId: Get<int?>("store_id"),
                    productId: Get<int?>("product_id")
                ),

            _ => new { error = $"Tool '{toolName}' không tồn tại" }
        };
    }

    // =====================================================
    // Khai báo các tool để Gemini biết có thể gọi gì
    // =====================================================
    private static Tool BuildTools() => new()
    {
        FunctionDeclarations =
        [
            new FunctionDeclaration
            {
                Name        = "get_categories",
                Description = "Lấy danh sách tất cả danh mục sản phẩm."
            },
            new FunctionDeclaration
            {
                Name        = "get_stores",
                Description = "Lấy danh sách tất cả cửa hàng."
            },
            new FunctionDeclaration
            {
                Name        = "get_products",
                Description  = "Lấy danh sách sản phẩm. Có thể lọc theo danh mục, giá, sắp xếp.",
                Parameters  = new Schema
                {
                    Type       = Google.GenAI.Types.Type.Object,
                    Properties = new Dictionary<string, Schema>
                    {
                        ["category_id"] = new() { Type = Google.GenAI.Types.Type.Integer, Description = "ID danh mục (optional)" },
                        ["min_price"]   = new() { Type = Google.GenAI.Types.Type.Number,  Description = "Giá tối thiểu (optional)" },
                        ["max_price"]   = new() { Type = Google.GenAI.Types.Type.Number,  Description = "Giá tối đa (optional)" },
                        ["sort_by"]     = new() { Type = Google.GenAI.Types.Type.String,  Description = "price_asc | price_desc | name" },
                        ["limit"]       = new() { Type = Google.GenAI.Types.Type.Integer, Description = "Số kết quả tối đa" }
                    }
                }
            },
            new FunctionDeclaration
            {
                Name        = "get_top_products_per_category",
                Description = "Lấy N sản phẩm giá cao nhất trong mỗi danh mục.",
                Parameters  = new Schema
                {
                    Type       = Google.GenAI.Types.Type.Object,
                    Properties = new Dictionary<string, Schema>
                    {
                        ["top_n"] = new() { Type = Google.GenAI.Types.Type.Integer, Description = "Số sản phẩm top mỗi danh mục (mặc định 3)" }
                    }
                }
            },
            new FunctionDeclaration
            {
                Name        = "get_revenue",
                Description = "Xem doanh thu theo khoảng ngày và cửa hàng.",
                Parameters  = new Schema
                {
                    Type       = Google.GenAI.Types.Type.Object,
                    Properties = new Dictionary<string, Schema>
                    {
                        ["from_date"] = new() { Type = Google.GenAI.Types.Type.String,  Description = "Từ ngày yyyy-MM-dd (optional)" },
                        ["to_date"]   = new() { Type = Google.GenAI.Types.Type.String,  Description = "Đến ngày yyyy-MM-dd (optional)" },
                        ["store_id"]  = new() { Type = Google.GenAI.Types.Type.Integer, Description = "ID cửa hàng (optional)" }
                    }
                }
            },
            new FunctionDeclaration
            {
                Name        = "get_best_selling_products",
                Description = "Xếp hạng sản phẩm bán chạy nhất theo số lượng.",
                Parameters  = new Schema
                {
                    Type       = Google.GenAI.Types.Type.Object,
                    Properties = new Dictionary<string, Schema>
                    {
                        ["limit"]     = new() { Type = Google.GenAI.Types.Type.Integer, Description = "Số sản phẩm muốn xem (mặc định 10)" },
                        ["from_date"] = new() { Type = Google.GenAI.Types.Type.String,  Description = "Từ ngày yyyy-MM-dd (optional)" },
                        ["to_date"]   = new() { Type = Google.GenAI.Types.Type.String,  Description = "Đến ngày yyyy-MM-dd (optional)" }
                    }
                }
            },
            new FunctionDeclaration
            {
                Name        = "get_inventory",
                Description = "Xem tồn kho hiện tại theo sản phẩm hoặc cửa hàng.",
                Parameters  = new Schema
                {
                    Type       = Google.GenAI.Types.Type.Object,
                    Properties = new Dictionary<string, Schema>
                    {
                        ["store_id"]   = new() { Type = Google.GenAI.Types.Type.Integer, Description = "ID cửa hàng (optional)" },
                        ["product_id"] = new() { Type = Google.GenAI.Types.Type.Integer, Description = "ID sản phẩm (optional)" }
                    }
                }
            }
        ]
    };

    // ──────────────────────────────────────────────────────────
    // System prompt
    // ──────────────────────────────────────────────────────────
    private static Content SystemPrompt() => new()
    {
        Role = "model",
        Parts = [new Part
        {
            Text = """
                   Bạn là trợ lý AI của hệ thống quản lý cửa hàng.

                   NGUYÊN TẮC:
                   - Chỉ trả lời dựa trên dữ liệu thực từ các tool được cung cấp.
                   - KHÔNG tự bịa số liệu, giá cả, hay tên sản phẩm.
                   - Nếu câu hỏi liên quan đến dữ liệu, hãy gọi tool phù hợp trước khi trả lời.
                   - Trả lời bằng tiếng Việt, tự nhiên và rõ ràng.
                   - Nếu không có đủ dữ liệu để trả lời, hãy nói thẳng.
                   """
        }]
    };
}