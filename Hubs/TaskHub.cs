using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Course_Management_System.Hubs
{

    // SignalR hub for real-time communication with clients regarding task updates.

    [Authorize]
    public class TaskHub : Hub
    {
        // Hub methods are invoked from TaskViewController after CRUD operations
    }
}
