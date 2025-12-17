using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Text.Json;
using System.Text.Json.Serialization;

#pragma warning disable SKEXP0010 

namespace ai_multimodal
{
    /// <summary>
    /// Show the concepts of using a Multi-Modal AI model to analyze traffic congestion images.
    /// Also shows how to use Formated Output to get a deterministic response.
    /// </summary>
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var gt = "";
            var modelId = "gpt-4.1";
            var endpoint = "https://models.inference.ai.azure.com";


            AzureOpenAIChatCompletionService chatCompletionService = new(
                deploymentName: modelId,
                apiKey: gt,
                endpoint: endpoint,
                modelId: modelId
            );


            var executionSettings = new OpenAIPromptExecutionSettings
            {
                ResponseFormat = typeof(CameraResult)
            };

            // Get all image files from the "images" directory
            var imageFiles = Directory.GetFiles("images", "*.jpg");
            foreach (var imageFile in imageFiles)
            {
                //Load Image into memory
                Console.WriteLine($"Image: {imageFile}");
                byte[] bytes = File.ReadAllBytes(imageFile);

                // Create a chat history with an initial system message
                ChatHistory history = new ChatHistory(
                    @"  you are a traffic analyzer AI that monitors traffic congestion images and congestion level.
                        Heavy congestion level is when there is very little room between cars and vehicles are breaking.
                        Medium congestion is when there is a lot of cars but they are not braking.
                        Low traffic is when there are few cars on the road
                        In addition, attempt to determine if the image was taken with a malfunctioning camera by looking for distorted image or missing content ");

                // Add user messages to the chat history
                history.AddUserMessage(
                    [
                        new ImageContent(bytes, "image/jpeg"),
                        new TextContent("Analyze the image and determine the traffic congestion level. Also determine if the camera is malfunctioning")
                    ]
                 );

                // Get the chat message content from the chat completion service
                var response = await chatCompletionService.GetChatMessageContentAsync(
                    chatHistory: history,
                    executionSettings: executionSettings
                );
               
                CameraResult result = JsonSerializer.Deserialize<CameraResult>(response.Content, new JsonSerializerOptions
                {
                    Converters = { new JsonStringEnumConverter() }
                });


                // Display the results with appropriate console colors
                Console.ForegroundColor = result.IsBroken ? ConsoleColor.Red : ConsoleColor.Green;
                Console.WriteLine($"IsBroken: {result.IsBroken}");
                Console.WriteLine($"TrafficCongestionLevel: {result.TrafficCongestionLevel}");
                Console.WriteLine($"Analysis: {result.Analysis}");
                Console.ResetColor();
                Console.WriteLine(new string('-', 40));

            }
        }
    }





    public class CameraResult
    {
        public bool IsBroken { get; set; }
        public TrafficCongestionLevel TrafficCongestionLevel { get; set; }
        public string Analysis { get; set; }

    }

    public enum TrafficCongestionLevel
    {
        Light,
        Moderate,
        Heavy,
        Unknown
    }

}