using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    
    
public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }

        public VIPTicket(int ticketId, string movieName, decimal price,
            bool loungeAccess, decimal serviceFee)
            : base(ticketId, movieName, price)
        {
            LoungeAccess = loungeAccess;
            ServiceFee = serviceFee;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine("Lounge: " + (LoungeAccess ? "Yes" : "No") +
                " | Service Fee: " + ServiceFee + " EGP");
        }
    }


}
