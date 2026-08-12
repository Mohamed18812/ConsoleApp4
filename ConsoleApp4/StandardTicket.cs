using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    
    
public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(int ticketId, string movieName, decimal price, string seatNumber)
            : base(ticketId, movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine("Seat: " + SeatNumber);
        }
    }


}
