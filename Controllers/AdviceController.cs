using Amazon.DynamoDBv2;
using Amazon.Runtime;
using Microsoft.AspNetCore.Mvc;
using FightKeepLLMGenerator.Services;
using FightKeepLLMGenerator.Models;
using FightKeepLLMGenerator.Util;
using System.Runtime.CompilerServices;

namespace FightKeepLLMGenerator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdviceController : ControllerBase
{


    [HttpGet]
    public async Task<ActionResult<String>> GetAdvice()
    {

        DynamoDBService dynamoDBService = new DynamoDBService(GetAWSCredentials());
        var entries = dynamoDBService.GetEntriesAsync<FightResult>("fightKeeperDB").Result;

        var filePath = FileUtil.ListToCsv(entries);
        
        GoogleAIService GoogleAIService = new GoogleAIService();
        var result = await GoogleAIService.uploadCSVFile(filePath);
        var response = await GoogleAIService.scanWithGemini(result);

        return Ok( response);
    }

    public AmazonDynamoDBClient GetAWSCredentials()
    {
        //hard coding for this silly little project.
        //Removing the actual values for github storage 
        var credentials = new BasicAWSCredentials("", "");

        // Define configuration (Region)
        var config = new AmazonDynamoDBConfig
        {
            RegionEndpoint = Amazon.RegionEndpoint.USEast1
        };

        // Initialize client
        return new AmazonDynamoDBClient(credentials, config);
    }
}