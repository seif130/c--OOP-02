using c__oop;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c__oop02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part01

            #region Q1

            //    puplic class bankAccount
            //{

            //    public string owner;
            //    public double balance;

            //    public void withdraw(double amount)
            //    {
            //        balance -= amount;
            //    }   
            //}

            //the problems in the above code are:

            //- the fields owner and balance should be private to encapsulate the data and prevent direct access from outside the class.
            //I fixed the problems by changing the class name to BankAccount and making the fields private.
            //Exposing the data directly as public is considered a bad practice in object-oriented programming because it violates the principle of encapsulation.
            //Encapsulation is the concept of hiding the internal state and behavior of an object and only exposing a controlled interface to interact with it.
            //By making the fields public, we allow external code to modify the state of the object directly,
            //which can lead to unintended consequences and make it harder to maintain and debug the code. It also makes it difficult to enforce any constraints or validation on the data,
            //as there is no control over how it is accessed or modified.

            // the fixed code:
            //public class BankAccount
            //{
            //    private string owner;
            //    private double balance;


            //    public string GetOwner()
            //    {
            //         return owner;
            //       
            //
            //    }
            //    public string void SetOwner()
            //    {
            //      
            //         owner += value; 
            //
            //    }


            //    public double GetBalance()
            //    {
            //        return balance; 
            //      
            //    }

            //    public void Withdraw(double amount)
            //    {
            //        balance -= amount;
            //    }
            //}

            //In the fixed code, the fields owner and balance are made private, and public getter and setter methods are provided to access and modify these fields.
            // we can control how the data is accessed and modified, ensuring that any necessary validation or constraints can be enforced within the setter methods.
            //This approach promotes better encapsulation and helps maintain the integrity of the object's state.
            // encapsulation is important in object-oriented programming because it helps to protect the internal state of an object, promotes modularity and maintainability,
            // and allows for better control over how data is accessed and modified.


            #endregion

            #region Q2


            // A field is a variable declared directly inside a class, Stores data, Usually private ,No built-in control over how it's accessed ,Simple memory storage

            // private int _age;   // field


            //property :
            //  A property provides controlled access to a field , Uses get and / or set ,Can contain validation or logic ,Looks like a variable from outside the class ,Encourages encapsulation

            //   public int Age     // property
            //   {
            //   get { return age; }
            //   set { age = value; }
            // }

            // yes can contain logic

            //  public int Age
            // {
            //     get { return age; }
            //    set
            //   {
            //    if (value < 0)
            //          throw new ArgumentException("Age cannot be negative");

            //      age = value;
            // }
            //  }


            //public double num1 { get; set; }
            //public double num2 { get; set; }

            //// Read-only  property
            //public double calc
            //{
            //    get { return num1 * num2; }
            //}



            #endregion

            #region Q3

            // An indexer allows an object to be accessed like an array using []
            // Act like a collection (array, list, Provide clean syntax using [],
            // Encapsulate internal storage, Add validation logic when accessing elements
            // To make the indexer safer,
            // we can add validation logic to check if the index is within the valid range before allowing access to the element.


            //Yes , By position (int index),   By name(string key)

            //    private string[] items = new string[10];
            //    private Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            //    // Indexer by position
            //    public string this[int index]
            //    {
            //        get
            //        {
            //            if (index < 0 || index >= items.Length)
            //                throw new IndexOutOfRangeException("Index out of range");
            //            return items[index];
            //        }
            //        set
            //        {
            //            if (index < 0 || index >= items.Length)
            //                throw new IndexOutOfRangeException("Index out of range");
            //            items[index] = value;
            //        }
            //    }
            //    // Indexer by name
            //    public string this[string key]
            //    {
            //        get
            //        {
            //  
            //              if (!keyValuePairs.ContainsKey(key))
            //                throw new KeyNotFoundException("Key not found");
            //            return keyValuePairs[key];
            //        }
            //        set
            //        {
            //            keyValuePairs[key] = value;
            //        }
            //    }
            //}


            #endregion

            #region Q4

            // Static members belong to the class itself rather than any specific instance, and they can be accessed without creating an object of the class.
            // Instance members, on the other hand, belong to individual objects and require an instance of the class to be accessed.
            // Static members are shared across all instances of the class, while instance members have separate values for each object. Static members are often used for utility functions or to maintain state that is common to all instances,
            // whereas instance members are used to represent the unique state and behavior of each object.

            // Yes, but it is not recommended as it can lead to confusion and is considered a bad practice.
            // Static members should be accessed directly through the class name to clearly indicate that they belong to the class rather than any specific instance.
            #endregion

            #endregion



            #region Part02

            //Console.WriteLine("welcome to the cinema");

            //Console.Write("please enter the movie name: ");
            //string movieName = Console.ReadLine();

            //Console.WriteLine("select ticket type 0 standard  1 vip  2 imax ");
            //Console.Write("choice 0-2: ");
            //int typeInput = int.Parse(Console.ReadLine());
            //TicketType type = (TicketType)typeInput;

            //Console.WriteLine("enter seat row a, b , c : ");
            //char seatRow = char.Parse(Console.ReadLine().ToUpper());

            //Console.WriteLine("enter seat number : ");
            //int seatNumber = int.Parse(Console.ReadLine());

            //SeatLocation seat = new SeatLocation
            //{
            //    Row = seatRow,
            //    Number = seatNumber
            //};

            //Console.Write("enter ticket price : ");
            //double price = double.Parse(Console.ReadLine());

            //Ticket userTicket = new Ticket
            //{
            //    MovieName = movieName,
            //    Type = type,
            //    Seat = seat,
            //    Price = price
            //};

            //Console.Write("enter discount amount : ");
            //double discount = double.Parse(Console.ReadLine());

            //userTicket.ApplyDiscount(discount);

            //userTicket.PrintTicket();

            //double totalWithTax = userTicket.CalcTotal(14);

            //Console.WriteLine($"total price with tax: {totalWithTax}");
            //Console.WriteLine($"total price with discount: {totalWithTax - userTicket.Discount}");

            //Console.WriteLine("thank you for using our cinema");

            #endregion
        }
    }
}
