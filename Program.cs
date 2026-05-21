using System;

namespace SalaryTaxCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("     SALARY TAX CALCULATOR SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("This program calculates your annual salary,");
            Console.WriteLine("tax amount, and net income based on your");
            Console.WriteLine("monthly salary.\n");

            string userResponse;

            do
            {
                // Get monthly salary from user
                Console.Write("Enter your monthly salary: $");
                double monthlySalary = GetValidSalary();

                // Calculate annual salary
                double annualSalary = monthlySalary * 12;

                // Calculate tax amount
                double taxAmount = CalculateTax(annualSalary);

                // Get tax bracket name
                string taxBracket = GetTaxBracket(annualSalary);

                // Calculate net income
                double netIncome = annualSalary - taxAmount;

                // Display results
                DisplayResults(annualSalary, taxBracket, taxAmount, netIncome);

                // Ask if user wants to continue
                Console.Write("\nDo you want to calculate another salary? (yes/no): ");
                userResponse = Console.ReadLine().ToLower();

                if (userResponse != "yes" && userResponse != "y")
                {
                    Console.WriteLine("\nThank you for using the Salary Tax Calculator!");
                    Console.WriteLine("Press any key to exit...");
                }
                else
                {
                    Console.WriteLine("\n----------------------------------------");
                }

            } while (userResponse == "yes" || userResponse == "y");

            Console.ReadKey();
        }

        // Function to get and validate salary input
        static double GetValidSalary()
        {
            while (true)
            {
                string input = Console.ReadLine();
                double salary;

                if (double.TryParse(input, out salary) && salary >= 0)
                {
                    return salary;
                }

                Console.Write("Invalid input! Please enter a positive number: $");
            }
        }

        // Function to calculate tax based on Australian tax brackets
        static double CalculateTax(double annualSalary)
        {
            // Tax brackets for 2022-2026
            if (annualSalary <= 18200)
            {
                return 0; // Tax-free threshold
            }
            else if (annualSalary <= 45000)
            {
                // 19% on amount over $18,200
                return (annualSalary - 18200) * 0.19;
            }
            else if (annualSalary <= 120000)
            {
                // $5,092 plus 32.5% on amount over $45,000
                return 5092 + (annualSalary - 45000) * 0.325;
            }
            else if (annualSalary <= 180000)
            {
                // $29,467 plus 37% on amount over $120,000
                return 29467 + (annualSalary - 120000) * 0.37;
            }
            else
            {
                // $51,667 plus 45% on amount over $180,000
                return 51667 + (annualSalary - 180000) * 0.45;
            }
        }

        // Function to determine which tax bracket the user falls into
        static string GetTaxBracket(double annualSalary)
        {
            if (annualSalary <= 18200)
            {
                return "Tax-Free Threshold (0%)";
            }
            else if (annualSalary <= 45000)
            {
                return "Low Income Bracket (19%)";
            }
            else if (annualSalary <= 120000)
            {
                return "Middle Income Bracket (32.5%)";
            }
            else if (annualSalary <= 180000)
            {
                return "High Income Bracket (37%)";
            }
            else
            {
                return "Top Income Bracket (45%)";
            }
        }

        // Function to display all results in a formatted way
        static void DisplayResults(double annualSalary, string taxBracket, double taxAmount, double netIncome)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("              RESULTS");
            Console.WriteLine("========================================");
            Console.WriteLine($"Annual Salary:     {annualSalary:C2}");
            Console.WriteLine($"Tax Bracket:       {taxBracket}");
            Console.WriteLine($"Tax Amount:        {taxAmount:C2}");
            Console.WriteLine($"Net Income:        {netIncome:C2}");
            Console.WriteLine("========================================");

            // Calculate and display effective tax rate
            double effectiveTaxRate = (taxAmount / annualSalary) * 100;
            Console.WriteLine($"Effective Tax Rate: {effectiveTaxRate:F2}%");

            // Calculate and display monthly take-home pay
            double monthlyNet = netIncome / 12;
            Console.WriteLine($"Monthly Take-Home:  {monthlyNet:C2}");
            Console.WriteLine("========================================");
        }
    }
}