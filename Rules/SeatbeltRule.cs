namespace Task_OOP_Fawary.Vehical.Vehical;

using Task_OOP_Fawary.Violation;
internal class SeatbeltRule : IRule
{
    public string RuleName { set; get; } = "SeatbeltRule";

    public Violation CheckRule(Observation vehical)
    {
        if (!vehical.SeatbeltStatus)
            return new Violation("seatnelt not fastned :", 100, RuleName);
        return null!;
    }

   
}
