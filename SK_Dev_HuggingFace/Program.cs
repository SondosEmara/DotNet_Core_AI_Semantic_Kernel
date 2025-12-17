using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.HuggingFace;

namespace SK_Dev_HuggingFace
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
                /*Hugging Face is a platform and community where developers and researchers share and use machine-learning models.*/

          
                var gt = "";
                var modelId = "deepseek-ai/DeepSeek-V3.2:novita"; // DeepSeek via GitHub
                var endpoint = "https://router.huggingface.co";

                // Build kernel with DeepSeek
                var builder = Kernel.CreateBuilder();
                var kernel = builder.AddHuggingFaceChatCompletion( modelId, new Uri(endpoint), gt).Build();
                var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

                var huggingFacePromptExecutionSettings = new HuggingFacePromptExecutionSettings
                {
                    UseCache= false,
                    Temperature = 0.1f,
                    MaxTokens = 200,
                };

                while (true)
                {
                    // Get input from user
                    Console.Write("Enter your prompt: ");
                    var prompt = Console.ReadLine();
                    if (string.IsNullOrEmpty(prompt)) break;


                    var response = await chatCompletionService.GetChatMessageContentAsync(prompt,huggingFacePromptExecutionSettings);

                    Console.WriteLine($"\n{response.Content}");
                }
            }
       
    }
}
