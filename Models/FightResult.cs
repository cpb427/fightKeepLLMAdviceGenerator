using System.Text.Json;
using Amazon.DynamoDBv2.DataModel;


namespace FightKeepLLMGenerator.Models;

[DynamoDBTable("Reply")]
public class FightResult
{
    [DynamoDBHashKey]
    [DynamoDBProperty("fkdb1")]
    public required string fkdb1 { get; set; }

    [DynamoDBProperty("fighter1")]
    public required String fighter1 { get; set; }

    [DynamoDBProperty("fighter2")]
    public required String fighter2 { get; set; }
    
    [DynamoDBProperty("secondReasonForLoss")]
    public required String secondReasonForLoss { get; set; }

    [DynamoDBProperty("fightTime")]
    public required String fightTime { get; set; }

    [DynamoDBProperty("howBadWasIt")]
    public required String howBadWasIt { get; set; }

    [DynamoDBProperty("comment")]
    public required String comment { get; set; }

    [DynamoDBProperty("reasonForLoss")]
    public required String reasonForLoss { get; set; }

    public static FightResult FromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("JSON payload cannot be null or whitespace.", nameof(json));
        }

        var result = JsonSerializer.Deserialize<FightResult>(json);
        return result ?? throw new JsonException("Failed to deserialize FightResult from JSON.");
    }
}