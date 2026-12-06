using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Course_Management_System.Hubs
{
    [Authorize]
    public class TaskHub : Hub
    {
    }
}
