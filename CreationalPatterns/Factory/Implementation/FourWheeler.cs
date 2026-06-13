using System_Design.CreationalPatterns.Factory.Interfaces;

namespace System_Design.CreationalPatterns.Factory.Implementation
{
    public class FourWheeler : IVehicle
    {
        public string Drive()
        {
            return "Driving four wheeler";
        }
    }
}
