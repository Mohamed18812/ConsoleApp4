using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
   
public class Ticket
    {
        public int TicketId { get; set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAfterTax { get; set; }

        public Ticket(int ticketId, string movieName, decimal price)
        {
            TicketId = ticketId;
            MovieName = movieName;
            SetPrice(price);
        }

        public virtual void PrintTicket()
        {
            Console.WriteLine("Ticket #" + TicketId + " | " + MovieName +
                " | Price: " + Price + " EGP | After Tax: " + PriceAfterTax + " EGP");
        }

        public void SetPrice(decimal price)
        {
            Price = price;
            PriceAfterTax = Price * 1.14m;
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
            PriceAfterTax = Price * 1.14m;
        }
    }


}
