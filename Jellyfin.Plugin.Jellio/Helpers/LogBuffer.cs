using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.Jellio.Helpers;

public static partial class LogBuffer
{
    private const int _maxLogs = 500;
    private static readonly ConcurrentQueue<LogEntry> _logs = new();

    public static void AddLog(string message, LogLevel level = LogLevel.Info)
    {
        var entry = new LogEntry
        {
            Timestamp = DateTime.UtcNow,
            Message = RedactSecrets(message),
            Level = level
        };

        _logs.Enqueue(entry);

        // Keep only the most recent logs
        while (_logs.Count > _maxLogs)
        {
            _logs.TryDequeue(out _);
        }
    }

    /// <summary>
    /// Hides the value of an <c>ApiKey</c> or <c>api_key</c> query parameter. The log page shows these messages, and a stream URL carries the user's access token.
    /// </summary>
    /// <param name="message">The log message.</param>
    /// <returns>The message with the token values replaced by <c>***</c>.</returns>
    public static string RedactSecrets(string message) => AccessTokenParameter().Replace(message, "$1***");

    [GeneratedRegex("""((?:ApiKey|api_key)=)[^&\s"']+""", RegexOptions.IgnoreCase)]
    private static partial Regex AccessTokenParameter();

    public static List<LogEntry> GetLogs(int? limit = null)
    {
        var logs = _logs.ToList();
        if (limit.HasValue && limit.Value > 0)
        {
            logs = logs.TakeLast(limit.Value).ToList();
        }

        return logs;
    }

    public static void Clear()
    {
        while (_logs.TryDequeue(out _)) { }
    }
}
