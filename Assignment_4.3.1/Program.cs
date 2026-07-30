// Call methods
using System.Numerics;

UserInfoPrompt();
DisplayData();
BillCalculation();

// Declared variables
string IdNo;
string name;
uint unitsConsumed;


// Method to prompt user for IDnumber, Name, and units consumed
void UserInfoPrompt()
{
    Console.Write("Please enter you customer ID number: ");
    IdNo = Console.ReadLine();
    Console.WriteLine();
    Console.Write("Please enter the name associated with your account: ");
    name = Console.ReadLine();
    Console.WriteLine();
    Console.Write("Please enter the units consumed: ");
    unitsConsumed = Convert.ToUInt32(Console.ReadLine());
    Console.WriteLine();
}

// Create method for taking the units consumed and appying charge/unit
void BillCalculation()
{
    // Declared variables and tiered maxes
    decimal total;
    decimal surcharge = 0;
    decimal maxTier1 = 199m * 1.2m;
    decimal maxTier2 = 200m * 1.5m;
    decimal maxTier3 = 200m * 1.8m;

    // Switch for tiered bill calculation
    switch (unitsConsumed)
    {
        case < 200:
            total = unitsConsumed * 1.2m;
            Console.WriteLine($"Amount charges at Tier 1 per unit: {total:c}");
            break;
        case < 400:
            total = maxTier1 + (unitsConsumed - 199) * 1.5m;
            Console.WriteLine($"Amount charges at Tier 2 per unit: {total:c}");
            break;
        case < 600:
            total = maxTier1 + maxTier2 + (unitsConsumed - 399) * 1.8m;
            Console.WriteLine($"Amount charges at Tier 3 per unit: {total:c}");
            break;
        case >= 600:
            total = maxTier1 + maxTier2 + maxTier3 + (unitsConsumed - 599) * 2m;
            Console.WriteLine($"Amount charges at Tier 4 per unit: {total:c}");
            break;
    }

    if (total > 400)
    {
        surcharge = total * 0.15m;
        Console.WriteLine($"Surchage amount: {surcharge:c}");
    }
    
    decimal netTotal = total + surcharge;
    Console.WriteLine($"Net amount to be paid: {netTotal:C}");

}

// Create method for displaying Customer data and charge breakdown
void DisplayData()
{
    Console.WriteLine($"Customer ID number: {IdNo}");
    Console.WriteLine($"Customer name: {name}");
    Console.WriteLine($"Units Consumed: {unitsConsumed}");

}