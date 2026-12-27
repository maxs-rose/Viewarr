using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using FastEndpoints;

namespace Viewarr.Persistance.Models;

public record JobRecord : IJobStorageRecord, IJobResultStorage, IHasCommandType
{
    public string CommandJson { get; set; } = default!;
    public string? ResultJson { get; set; }
    public bool IsCancelled { get; set; }
    public int FailureCount { get; set; }

    public string CommandType { get; set; } = default!;
    [NotMapped] public object? Result { get; set; }

    public TResult? GetResult<TResult>()
    {
        return ResultJson is null ? default : JsonSerializer.Deserialize<TResult>(ResultJson);
    }

    public void SetResult<TResult>(TResult result)
    {
        Result = result;
        ResultJson = result is null ? null : JsonSerializer.Serialize(result);
    }

    [Key] public Guid TrackingID { get; set; }

    public string QueueID { get; set; } = default!;
    public DateTime ExecuteAfter { get; set; }
    public DateTime ExpireOn { get; set; }
    public bool IsComplete { get; set; }

    [NotMapped] public object Command { get; set; } = default!;

    public TCommand GetCommand<TCommand>() where TCommand : class, ICommandBase
    {
        return JsonSerializer.Deserialize<TCommand>(CommandJson)
               ?? throw new InvalidOperationException($"Job [{TrackingID}] has no command");
    }

    public void SetCommand<TCommand>(TCommand command) where TCommand : class, ICommandBase
    {
        Command = command;
        CommandJson = JsonSerializer.Serialize(command);
    }
}