

namespace Task_OOP_Fawary.Fine;

using Task_OOP_Fawary.Violation;

internal class Fine
{
    public string PlateNumber { get; set; } = string.Empty;
    public List<Violation> Violations { get; set; } = default!;

    public Fine(String plateNumber, List<Violation> violations)
    {
        this.PlateNumber = plateNumber;
        this.Violations = violations;
    }
    public int getTotalAmount()
    {

        int total = 0;

        foreach (var violation in Violations)
            total += violation.Fees;

        return total;
    }
    public void print()
    {

        Console.WriteLine($"Traffic for car:{PlateNumber}");
        Console.WriteLine($"Total amount:{getTotalAmount()} EGP");
        Console.WriteLine("Violations:");
        foreach (var violation in Violations)
        {
            Console.WriteLine($"{violation.Description} : {violation.Fees}");
        }

    }
}
