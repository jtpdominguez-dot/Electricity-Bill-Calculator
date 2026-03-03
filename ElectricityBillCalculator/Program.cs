using System;

namespace ElectricityBillCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Declare variables
            int unitsConsumed;
            double ratePerUnit = 5.0;
            double totalBill;

            // Ask user input
            Console.Write("Enter Units Consumed: ");
            unitsConsumed = Convert.ToInt32(Console.ReadLine());

            // Compute total bill
            totalBill = unitsConsumed * ratePerUnit;

            // Display result
            Console.WriteLine("Total Bill: " + totalBill);

            // Pause the program
            Console.ReadKey();
        }
    }
}