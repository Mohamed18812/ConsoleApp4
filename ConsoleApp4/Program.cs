namespace ConsoleApp4;


class Program
{
    static void Main(string[] args)
    {
        Cinema cinema = new Cinema();

        cinema.Open();

        StandardTicket standardTicket =
            new StandardTicket(1, "Inception", 150, "A-5");

        VIPTicket vipTicket =
            new VIPTicket(2, "Avengers", 200, true, 50);

        IMAXTicket imaxTicket =
            new IMAXTicket(3, "Dune", 180, false);

        Console.WriteLine();
        Console.WriteLine("========== SetPrice Test ==========");

        standardTicket.SetPrice(150);
        Console.WriteLine("Setting price directly: " + standardTicket.Price);

        standardTicket.SetPrice(100, 1.5m);
        Console.WriteLine("Setting price with multiplier: 100 x 1.5 = "
            + standardTicket.Price);

        cinema.AddTicket(standardTicket);
        cinema.AddTicket(vipTicket);
        cinema.AddTicket(imaxTicket);

        cinema.PrintAllTickets();

        Cinema.ProcessTicket(vipTicket);

        cinema.Close();
    }
}

