namespace HomeWork1;

public class Q4
{
    public static void Question4()
    {
        //* Define base parameters
        string? userGuess = null;
        string wordToGuess = "CSharp";
        int numberOfWrongGuess = 0;

        Write("What is your guess? ");
        userGuess = ReadLine();

        while (userGuess != wordToGuess)
        {
            WriteLine("Your guess is wrong, try again\n");
            ++numberOfWrongGuess;

            Write("What is your guess? ");
            userGuess = ReadLine();
        }

        WriteLine($"You win!\nYour number of wrong guess is: {numberOfWrongGuess}");
    }
}
