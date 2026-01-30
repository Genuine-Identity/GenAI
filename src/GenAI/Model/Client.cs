using System;
using Microsoft.Extensions.AI;
using OllamaSharp;
using ElBruno.OllamaSharp.Extensions;
namespace GenAI.Model
{
    public class Client : IClient
    {
        private readonly IChatClient _chatClient;
        public Client()
        {
            string ollamaEndpoint = "http://localhost:11434";
            _chatClient =  new OllamaApiClient(new Uri(ollamaEndpoint), "llama3.2" )
                .SetTimeout(TimeSpan.FromMinutes(5));
        }
       
        public async Task<ChatResponse> Send(PromptRequest promptRequest)
        {
            var response = await _chatClient.GetResponseAsync(promptRequest.Prompt);
            return response;
        }
    }
}
