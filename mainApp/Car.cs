using System;

namespace mainApp;

public class Car
{
    public string? Brand{get;set;}
    public string? Model{get;set;}
    public int Year{get;set;}
    public void Drive()
    {
        System.Console.WriteLine($"{Brand} {Model} is driving.");
    }
}
