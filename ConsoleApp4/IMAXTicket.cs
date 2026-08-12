using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
   
   
public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(int ticketId, string movieName, decimal price, bool is3D)
            : base(ticketId, movieName, price)
        {
            Is3D = is3D;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine("IMAX 3D: " + (Is3D ? "Yes" : "No"));
        }
    }


}
