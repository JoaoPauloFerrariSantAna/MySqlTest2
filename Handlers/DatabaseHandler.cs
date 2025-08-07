using MySqlConnector;
using System.Security.Cryptography;

namespace ConnectToDatabase.Handlers;

class DatabaseHandler
{
    private string name;
    private string host;
    private string user;
    private string password;

    public DatabaseHandler(string name, string host, string user, string password)
    {
        this.name = name;
        this.host = host;
        this.user = user;
        this.password = password;
    }

    private MySqlConnection connectToDatabase()
    {
        MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder {
            Server = this.host,
            UserID = this.user,
            Password = this.password,
            Database = this.name
        };
        return new MySqlConnection(builder.ConnectionString);
    }


    public void insert(int id, string username, string password)
    {
        MySqlConnection connection = this.connectToDatabase();

        connection.Open();

        using MySqlCommand command = connection.CreateCommand();

        command.CommandText = $"INSERT INTO user_tbl(user_id, username, password) VALUES({id}, '{username}', '{password}')";
 
        using MySqlDataReader reader = command.ExecuteReader();

        reader.Close();
        connection.Close();
    }
}
