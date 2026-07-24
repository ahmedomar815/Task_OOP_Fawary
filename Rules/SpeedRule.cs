using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Task_OOP_Fawary.Vehical.Vehical;

using Task_OOP_Fawary.Violation;
internal class SpeedRule : IRule
{
    public string RuleName { set; get; } = "SpeedRule";
    public int MaxSpeed { get;  set; }
    public Violation CheckRule(Observation vehical)
    {
        switch (vehical.VehicleType)
        {
            case VehicleType.Truck:
                MaxSpeed = 60; 
                break;

            case VehicleType.Private:
              MaxSpeed = 80;
                break;
            default:
                MaxSpeed = 0;
                break;


        }

        if (vehical.Speed > MaxSpeed)
            return new Violation($"speed of {vehical.Speed}exceeded max allowed {MaxSpeed}", 300, RuleName);
        return null!;

    }
}
