using System;
using System.Threading.Tasks;
using Google.GenAI;
using Google.GenAI.Types;
using MimeKit;

namespace FightKeepLLMGenerator.Services
{   


    public class GoogleAIService
    {
        private Client _googleClient;

        public GoogleAIService()
        {
            //Not my ideal fix, but I can't find good documentation anywhere on how to set the environment variable for the 
            //API key, there's even a blogger who faced similar issues: https://jesperreiche.com/google-gemini-ai-dotnet/
            //Update: I think after reading this: https://learn.microsoft.com/en-us/dotnet/api/system.environment.getenvironmentvariable?view=net-10.0
            //that it's actually looking at Windows machine environment variables, so I'm just going to leave it like this and delete it after the op.
            System.Environment.SetEnvironmentVariable("GOOGLE_API_KEY", "AIzaSyAyTDaKAvx-BNxLk5lKueEpeDkuiv47cVg");
            
            _googleClient = new Client();
        }

        public void Deconstruct(out Client googleClient)
        {
            //removing this from my Windows Env Variables
            System.Environment.SetEnvironmentVariable("GOOGLE_API_KEY", null);
          
            googleClient = _googleClient;
        }

        public async Task<string> scanWithGemini(String fileUri)
        {
             //todo: file path here for previous function
            var client = new Client();

            var contentList =  new Content();
            List<Part> parts = new List<Part>();
            parts.Add(new Part { FileData = new FileData { FileUri = fileUri, MimeType = "text/csv" } });
            parts.Add(new Part { Text = "Scan this data of losses in the game Guilty Gear Strive version 2.0 and please recommend ways i can improve." });
            contentList.Parts = parts;

             var response = await client.Models.GenerateContentAsync(
                model: "gemini-2.5-flash",
                contents: contentList
            );

            return response.Candidates[0].Content.Parts[0].Text;

        }
        public async Task<String> uploadCSVFile(String filePath)
        {      
            var uploaded_file = await _googleClient.Files.UploadAsync(filePath, new UploadFileConfig { MimeType = "text/csv" });

            return uploaded_file.Uri; 
        }
    }
}
