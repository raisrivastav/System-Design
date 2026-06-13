using System_Design.CreationalPatterns.Factory.Interfaces;

namespace System_Design.CreationalPatterns.Factory.Implementation
{
    public class VehicleFactory : IVehicleFactory
    {

        //public IVehicle CreateVechile(string type)
        //{
        //    return type.ToLower() switch
        //    { 
        //        "bike" => new TwoWheeler(),
        //        "car" => new FourWheeler(),
        //        _ => throw new ArgumentException("Invailid Type")
        //    };
        //}

        private readonly IServiceProvider _serviceProvider;

        public VehicleFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IVehicle CreateVechile(string type)
        {
            return _serviceProvider.GetRequiredKeyedService<IVehicle>(type.ToLower());
        }
    }
}
