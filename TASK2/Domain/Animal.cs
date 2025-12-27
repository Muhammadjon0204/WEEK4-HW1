using System;
using System.Reflection.Metadata.Ecma335;

namespace Domain;

public abstract class Animal
{

public string Name
    {
        get;
        set;
    }=string.Empty;

public string GetName()
    {
        return Name;
    }
    public void SetName(string name)
    {
        Name=name;
    }
public abstract void Eat();


}
