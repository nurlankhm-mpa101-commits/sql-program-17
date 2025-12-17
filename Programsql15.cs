using System;
using System.Data.SqlClient;

class Program
{
    static string connectionString = "Server=localhost;Database=PizzaDB;Trusted_Connection=True;";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- PizzaMizza Menu ---");
            Console.WriteLine("1. Pizzalara bax");
            Console.WriteLine("2. Pizza elave et");
            Console.WriteLine("3. Pizza sil");
            Console.WriteLine("0. Cixis");



            switch (choice)
            {
                case "1": ShowPizzas(); break;
                case "2": AddPizza(); break;
                case "3": DeletePizza(); break;
                case "0": return;
                default: Console.WriteLine("Yanlis secim"); break;
            }
        }
    }

    static void ShowPizzas()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand cmd = new SqlCommand("SELECT * FROM Pizzas", connection);
        SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine($"{reader[0]} | {reader[1]} | {reader[2]} AZN | {reader[3]} ingredient");
        }
    }

    static void AddPizza()
    {
        Console.Write("Adi: ");
        string name = Console.ReadLine();

        Console.Write("Qiymeti: ");
        decimal price = decimal.Parse(Console.ReadLine());

        Console.Write("Ingredient sayi: ");
        int count = int.Parse(Console.ReadLine());

        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand cmd = new SqlCommand(
            "INSERT INTO Pizzas (Name, Price, IngredientCount) VALUES (@n,@p,@i)", connection);

        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@p", price);
        cmd.Parameters.AddWithValue("@i", count);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Pizza elave olundu");
    }

    static void DeletePizza()
    {
        Console.Write("Silinecek pizza ID: ");
        int id = int.Parse(Console.ReadLine());

        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        SqlCommand cmd = new SqlCommand("DELETE FROM Pizzas WHERE Id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Pizza silindi");
    }
}
