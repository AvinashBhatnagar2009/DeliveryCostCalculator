using System;

class Program
{
    static void Main()
    {
        
        string[] firstLine = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        double baseCost = double.Parse(firstLine[0]);
        int numberOfPackages = int.Parse(firstLine[1]);

        var calculator = new CostCalculatorService();

        for (int i = 0; i < numberOfPackages; i++)
        {
           
            string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var pkg = new Package
            {
                PackageId = parts[0],
                Weight = double.Parse(parts[1]),
                Distance = double.Parse(parts[2]),
                OfferCode = parts.Length > 3 ? parts[3].Trim().ToUpper() : string.Empty
            };

            var (discount, finalCost) = calculator.Calculate(baseCost, pkg);

            Console.WriteLine($"{pkg.PackageId} {discount:0.##} {finalCost:0.##}");
        }
    }
}