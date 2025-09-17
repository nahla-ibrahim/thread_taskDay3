using System.Data.SqlClient;

public class ProductRepo
{
  private readonly string connectionString = "Server=localhost;Database=UniversityDB;User Id=SA;Password=YourStrongPwd123;TrustServerCertificate=True;";

  public async Task<Product?> GetByIdAsync(int id)
  {
    Product? product = null;

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
      string sql = "SELECT Id, Name, Quantity, Price, CreatedAt FROM Product WHERE Id = @Id";
      SqlCommand command = new SqlCommand(sql, connection);
      command.Parameters.AddWithValue("@Id", id);

      await connection.OpenAsync();
      SqlDataReader reader = await command.ExecuteReaderAsync();

      if (await reader.ReadAsync())
      {
        product = new Product
        {
          Id = reader.GetInt32(0),
          Name = reader.GetString(1),
          Quantity = reader.GetInt32(2),
          Price = reader.GetInt32(3),
          CreatedAt = reader.GetDateTime(4)
        };
      }
    }
    return product;
  }


  public async Task<List<Product>> GetAllAsync()
  {
    var products = new List<Product>();

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
      string sql = "SELECT Id, Name, Quantity, Price, CreatedAt FROM Product";
      SqlCommand command = new SqlCommand(sql, connection);

      await connection.OpenAsync();
      SqlDataReader reader = await command.ExecuteReaderAsync();

      while (await reader.ReadAsync())
      {
        products.Add(new Product
        {
          Id = reader.GetInt32(0),
          Name = reader.GetString(1),
          Quantity = reader.GetInt32(2),
          Price = reader.GetInt32(3),
          CreatedAt = reader.GetDateTime(4)
        });
      }
    }
    return products;
  }


  public async Task AddAsync(Product product)
  {
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
      string sql = @"INSERT INTO Product (Name,Quantity, Price, CreatedAt) 
      VALUES (@Name, @Quantity, @Price, @CreatedAt)";

      SqlCommand command = new SqlCommand(sql, connection);
      command.Parameters.AddWithValue("@Name", product.Name);
      command.Parameters.AddWithValue("@Quantity", product.Quantity);
      command.Parameters.AddWithValue("@Price", product.Price);
      command.Parameters.AddWithValue("@CreatedAt", product.CreatedAt);

      await connection.OpenAsync();
      await command.ExecuteNonQueryAsync();
    }
  }


  public async Task UpdateAsync(Product product)
  {
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
      string sql = @"UPDATE Product 
                    SET Name = @Name, Quantity = @Quantity, Price = @Price, CreatedAt = @CreatedAt
                    WHERE Id = @Id";

      SqlCommand command = new SqlCommand(sql, connection);
      command.Parameters.AddWithValue("@Id", product.Id);
      command.Parameters.AddWithValue("@Name", product.Name);
      command.Parameters.AddWithValue("@Quantity", product.Quantity);
      command.Parameters.AddWithValue("@Price", product.Price);
      command.Parameters.AddWithValue("@CreatedAt", product.CreatedAt);

      await connection.OpenAsync();
      await command.ExecuteNonQueryAsync();
    }
  }


  public async Task DeleteAsync(int id)
  {
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
      string sql = @"DELETE FROM Product WHERE Id = @Id";

      SqlCommand command = new SqlCommand(sql, connection);
      command.Parameters.AddWithValue("@Id", id);

      await connection.OpenAsync();
      await command.ExecuteNonQueryAsync();
    }
  }

}
