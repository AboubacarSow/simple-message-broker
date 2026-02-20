using System.ComponentModel.DataAnnotations;
using MessageBroker.Models;

namespace MessageBroker.Dtos;

public record MessageDto([Required]string TopicMessage)
{
    [Required]
    public DateTime ExpiresAfter {get;init;} = DateTime.UtcNow.AddDays(1);
    [Required]
    public string MessageStatus {get;init;} = Status.New;
}

public record SubscriptionDto([Required]string Name);
