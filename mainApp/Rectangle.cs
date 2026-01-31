using System;

namespace mainApp;

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    public override double Area()
    {
       return Width * Height;
    } 
}
