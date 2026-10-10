Console.Write("Enter number 1: ");
double num1=double.Parse(Console.ReadLine());
Console.Write("Enter number 2: ");
double num2=double.Parse(Console.ReadLine());

double sum=num1+num2;
double diff=num1-num2;
double prod=num1*num2;
double quot=num1/num2;

Console.WriteLine($"{num1} + {num2} = {sum}");
Console.WriteLine($"{num1} - {num2} = {diff}");
Console.WriteLine($"{num1} * {num2} = {prod}");
Console.WriteLine($"{num1} / {num2} = {quot}");