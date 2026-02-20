using System.Net.Http.Json;
using Subscriber.Dtos;

Console.WriteLine("Pres ESC to stop");
do
{
    HttpClient client = new();
    Console.WriteLine("Listining ...");
    while (!Console.KeyAvailable)
    {
        var ackIds = await GetMessagesAsync(client,5);

        Thread.Sleep(2000);
        if(ackIds.Count > 0)
        {
            await AckMessages(client,5,ackIds);
        }
    }
}while(Console.ReadKey(true).Key != ConsoleKey.Escape);




static async Task<List<int>> GetMessagesAsync(HttpClient httpClient, int id)
{
    var ackIds = new List<int>();
    var messages = new List<MessageReadDto>();

    try
    {
        messages  = await httpClient.GetFromJsonAsync<List<MessageReadDto>>($"http://localhost:5007/api/subscriptions/{id}/messages");
    }
    catch
    {
        return ackIds;
    }

    foreach(var msg in messages!)
    {
        Console.ForegroundColor= ConsoleColor.Blue;
        Console.WriteLine($">> {msg.Id} - {msg.TopicMessage} - {msg.MessageStatus} ");
        ackIds.Add(msg.Id);
        Console.ResetColor();
    }
    ackIds.ForEach(i => Console.Write(i + " "));
    return ackIds;
}

static async Task AckMessages(HttpClient httpClient,int id, List<int> ackIds)
{
    var response = await httpClient.PostAsJsonAsync($"http://localhost:5007/api/subscriptions/{id}/messages", ackIds);

    var message = await response.Content.ReadAsStringAsync();

    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine(message);
    Console.ResetColor();
}


