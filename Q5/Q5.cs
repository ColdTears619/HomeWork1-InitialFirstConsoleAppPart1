namespace HomeWork1;

public class Q5
{
    public static void Question5()
    {
        //* Define base parameters
        int userInputNumber = 0;
        int sum = 0;

        while (userInputNumber < 1)
        {
            Write("Please enter your number: ");

            //* Check input format number
            if (!int.TryParse(ReadLine(), out userInputNumber))
            {
                WriteLine("\nWrong format number, please try again");
                continue;
            }

            //* Check number if less than 1
            if (userInputNumber < 1)
            {
                WriteLine("You must enter number great or equal than 1");
                continue;
            }

            for (int i = 1; i <= userInputNumber; i += 2)
            {
                sum += i;
            }
        }

        WriteLine($"Sum of odd numbers up to {userInputNumber} is: {sum}");

    }
}
