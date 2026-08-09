using System.Text;
using CSharp.Activity.Collections;
using CSharp.Activity.CoreUtilities;

namespace Activity8.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomerInfoCollection customers = new CustomerInfoCollection();

            CustomerInfo c1 = new CustomerInfo(1, "John", "Riga", "john@gmail.com");
            CustomerInfo c2 = new CustomerInfo(2, "Anna", "Jelgava", "anna@gmail.com");
            CustomerInfo c3 = new CustomerInfo(3, "Peter", "Liepaja", "peter@gmail.com");
            CustomerInfo c4 = new CustomerInfo(4, "Maria", "Daugavpils", "maria@gmail.com");

            StringBuilder output = new StringBuilder();

            output.AppendLine("Adding the first customer to the collection. Result: "
                + customers.Add(c1));

            output.AppendLine("Adding the second customer to the collection. Result: "
                + customers.Add(c2));

            output.AppendLine("Adding the third customer to the collection. Result: "
                + customers.Add(c3));

            output.AppendLine("Checking whether the first customer is already in the collection. Result: "
                + customers.Contains(c1));

            output.AppendLine("Finding the position of the second customer in the collection. Result: "
                + customers.IndexOf(c2));

            customers.Insert(1, c4);

            output.AppendLine("Inserting the fourth customer at index 1. Customer at this position: "
                + customers[1].Name);

            customers.Remove(c2);

            output.AppendLine("Removing the second customer from the collection. Checking if it still exists: "
                + customers.Contains(c2));

            output.AppendLine("Getting the customer stored at index 0. Customer name: "
                + customers[0].Name);

            CustomerInfo c5 = new CustomerInfo(
                5,
                "James",
                "Riga",
                "james@gmail.com"
            );

            customers[0] = c5;

            output.AppendLine("Replacing the customer at index 0 with a new customer. New customer name: "
                + customers[0].Name);

            FileHandling file = new FileHandling("customers.txt");

            file.WriteToDisk(output.ToString());

            string result = file.ReadFromDisk();

            System.Console.WriteLine("CustomerInfoCollection test results:");
            System.Console.WriteLine("-----------------------------------");
            System.Console.WriteLine(result);
            System.Console.WriteLine("-----------------------------------");
            System.Console.WriteLine("All test results have been written to and read from customers.txt.");
        }
    }
}