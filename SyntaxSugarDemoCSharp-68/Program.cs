namespace SyntaxSugarDemoCSharp_68;

class Program
{
    static void Main(string[] args)
    {
        //explicit typing
        int number = 12;
        bool isOnline;
        
        //inferred typing
        var thing = 12;
        //var word;
        //cannot just declare inferred typed variables
        
        //ternary operator

        var age = 16;

        Console.WriteLine(age >= 18 ? "Adult" : "Minor");
        
        //string interpolation vs string concatenation

        var name = "Seth";
        
        //string interpolation
        Console.WriteLine($"My name is {name}.");
        
        //string concatenation
        Console.WriteLine("My name is" + " " + name + ".");
    }
}
