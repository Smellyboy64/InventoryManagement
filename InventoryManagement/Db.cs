using System.Data;
using System.Data.SQLite;

public static class Db
{
    private static string connectionString = "Data Source=Inventory.db";

    public static void EnsureCreated()
    {
        using var conn = new SQLiteConnection(connectionString);
        conn.Open();

        string sql = @"CREATE TABLE IF NOT EXISTS Products (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        Quantity INTEGER NOT NULL CHECK(Quantity >= 0),
                        Price REAL NOT NULL CHECK(Price >= 0)
                      );";

        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    public static DataTable GetProducts()
    {
        using var conn = new SQLiteConnection(connectionString);
        conn.Open();

        string sql = "SELECT * FROM Products";
        using var adapter = new SQLiteDataAdapter(sql, conn);

        DataTable table = new DataTable();
        adapter.Fill(table);

        return table;
    }

    public static void AddProduct(string name, string category, int quantity, double price)
    {
        using var conn = new SQLiteConnection(connectionString);
        conn.Open();

        string sql = "INSERT INTO Products (Name, Category, Quantity, Price) VALUES (@n,@c,@q,@p)";

        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@c", category);
        cmd.Parameters.AddWithValue("@q", quantity);
        cmd.Parameters.AddWithValue("@p", price);

        cmd.ExecuteNonQuery();
    }

    public static void UpdateProduct(int id, string name, string category, int quantity, double price)
    {
        using var conn = new SQLiteConnection(connectionString);
        conn.Open();

        string sql = @"UPDATE Products 
                       SET Name=@n, Category=@c, Quantity=@q, Price=@p
                       WHERE Id=@id";

        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@c", category);
        cmd.Parameters.AddWithValue("@q", quantity);
        cmd.Parameters.AddWithValue("@p", price);

        cmd.ExecuteNonQuery();
    }

    public static void DeleteProduct(int id)
    {
        using var conn = new SQLiteConnection(connectionString);
        conn.Open();

        string sql = "DELETE FROM Products WHERE Id=@id";

        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();
    }
}