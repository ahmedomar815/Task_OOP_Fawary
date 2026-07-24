namespace Task_OOP_Fawary.Vehical.Vehical;

using Task_OOP_Fawary.Violation;
internal interface IRule
{
    public string RuleName { get; set; }
    public Violation CheckRule(Observation vehical);
    
}
