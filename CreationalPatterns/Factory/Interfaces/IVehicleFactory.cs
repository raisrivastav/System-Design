namespace System_Design.CreationalPatterns.Factory.Interfaces
{
    public interface IVehicleFactory
    {
        IVehicle CreateVechile(string type);
    }
}
