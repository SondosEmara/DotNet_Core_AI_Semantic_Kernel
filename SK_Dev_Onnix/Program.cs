using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.HuggingFace;
using Microsoft.SemanticKernel.Connectors.Onnx;


namespace SK_Dev_HuggingFace
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            /*Onnix Model =>> Connect To Local Model. i download model from huggging face "Phi-3.5-mini-instruct-onnx "
             git clone https://huggingface.co/onnx-community/TinyLlama-1.1B-Chat-v1.0-ONNX
             */


            var modelId = "tinyllama-chat";
            var modelPath = "";



            // Build kernel with DeepSeek
            var builder = Kernel.CreateBuilder();
            var kernel = builder.AddOnnxRuntimeGenAIChatCompletion(modelId, modelPath).Build();
            var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();


            // Define settings for OpenAI prompt execution
            OnnxRuntimeGenAIPromptExecutionSettings settings = new()
            {
                Temperature = 0.9f,
                MaxTokens = 1500,
            };


            while (true)
            {
                // Get input from user
                Console.Write("Enter your prompt: ");   
                var prompt = Console.ReadLine();
                if (string.IsNullOrEmpty(prompt)) break;


                var response = await chatCompletionService.GetChatMessageContentAsync(prompt, settings);
                Console.WriteLine($"\n{response.Content}");
            }
            ((OnnxRuntimeGenAIChatCompletionService)chatCompletionService).Dispose();
        }

    }
}
