using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel;
using SK_Dev_Native_Plugins.Plugins;
using Microsoft.SemanticKernel.Plugins.OpenApi;

namespace SK_Dev_Native_Plugins
{
    internal class program
    {
        static async Task Main(string[] args)
        {

            var gt = "";
            var modelId = "gpt-4.1";
            var endpoint = "https://models.inference.ai.azure.com";


            var builder = Kernel.CreateBuilder();
            builder.Plugins.AddFromType<GetDateTime>();
            builder.Plugins.AddFromType<GetGeoCoordinates>();
            builder.Plugins.AddFromType<PersonalInfo>();


            var kernel = builder.AddAzureOpenAIChatCompletion(
                                          deploymentName: modelId,
                                          endpoint: endpoint,
                                          apiKey: gt)
                                  .Build();


            //create a chat history
            var history = new ChatHistory();

            var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

            /*What Does AllowParallelCalls = true Mean?It allows the AI to call multiple functions at the same time in a single response, instead of calling them one by one.*/
            var openAIPromptExecutionSettings = new OpenAIPromptExecutionSettings
            {
                ChatSystemPrompt = "You are a friendly AI Assistant that answers in a friendly manner.",
                Temperature = 0.1,
                MaxTokens = 200,
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(options: new FunctionChoiceBehaviorOptions{AllowParallelCalls=true})
            };
            // Create a chat history truncation reducer
            var reducer = new ChatHistoryTruncationReducer(targetCount: 10); //In summary: targetCount: 10 means "only keep the last 10 messages in the conversation history" 
                                                                             // var reducer = new ChatHistorySummarizationReducer(chatCompletionService, 2, 2);



            while (true)
            {
                // Get input from user
                Console.Write("\nEnter your prompt: ");
                var prompt = Console.ReadLine();
                if (string.IsNullOrEmpty(prompt)) break;

                history.AddUserMessage(prompt);

                var response = await chatCompletionService.GetChatMessageContentAsync(history, openAIPromptExecutionSettings, kernel);

                var usage = (response.InnerContent as OpenAI.Chat.ChatCompletion)?.Usage ?? default;

                //add response to chat history
                history.Add(response);

                Console.WriteLine(response.Content);
                Console.WriteLine($"\n\t Input Token : {usage?.InputTokenCount}");
                Console.WriteLine($"\n\t Output Token : {usage?.OutputTokenCount}");
                Console.WriteLine($"\n\t Total Token : {usage?.TotalTokenCount}");

                // Reduce chat history if necessary
                var reduceMessages = await reducer.ReduceAsync(history);
                if (reduceMessages is not null)
                    history = new(reduceMessages);
            }





            //////Not Work... NOt GGood For Somethins becaus eopwnapi speciifcations..//Can exist authentciation problem..,vpn extensions
            ////var kernelOpenAPIPlugin = await kernel.ImportPluginFromOpenApiAsync(
            ////                                           pluginName: "petstore",
            ////                                           uri: new Uri("https://petstore3.swagger.io/api/v3/openapi.json")
            ////                                       );

        }
    }
   
}
