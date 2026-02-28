using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c__oop
{
   internal class Ticket
{

        private static int ticketCount = 0;
    public string MovieName { get; set; }
    public TicketType Type { get; set; }
    public SeatLocation Seat { get; set; }

    private double price;
    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
                price = 0;
            else
                price = value;
        }
    }

    public double Discount { get; private set; }

    public void ApplyDiscount(double discount)
    {
        if (discount > 0)
            Discount = discount;
    }

    public double CalcTotal(double taxPercent)
    {
        double taxAmount = Price * taxPercent / 100;
        return Price + taxAmount;
    }

    public void PrintTicket()
    {
        Console.WriteLine("----- Ticket Info -----");
        Console.WriteLine($"Movie: {MovieName}");
        Console.WriteLine($"Type: {Type}");
        Console.WriteLine($"Seat: {Seat}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"Discount: {Discount}");
    }
}

}