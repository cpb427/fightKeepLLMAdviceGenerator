using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using FightKeepLLMGenerator.Models;

namespace FightKeepLLMGenerator.Services;

public class DynamoDBService
{
    private readonly IAmazonDynamoDB _dynamoDbClient;

    public DynamoDBService(IAmazonDynamoDB dynamoDbClient)
    {
        _dynamoDbClient = dynamoDbClient ?? throw new ArgumentNullException(nameof(dynamoDbClient));
    }

    /// <summary>
    /// Retrieves a list of entries from a DynamoDB table.
    /// </summary>
    /// <typeparam name="T">The type of entries to retrieve.</typeparam>
    /// <param name="tableName">The name of the DynamoDB table.</param>
    /// <returns>A list of entries from the table.</returns>
    public async Task<List<FightResult>> GetEntriesAsync<T>(string tableName) where T : class
    {
        var table = Table.LoadTable(_dynamoDbClient, tableName);
        var scanOp = table.Scan(new ScanOperationConfig());
        var entries = new List<FightResult>();

        do
        {
            var documentSet = await scanOp.GetNextSetAsync();
            foreach (var document in documentSet)
            {     
                entries.Add(FightResult.FromJson(document.ToJson()));
            }
        } while (!scanOp.IsDone);

        return entries;
    }

    /// <summary>
    /// Retrieves a list of entries from a DynamoDB table with a filter condition.
    /// </summary>
    /// <typeparam name="T">The type of entries to retrieve.</typeparam>
    /// <param name="tableName">The name of the DynamoDB table.</param>
    /// <param name="filterExpression">The filter expression to apply.</param>
    /// <returns>A list of filtered entries from the table.</returns>
    // public async Task<List<T>> GetEntriesAsync<T>(string tableName, string filterExpression) where T : class
    // {
    //     var table = Table.LoadTable(_dynamoDbClient, tableName);
    //     var scanOp = table.Scan(new ScanOperationConfig { FilterExpression = filterExpression });
    //     var entries = new List<T>();

    //     do
    //     {
    //         var documentSet = await scanOp.GetNextSetAsync();
    //         foreach (var document in documentSet)
    //         {
    //             var entry = document.FromJson();
    //             entries.Add(entry.ToObject<T>());
    //         }
    //     } while (!scanOp.IsDone);

    //     return entries;
    // }
}

