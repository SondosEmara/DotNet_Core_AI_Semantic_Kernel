using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Text.Json;

namespace SK_Dev_POC_1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            /*Use DeepSeek via GitHub (Free Moduels)*/
            // DeepSeek configuration
            var gt = "";
            var modelId = "DeepSeek-V3-0324"; // DeepSeek via GitHub
            var endpoint = "https://models.inference.ai.azure.com";

            // Build kernel with DeepSeek
            var builder = Kernel.CreateBuilder();
            var kernel = builder.AddOpenAIChatCompletion(
                                          modelId: modelId,
                                          endpoint: new Uri(endpoint),
                                          apiKey: gt)
                                  .Build();

            // Create a chat history
            var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

            var openAIPromptExecutionSettings = new OpenAIPromptExecutionSettings
            {
                ChatSystemPrompt = "You are a friendly AI Assistant that answers in a friendly manner.",
                Temperature = 0.1,
                MaxTokens = 200,
            };

            Console.WriteLine("DeepSeek Chat (press Enter with empty prompt to exit)\n");

            while (true)
            {
                // Get input from user
                Console.Write("Enter your prompt: ");
                var prompt = Console.ReadLine();
                if (string.IsNullOrEmpty(prompt)) break;


                var response = await chatCompletionService.GetChatMessageContentAsync(
                    prompt,
                    openAIPromptExecutionSettings);

                var usage = (response.InnerContent as OpenAI.Chat.ChatCompletion)?.Usage ?? default;


                Console.WriteLine($"\n{response.Content}");
                Console.WriteLine($"\nInput Tokens: {usage?.InputTokenCount}");
                Console.WriteLine($"Output Tokens: {usage?.OutputTokenCount}");
                Console.WriteLine($"Total Tokens: {usage?.TotalTokenCount}\n");

            }
        }
    }
}