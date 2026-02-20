# Message Broker

A pub/sub (publish-subscribe) message broker system built with ASP.NET Core and SQLite. It allows topics to be created, messages to be published, subscriptions to be managed, and subscribers to poll for messages.

## Overview

This project demonstrates a simple message broker implementation with two main components:

- **MessageBroker (Web API)**: A REST API that manages topics, subscriptions, and messages
- **Subscriber (Console App)**: A test consumer application that polls messages from the broker

## Architecture

The system follows a topic-based publish-subscribe pattern:

1. **Producers** publish messages to topics via the Web API
2. The broker stores messages for each subscription to the topic
3. **Consumers** poll for new messages and acknowledge receipt
4. Acknowledged messages are marked as sent

## Project Structure

```
message-broker/
├── src/
│   └── MessageBroker/          # Web API Project
│       ├── Models/             # Domain models
│       ├── Dtos/               # Data transfer objects
│       ├── Data/               # Database context
│       ├── Migrations/         # Entity Framework migrations
│       ├── Program.cs          # API endpoints
│       └── appsettings.json    # Configuration
└── tests/
    └── Subscriber/             # Console App (Test Consumer)
        ├── Program.cs          # Polling consumer logic
        ├── Dtos/               # Consumer DTOs
        └── appsettings.json    # Configuration
```

## Models

### Topic
Represents a message topic.
```csharp
public class Topic 
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

### Subscription
A subscription to a topic.
```csharp
public class Subscription
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int TopicId { get; set; }
}
```

### Message
A message published to a subscription.
```csharp
public class Message
{
    public int Id { get; set; }
    public string? TopicMessage { get; set; }
    public int SubscriptionId { get; set; }
    public DateTime ExpiresAfter { get; set; }
    public string MessageStatus { get; set; }  // New, Requested, Sent
}
```

### Status
Message status constants:
- `New` - Message just published
- `Requested` - Consumer has requested the message
- `Sent` - Consumer has acknowledged the message

## API Endpoints

### Topics

**Create Topic**
```
POST /api/topics
Content-Type: application/json

{
  "name": "OrderTopic"
}
```

**Get All Topics**
```
GET /api/topics
```

### Messages

**Publish Message to Topic**
```
POST /api/topics/{id}/messages
Content-Type: application/json

{
  "topicMessage": "Order #123 created",
  "expiresAfter": "2026-02-21T14:00:00Z",
  "messageStatus": "New"
}
```

**Poll Messages for Subscription**
```
GET /api/subscriptions/{id}/messages
```

Returns list of new messages with status "Requested".

**Acknowledge Messages**
```
POST /api/subscriptions/{id}/messages
Content-Type: application/json

[1, 2, 3]  // Array of message IDs to acknowledge
```

### Subscriptions

**Subscribe to Topic**
```
POST /api/topics/{id}/subscriptions
Content-Type: application/json

{
  "name": "OrderProcessor"
}
```

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- SQLite (included with .NET)

### Setup and Run

1. **Build the solution**
   ```powershell
   dotnet build
   ```

2. **Apply database migrations**
   ```powershell
   cd src/MessageBroker
   dotnet ef database update
   ```

3. **Run the Web API**
   ```powershell
   cd src/MessageBroker
   dotnet run
   ```
   The API will be available at `https://localhost:5007`

4. **Run the Subscriber (in a new terminal)**
   ```powershell
   cd tests/Subscriber
   dotnet run
   ```
   The subscriber will start listening for messages every 2 seconds on subscription ID 5.

## Usage Example

1. Create a topic:
   ```
   POST /api/topics
   { "name": "Orders" }
   ```

2. Subscribe to the topic:
   ```
   POST /api/topics/1/subscriptions
   { "name": "OrderProcessor" }
   ```

3. Publish a message:
   ```
   POST /api/topics/1/messages
   { "topicMessage": "Order created" }
   ```

4. The subscriber will receive and acknowledge the message automatically.

## Database

The application uses SQLite for persistence. The database file is created automatically when the application runs.

### Migrations

- **Initial**: Creates Topic, Subscription, and Message tables
- **EditMessageStatus**: Adds MessageStatus field to Message table

Apply migrations:
```powershell
dotnet ef database update
```

## Future Enhancements

- [ ] Message filtering and routing
- [ ] Dead letter queue for unprocessed messages
- [ ] Message retention policies
- [ ] WebSocket support for real-time updates
- [ ] Authentication and authorization
- [ ] Metrics and monitoring
- [ ] Distributed deployment support

## License

MIT
