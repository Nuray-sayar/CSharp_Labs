Console.Write("Enter 3-digit number: ");
int n=int.Parse(Console.ReadLine());

if(n<100 || n>999)
{
    Console.WriteLine("This is not a 3-digit number");
}

int hundreds= n/100;
int tens= (n/10)%10;
int ones= n%10;

Console.WriteLine($"Hundreds: {hundreds}");
Console.WriteLine($"Tens: {tens}");
Console.WriteLine($"Ones: {ones}");

int sum=hundreds+tens+ones;
Console.WriteLine($"Sum of digits: {sum}");

if(n%2==0)
{
    Console.WriteLine($"{n} is even");
}

if(hundreds==ones)
{
    Console.WriteLine($"The first and last digits are equal");
}
else
{
    Console.WriteLine($"The first and last digits are not equal");
}