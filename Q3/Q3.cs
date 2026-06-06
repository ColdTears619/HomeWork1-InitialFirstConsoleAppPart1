namespace HomeWork1;

public class Q3
{
    public static void Question3()
    {
        //* define base parameters
        int userGuess = 0;
        int maxWrongGuess = 5;
        bool win = false;
        Random rand = new();

        while (!win)
        {
            int randomNumber = rand.Next(minValue: 1, maxValue: 10);


            //* Calculate wrong guess user
            for (int i = 0; i < maxWrongGuess; i++)
            {
                Write("Guess number: ");

                //* Check entered number format
                if (!int.TryParse(ReadLine(), out userGuess))
                {
                    WriteLine($"You entered wrong format");
                    continue;
                }

                //* Check user guess number
                if (userGuess == randomNumber)
                {
                    win = true;
                    break;
                }
                else
                    WriteLine($"Wrong Guess! {i + 1}/{maxWrongGuess}");
            }

            if (win == false)
                WriteLine("\nYou lost your chance, but game isn't over...\n");
        }
        WriteLine("You Win!");
    }
}
