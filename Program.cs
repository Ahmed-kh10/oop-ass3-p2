using System;

#region Ticket Base Class
public class Ticket
{
    private static int _counter = 0;

    public string MovieName { get; set; }

    private decimal _price;
    public decimal Price
    {
        get => _price;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Price must be greater than 0.");
            _price = value;
        }
    }

    public int TicketId { get; }

    public Ticket(string movieName, decimal price)
    {
        MovieName = movieName;
        Price = price;
        TicketId = ++_counter;
    }

    public decimal PriceAfterTax => Price * 1.14m;

    public override string ToString()
    {
        return $"Ticket ID: {TicketId}, Movie: {MovieName}, Price After Tax: {PriceAfterTax}";
    }

    public static int GetTotalTickets()
    {
        return _counter;
    }
}
#endregion

#region Standard Ticket
public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        SeatNumber = seatNumber;
    }

    public override string ToString()
    {
        return base.ToString() + $", Seat Number: {SeatNumber}";
    }
}
#endregion

#region VIP Ticket
public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50m;

    public VIPTicket(string movieName, decimal price, bool loungeAccess)
        : base(movieName, price + 50m)
    {
        LoungeAccess = loungeAccess;
    }

    public override string ToString()
    {
        return base.ToString() +
               $", Lounge Access: {LoungeAccess}, Service Fee: {ServiceFee}";
    }
}
#endregion

#region IMAX Ticket
public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, is3D ? price + 30m : price)
    {
        Is3D = is3D;
    }

    public override string ToString()
    {
        return base.ToString() +
               $", 3D: {Is3D}";
    }
}
#endregion

#region Projector (Composition)
public class Projector
{
    public void Start()
    {
        Console.WriteLine("Projector started.");
    }

    public void Stop()
    {
        Console.WriteLine("Projector stopped.");
    }
}
#endregion

#region Cinema
public class Cinema
{
    public string CinemaName { get; set; }

    private Projector _projector;
    private Ticket[] _tickets = new Ticket[20];

    public Cinema(string name)
    {
        CinemaName = name;
        _projector = new Projector(); // Composition
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < _tickets.Length; i++)
        {
            if (_tickets[i] == null)
            {
                _tickets[i] = t;
                return;
            }
        }

        Console.WriteLine("Cinema is full!");
    }

    public void PrintAllTickets()
    {
        foreach (var ticket in _tickets)
        {
            if (ticket != null)
                Console.WriteLine(ticket);
        }
    }

    public void OpenCinema()
    {
        Console.WriteLine($"Cinema {CinemaName} is now open.");
        _projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine($"Cinema {CinemaName} is now closed.");
        _projector.Stop();
    }
}
#endregion

#region Main
class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("IMAX Egypt");

        cinema.OpenCinema();

        Ticket t1 = new StandardTicket("Inception", 100m, "A5");
        Ticket t2 = new VIPTicket("Avatar", 200m, true);
        Ticket t3 = new IMAXTicket("Interstellar", 150m, true);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        cinema.CloseCinema();

        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
    }
}
#endregion