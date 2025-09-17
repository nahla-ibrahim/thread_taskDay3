using System;
using System.Threading.Tasks;

class Program
{
  static async Task Main(string[] args)
  {
    ProductRepo repo = new ProductRepo();
    ProductService service = new ProductService();

    string choice;
    do
    {
      Console.WriteLine("choose one ");
      Console.WriteLine("1. Add Product");
      Console.WriteLine("2. Show All Products");
      Console.WriteLine("3. Get Product By Id");
      Console.WriteLine("4. Update Product");
      Console.WriteLine("5. Delete Product");
      Console.WriteLine("0. Exit");
      Console.Write("Choose: ");
      choice = Console.ReadLine();

      switch (choice)
      {
        case "1":
          Console.Write("Enter Name: ");
          string name = Console.ReadLine();
          Console.Write("Enter Quantity: ");
          int qty = int.Parse(Console.ReadLine());
          Console.Write("Enter Price: ");
          int price = int.Parse(Console.ReadLine());

          var product = new Product
          {
            Name = name,
            Quantity = qty,
            Price = price
          };

          await service.AddProductAsync(product);
          Console.WriteLine("Product added!");
          break;

        case "2":
          var products = await service.GetAllProductsAsync();
          Console.WriteLine("Products:");
          foreach (var p in products)
          {
            Console.WriteLine($"{p.Id} - name :{p.Name} - Qty:{p.Quantity} - price: {p.Price}");
          }
          break;

        case "3":
          Console.Write("Enter Product Id: ");
          int id = int.Parse(Console.ReadLine());
          var single = await service.GetProductByIdAsync(id);
          if (single != null)
            Console.WriteLine($"{single.Id} - {single.Name} - Qty:{single.Quantity} - price:{single.Price}");
          else
            Console.WriteLine(" Not found!");
          break;

        case "4":
          Console.Write("Enter Product Id to update: ");
          int updateId = int.Parse(Console.ReadLine());
          var toUpdate = await service.GetProductByIdAsync(updateId);
          if (toUpdate != null)
          {
            Console.Write("Enter new Name: ");
            toUpdate.Name = Console.ReadLine();
            Console.Write("Enter new Quantity: ");
            toUpdate.Quantity = int.Parse(Console.ReadLine());
            Console.Write("Enter new Price: ");
            toUpdate.Price = int.Parse(Console.ReadLine());

            await service.UpdateProductAsync(toUpdate);
            Console.WriteLine("Product updated");
          }
          else
          {
            Console.WriteLine("Not found!");
          }
          break;

        case "5":
          Console.Write("Enter Product Id to delete: ");
          int deleteId = int.Parse(Console.ReadLine());
          await service.DeleteProductAsync(deleteId);
          Console.WriteLine("Product deleted!");
          break;

        case "0":
          Console.WriteLine(" Exit");
          break;

        default:
          Console.WriteLine("Invalid choice!");
          break;
      }

    } while (choice != "0");
  }
}
