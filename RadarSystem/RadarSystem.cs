namespace Task_OOP_Fawary.RadarSystem;


using Task_OOP_Fawary.Vehical.Vehical;
using Task_OOP_Fawary.Violation;
using Task_OOP_Fawary.Fine;

internal class RadarSystem
{
    public List<IRule> Rules { get; set; } = new List<IRule>();
    public List<Fine> Fines { get; set; } = new List<Fine>();
    Dictionary<string, int> ViolatedRulesCount = new Dictionary<string, int>();
    public void AddRule(IRule rule)
    {
        Rules.Add(rule);
        if(!ViolatedRulesCount.ContainsKey(rule.RuleName))
        ViolatedRulesCount[rule.RuleName] = 0;
    }
    public void Check(Observation vehical)
    {
        List<Violation> violations = new List<Violation>();
        foreach (var rule in Rules)
        {
            var violation = rule.CheckRule(vehical);
            if (violation is not null)
            {
                violations.Add(violation);
                ViolatedRulesCount[violation.RuleName]++;
            }

        }
        var fine = new Fine($"{vehical.PlateNumber}", violations);
        if(fine.getTotalAmount()>0)
        {
            Fines.Add(fine);
            
        }

        fine.print();
    }
    public void GetAllfines()
    {
        Console.WriteLine("All Fines With Plate Number  and Total Amount");
        foreach (var fine in Fines)
        {
            Console.WriteLine($" Plate Number :{fine.PlateNumber}  The Total Amount: {fine.getTotalAmount()} ");
        }
    }

    public void GetAllViolatedRulesWithCout()
    {
        Console.WriteLine("All Violated Rules With Count");
        foreach(var violatedrulecount in ViolatedRulesCount)
        {
            Console.WriteLine($"the rule {violatedrulecount.Key}  the count {violatedrulecount.Value}");
        }
    }
}

