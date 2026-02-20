using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MessageBroker.Models;



public static class Status
{
    public const string New = "New";
    public const string Requested = "Requested";

    public const string Sent = "Sent";
}