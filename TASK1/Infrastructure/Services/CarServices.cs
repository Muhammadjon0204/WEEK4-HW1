using System;
using Domain;

namespace Infrastructure.Services;

public class CarServices : IVehicle
{
    private Car _car;

    public CarServices(){}

    public CarServices(int start)
    {
        _car=new Car(start);
    }
    public void Drive()
    {
        if (_car._startFuel > 0)
        {
            System.Console.WriteLine("Driving.");
        }
    }

    public bool Refuel()
    {
        _car._startFuel+=25;
        System.Console.WriteLine($"now we have fuel : {_car._startFuel}");
        return true;
    }

}
