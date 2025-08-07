namespace ConnectToDatabase.Handlers;

class PasswordGenerator
{
    private Random randomNumbers;
    private int passwordLength;

    public PasswordGenerator(Random randomNumbers, int passwordLength)
    {
        this.randomNumbers = randomNumbers;
        this.passwordLength = passwordLength;
    }

    public string generate()
    {
        string newString = "";

        // https://how.dev/answers/how-to-generate-a-random-string-in-c-sharp
        for (int i = 0; i < this.passwordLength; i++)
        {
            double flt = this.randomNumbers.NextDouble();
            int shift = Convert.ToInt32(Math.Floor(25 * flt));
            char letter = Convert.ToChar(shift + 65);
            newString += letter;
        }

        return newString;
    }
}
