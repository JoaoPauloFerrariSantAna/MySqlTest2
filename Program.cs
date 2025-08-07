using ConnectToDatabase.Handlers;
using System.Text;

namespace ConnectToDatabase;

class Program
{
    static void Main(string[] args)
    {
        DatabaseHandler database = new DatabaseHandler("test", "localhost", "root", "");
        PasswordGenerator passwordGenerator = new PasswordGenerator(new Random(), 16);
        
        for (int i = 1; i <= 10; i++)
        {
            string password = passwordGenerator.generate();
            database.insert(i, $"user{i}", password);
        }

        database = null;
        passwordGenerator = null;
    }
}

