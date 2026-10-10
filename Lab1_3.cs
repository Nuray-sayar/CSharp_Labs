Console.Write("Enter your name: ");
string name=Console.ReadLine();
Console.Write("Enter your midterm grade: ");
int midterm=int.Parse(Console.ReadLine());
Console.Write("Enter your final grade: ");
int final=int.Parse(Console.ReadLine());
 
double average=midterm*0.4+final*0.6;
Console.WriteLine($"{name} your average is: {average:F2}");

if (average>=50)
{
    Console.WriteLine($"Result: PASSED");
}
if(average<50)
{
    Console.WriteLine($"Result: FAILED");
}
if(average==100)
{
    Console.WriteLine($"perfect final");
}
