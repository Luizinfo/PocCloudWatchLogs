using Amazon;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using PocCloudWatchLogs;

await Start();

static async Task Start()
{
    var acess_key = "Alterar";
    var acess_secret = "Alterar";
    var cloudWatchClient = new AmazonCloudWatchLogsClient(new Amazon.Runtime.BasicAWSCredentials(acess_key, acess_secret),
    RegionEndpoint.GetBySystemName("us-east-1"));

    var logGroup = $"/aws/application/sav/development/OrcamentoTradeIn.Api";
    var logService = new LogService(cloudWatchClient);

    var filterAll = ""; //all
    var filterErro = "ERROR";
    var filterString = "Starting host";

    var logs = await logService.GetFilteredLogsAsync(logGroup, filterString, DateTime.UtcNow.AddDays(-2), DateTime.UtcNow);
    foreach (var log in logs.OrderBy(log => log.Timestamp))
    {
        Console.WriteLine($"[{log.Timestamp}] {log.Message}");
    }
}