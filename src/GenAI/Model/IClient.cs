using Microsoft.Extensions.AI;

namespace GenAI.Model
{
    public interface IClient
    {
        public Task<ChatResponse> Send(PromptRequest promptRequest);
    }
}
