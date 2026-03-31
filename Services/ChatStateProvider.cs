using Microsoft.SemanticKernel.ChatCompletion;

namespace Admin_Api.Services;

public class ChatStateProvider
{
    public ChatHistory History { get; }

    public ChatStateProvider()
    {
        // ( system prompt ) cho AI
        History = new ChatHistory("Bạn là một trợ lý ảo của cửa hàng. Bạn có khả năng gọi hàm (tools) để tra cứu dữ liệu sản phẩm, giá cả và doanh số để trả lời khách hàng. Hãy trả lời đầy đủ, thân thiện bằng tiếng Việt. Quan trọng: Hãy chủ động gọi hàm khi khách hỏi về dữ liệu cửa hàng.");
    }
}
