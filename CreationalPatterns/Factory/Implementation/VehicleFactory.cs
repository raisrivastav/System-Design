using System_Design.CreationalPatterns.Factory.Interfaces;

namespace System_Design.CreationalPatterns.Factory.Implementation
{
    public class VehicleFactory : IVehicleFactory
    {
        public IVehicle CreateVechile(string type)
        {
            return type.ToLower() switch
            { 
                "bike" => new TwoWheeler(),
                "car" => new FourWheeler(),
                _ => throw new ArgumentException("Invailid Type")
            };
        }
    }
}
