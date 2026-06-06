namespace HomeWork1;

public class Q2
{
    public static void Question2()
    {
        int age = 0;
        string? name = null;
        // string userInput = null;

        do
        {
            Write("Please enter your name: ");
            name = ReadLine();

            Write("Please enter your age: ");
            if (!int.TryParse(ReadLine(), out age))
            {
                WriteLine("You enter invalid number for age!\nPlease enter any key to continue...");
                Read();
                Clear();
            }
        } while (age == 0 || name == null);

        WriteLine($"\nYou name is {name} and your age is {age}");
    }
}
