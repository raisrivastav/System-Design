using System_Design.CreationalPatterns.Factory.Interfaces;

namespace System_Design.CreationalPatterns.Factory.Implementation
{
    public class TwoWheeler : IVehicle
    {
        public string Drive()
        {
            return "Driving two wheeler";
        }
    }
}
