using System;

public abstract class Shape : IComparable<Shape>
{
    public string Name;

    public Shape(string shapeName)
    {
        Name = shapeName;
    }

    public abstract double Area();

    public void Print()
    {
        Console.WriteLine($"{Name}: {Area():F2}");
    }
    public int CompareTo(Shape other)
    {
        return Area().CompareTo(other.Area());
    }
}

public interface IResizable
{
    void Scale(double factor);
}

public class Rect : Shape, IResizable
{
    public double W;
    public double H;

    public Rect(double width, double height) : base("Rect")
    {
        W = width;
        H = height;
    }

    public override double Area()
    {
        return W * H;
    }

    public void Scale(double factor)
    {
        W = W * factor;
        H = H * factor;
    }
}

public class Circle : Shape
{
    public double R;

    public Circle(double radius) : base("Circle")
    {
        R = radius;
    }

    public override double Area()
    {
        return Math.PI * R * R;
    }
}

class Program
{
    static void Main()
    {
        Shape[] shapes = new Shape[]
        {
            new Rect(3, 4),
            new Circle(1),
            new Rect(2, 2)
        };

        foreach (Shape s in shapes)
        {
            s.Print();
        }

        foreach (Shape s in shapes)
        {
            if (s is IResizable r)
            {
                r.Scale(2);
            }
        }

        Console.WriteLine("After scaling:");
        foreach (Shape s in shapes)
        {
            s.Print();
        }

        Array.Sort(shapes);
        Console.WriteLine("Sorted by Area: ");
        foreach(Shape s in shapes)
        {
            s.Print();
        }
    }
}