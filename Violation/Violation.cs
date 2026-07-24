using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Task_OOP_Fawary.Violation;

internal class Violation
{
    public string Description { get; set; } = string.Empty;
    public int Fees { get; set;  }
    public string RuleName { get; set; }=string.Empty;
    public Violation(string description, int fees, string ruleName)
    {
        Description = description;
        Fees = fees;
        RuleName = ruleName;
    }
}
