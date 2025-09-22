using Zammad.Client;
using Zammad.Client.Resources;

class Program
{
    static async Task Main(string[] args)
    {
        var account = ZammadAccount.CreateBasicAccount(
    "https://zobiwebsolutions.zammad.com",
    "azaba.daudiya@zobiwebsolutions.com",
    "Azaba@123");


        var ticketClient = account.CreateTicketClient();

       // Create a new ticket
        var createdTicket = await ticketClient.CreateTicketAsync(
            new Ticket
            {
                Title = "TEST1!",
                GroupId = 1,
                CustomerId = 2,
                OwnerId = 1,
            },
            new TicketArticle
            {
                Subject = "Azaba is testing!!",
                Body = "hii azaba is testing !",
                Type = "note",
            });

        Console.WriteLine($"Created Ticket #{createdTicket.Id}: {createdTicket.Title}");
        var fetchedTicket = await ticketClient.GetTicketAsync(createdTicket.Id);

        Console.WriteLine($"Fetched Ticket #{fetchedTicket.Id}: {fetchedTicket.Title}");


        //var ticket = await ticketClient.GetTicketAsync(4);
        //if (ticket != null)
        //{
        //    await ticketClient.DeleteTicketAsync(4);
        //    Console.WriteLine("Ticket Deleted Successfully");
        //}
        //else
        //{
        //    Console.WriteLine("Ticket not found.");
        //}
    }
}