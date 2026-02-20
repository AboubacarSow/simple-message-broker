using MessageBroker.Data;
using MessageBroker.Dtos;
using MessageBroker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("default"));
});

var app = builder.Build();

app.UseHttpsRedirection();

// Endpoints
//Create Topic 
app.MapPost("api/topics", async (ApplicationDbContext context , Topic topic) =>
{
    await context.Topics.AddAsync(topic);
    await context.SaveChangesAsync();

    return Results.Created($"api/topics/{topic.Id}",topic);
});

// Retrieve all Topics
app.MapGet("api/topics", async (ApplicationDbContext context) =>
{
    var topics = await context.Topics.AsNoTracking().ToListAsync();
    return Results.Ok(topics);
});

//Publish Message
app.MapPost("api/topics/{id:int}/messages", async (ApplicationDbContext context,
     int id, MessageDto message) =>
{
    // check first if topic exist
    var topicExist = await context.Topics.AnyAsync(t=>t.Id==id);
    if(!topicExist)
        return Results.NotFound($"Topic with ID:{id} not found");
    
    //check if subscription exist for this topic
    var subscriptions = context.Subscriptions.Where(s=>s.TopicId == id);
    if(!subscriptions.Any())
        return Results.NotFound($"There is no subscription for topic with ID:{id}");

    foreach(var sub in subscriptions)
    {
        var message_per_sub = new Message
        {
            TopicMessage = message.TopicMessage,
            SubscriptionId = sub.Id,
            ExpiresAfter = message.ExpiresAfter,
            MessageStatus = message.MessageStatus
        };
        await context.Messages.AddAsync(message_per_sub);
    }
    await context.SaveChangesAsync();
    return Results.Ok("Message has been published");
});
// Subscription to a topic
app.MapPost("api/topics/{id}/subscriptions", async (ApplicationDbContext context, 
[FromRoute]int id,[FromBody] SubscriptionDto subscriptionDto) =>
{
    var topicExist = await context.Topics.AnyAsync(t=>t.Id==id);
    if(!topicExist)
        return Results.NotFound($"Topic with ID:{id} not found");
    var subscription = new Subscription
    {
        Name = subscriptionDto.Name,
        TopicId = id
    };

    await context.Subscriptions.AddAsync(subscription);
    await context.SaveChangesAsync();

    return Results.Created($"api/topics/{id}/subscriptions",subscription);
});
//Poll subscription messages
app.MapGet("api/subscriptions/{id}/messages", async (ApplicationDbContext context, int id) =>
{
    var subExist=await context.Subscriptions.AnyAsync(s=>s.Id==id);
    if (!subExist)
        return Results.NotFound($"Subscripion with ID:{id} not found");

    var messages = await context.Messages
    .Where(m=>m.SubscriptionId==id && m.MessageStatus != Status.Sent)
    .ToListAsync();
    if(messages.Count == 0)
        return Results.Ok($"No new messages for subscription with ID:{id}");
    
    foreach(var msg in messages)
    {
        msg.MessageStatus = Status.Requested;
    }
    await context.SaveChangesAsync();
    return Results.Ok(messages);
});

//Acknowledge message
app.MapPost("api/subscriptions/{id}/messages", async (ApplicationDbContext context, int id, List<int> confIds) =>
{
    var subExist=await context.Subscriptions.AnyAsync(s=>s.Id==id);
    if (!subExist)
        return Results.NotFound($"Subscripion with ID:{id} not found");
    
    if(confIds.Count <=0)
        return Results.BadRequest();
    
    var count = 0;
    foreach (int i in confIds)
    {
        var msg = await context.Messages
                .FirstOrDefaultAsync(m=>m.SubscriptionId ==id && confIds.Contains(m.Id));
        if(msg is not null)
        {
            msg.MessageStatus = Status.Sent;
            count ++;
        }
    }
    await context.SaveChangesAsync();

    return Results.Ok($"Acknowledged {count}/{confIds.Count} messages");
});

app.Run();


