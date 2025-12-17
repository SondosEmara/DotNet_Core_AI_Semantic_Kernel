using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.AzureAIInference;


namespace SK_Dev_AzureAIInterface
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            /*
             Unified Interface AI Inference provides a standardized API that works across different model providers and deployments. You just change the configuration, not the code.
             Create a Azure AI Foundary New Project.
             */

            var modelId = "";
            var endpoint = "";
            var gt = "";


            var builder = Kernel.CreateBuilder();
            builder.AddAzureAIInferenceChatCompletion(modelId, gt, new Uri(endpoint));
            Kernel kernel = builder.Build();
            var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();
            var azureAIInferencePromptExecutionSettings = new AzureAIInferencePromptExecutionSettings
            {
                Temperature = 0.1f,
                MaxTokens = 1500,
            };
           

            while (true)
            {
                // Get input from user
                Console.Write("\nEnter your prompt: ");
                var prompt = Console.ReadLine();
                if (string.IsNullOrEmpty(prompt)) break;

                var history = new ChatHistory(systemMessage: "You are a friendly AI Assistant that answers in a friendly manner");
                history.AddUserMessage(prompt);

                var response = await chatCompletionService.GetChatMessageContentAsync(history, azureAIInferencePromptExecutionSettings);
                var usage = (response.InnerContent as OpenAI.Chat.ChatCompletion)?.Usage ?? default;

                Console.WriteLine(response.Content);
                Console.WriteLine($"\n\t Input Token : {usage?.InputTokenCount}");
                Console.WriteLine($"\n\t Output Token : {usage?.OutputTokenCount}");
                Console.WriteLine($"\n\t Total Token : {usage?.TotalTokenCount}");

            }

        }
    }
}
