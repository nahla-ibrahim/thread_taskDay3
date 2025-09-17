public class Product
{
  public int Id { get; set; }
  public string Name { get; set; }
  public int Quantity { get; set; }
  public int Price { get; set; }
  public DateTime CreatedAt { get; set; }
    
  public override string ToString()
  {
    return $"Id={Id}, Name={Name}, Quantity={Quantity}, Price={Price}, CreatedAt={CreatedAt}";
  }
}


