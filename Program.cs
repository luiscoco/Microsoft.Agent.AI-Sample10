// Program.cs
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace StructuredOutputAgent
{
    // 1) Desired structured output
    public class PersonInfo
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("age")]
        public int? Age { get; set; }

        [JsonPropertyName("occupation")]
        public string? Occupation { get; set; }
    }

    internal class Program
    {
        private static async Task Main()
        {
            try
            {
                // 2) Build a JSON schema from the C# type
                JsonElement schema = AIJsonUtilities.CreateJsonSchema(typeof(PersonInfo));

                // 3) Choose structured response format (JSON conforming to the schema)
                ChatOptions chatOptions = new()
                {
                    ResponseFormat = ChatResponseFormatJson.ForJsonSchema(
                        schema: schema,
                        schemaName: "PersonInfo",
                        schemaDescription: "Information about a person including their name, age, and occupation")
                };

                // 4) Create the agent with those options
                AIAgent agent = new AzureOpenAIClient(
                        new Uri("https://myaiserviceluiscoco.openai.azure.com"),
                        new AzureCliCredential())
                    .GetChatClient("gpt-4o-mini")
                    .CreateAIAgent(new ChatClientAgentOptions
                    {
                        Name = "HelpfulAssistant",
                        Instructions = "You are a helpful assistant.",
                        ChatOptions = chatOptions
                    });

                // 5) Run the agent with plain text; it will return structured JSON
                AgentRunResponse response =
                    await agent.RunAsync("Please provide information about John Smith, who is a 35-year-old software engineer.");

                // 6) Deserialize into our strongly-typed C# class
                PersonInfo? personInfo = response.Deserialize<PersonInfo>(JsonSerializerOptions.Web);

                // 7) Use the structured result
                Console.WriteLine($"Name: {personInfo?.Name}");
                Console.WriteLine($"Age: {personInfo?.Age}");
                Console.WriteLine($"Occupation: {personInfo?.Occupation}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n!!! Error:");
                Console.WriteLine(ex);
            }

            Console.WriteLine("\nDone. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
