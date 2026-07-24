






namespace Task_OOP_Fawary.Vehical.Vehical;

internal class Observation
{
   public string PlateNumber { get; init; }
   public DateTime Date { get; set; }
   public int Speed { get; set; }
   public bool SeatbeltStatus { get; set; }
   public VehicleType VehicleType { get; set; }
   public Observation(string  plateNumber, DateTime date, int speed, bool seatbeltStatus, VehicleType vehicleType)
    {
        PlateNumber = plateNumber;
        Date = date;
        Speed = speed;
        SeatbeltStatus = seatbeltStatus;
        this.VehicleType = vehicleType;
    }
}
