namespace Subscriber.Dtos;

public record MessageReadDto(int Id,
    string TopicMessage,
    DateTime ExpiresAfter,
    string MessageStatus);

