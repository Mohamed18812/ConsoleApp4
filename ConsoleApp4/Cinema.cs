using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
   
    
public class Cinema
    {
        private Ticket[] tickets = new Ticket[10];
        private int ticketCount = 0;

        public void Open()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            Console.WriteLine("Projector started.");
        }

        public void AddTicket(Ticket ticket)
        {
            tickets[ticketCount] = ticket;
            ticketCount++;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine();
            Console.WriteLine("========== All Tickets ==========");

            for (int i = 0; i < ticketCount; i++)
            {
                tickets[i].PrintTicket();
            }
        }

        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine();
            Console.WriteLine("========== Process Single Ticket ==========");
            t.PrintTicket();
        }

        public void Close()
        {
            Console.WriteLine();
            Console.WriteLine("========== Cinema Closed ==========");
            Console.WriteLine("Projector stopped.");
        }
    }


}
