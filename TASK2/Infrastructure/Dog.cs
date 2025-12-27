using System;
using Domain;

namespace Infrastructure;

public class Dog : Animal
{

public override void Eat()
    {
        System.Console.WriteLine($"{Name} is eating");
    }

}
