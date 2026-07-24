
using Task_OOP_Fawary.Vehical.Vehical;

using Task_OOP_Fawary.RadarSystem;
class Program
{
    static void Main(string[] args)
    {
        var RadarSystem = new RadarSystem();

        RadarSystem.AddRule(new SpeedRule());
        RadarSystem.AddRule(new SeatbeltRule());

        var vehical1 =new Observation("ABC1234", DateTime.UtcNow, 65, false, VehicleType.Truck);
        var vehical2 = new Observation("ABC09342", DateTime.UtcNow, 85, false, VehicleType.Private);
        var vehical3 = new Observation("ABC034", DateTime.UtcNow, 40, false, VehicleType.Private);
        RadarSystem.Check(vehical1);

        Console.WriteLine("\n\n\n");
       
        RadarSystem.Check(vehical2);
        Console.WriteLine("\n\n\n");

        RadarSystem.Check(vehical3);
        Console.WriteLine("\n\n\n");

        RadarSystem.GetAllfines();
        Console.WriteLine("\n\n\n");
        RadarSystem.GetAllViolatedRulesWithCout();
    }
}