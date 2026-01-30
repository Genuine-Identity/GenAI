using Microsoft.Extensions.AI;

namespace GenAI.Model
{
    public interface ITicketSummarizer
    {
        public Task<ChatResponse> GenerateLongSummaryAsync(string input);
        public Task<ChatResponse> GenerateShortSummaryAsync(string input);
    }
}
