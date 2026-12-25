using System;

class InvalidPriceException : Exception
{
    public InvalidPriceException(string message): base(message)
    {
    }
}

class Product
{
    public string Name{get; set;}
    private double price
    {
        get{return price;}
        set
        {
            if (value <= 0)
            {
                throw new InvalidPriceException("Price must be positive.");
            }
            else
            {
                price=value;
            }
        }
    }
    public Product (string name, double price)
    {
        Name=name;
        Price=price;
    }
}
class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("First number: ");
            int a =int.Parse(Console.ReadLine());

            Console.WriteLine("Second number: ");
            int b=int.Parse(Console.ReadLine());
            int result=a/b;
            Console.WriteLine("Result: "+result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter valid number.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
        finally
        {
            Console.WriteLine("Done.");
        }

        Product p= new Product("Book", 50);

        try
        {
            p.Price=-10;
        }
        catch(InvalidPriceException ex)
        {
            Console.WriteLine(ex.Message);
        }
        Console.WriteLine("Product price: "+ p.Price);
    }
}