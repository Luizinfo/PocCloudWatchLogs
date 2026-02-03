using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;

namespace PocCloudWatchLogs;
// Class responsável por consultar logs no cloudwatch da aws baseado em filtros, utilizando o aws-sdk-net
public class LogService
{
    private readonly IAmazonCloudWatchLogs _cloudWatchLogs;

    public LogService(IAmazonCloudWatchLogs cloudWatchLogs)
    {
        _cloudWatchLogs = cloudWatchLogs;
    }

    public async Task<List<FilteredLogEvent>> GetFilteredLogsAsync(string logGroupName, string filterPattern, DateTime startTime, DateTime endTime)
    {
        var request = new FilterLogEventsRequest
        {
            LogGroupName = logGroupName,
            FilterPattern = filterPattern,
            StartTime = new DateTimeOffset(startTime.ToUniversalTime()).ToUnixTimeMilliseconds(),
            EndTime = new DateTimeOffset(endTime.ToUniversalTime()).ToUnixTimeMilliseconds()
        };

        var response = await _cloudWatchLogs.FilterLogEventsAsync(request);
        return response.Events;
    }
}