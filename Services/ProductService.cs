internal class ProductService
{
    ProductRepo _repo = new ProductRepo();

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _repo.GetByIdAsync(id);
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        var products = await _repo.GetAllAsync();
        return products.Where(p => p.Quantity > 0).ToList();
    }

    public async Task AddProductAsync(Product product)
    {
        if (product.Price <= 0)
        {
            Console.WriteLine("Product not added because price must be greater than 0");
            return;
        }

        product.CreatedAt = DateTime.Now;

        await _repo.AddAsync(product);
    }


    public async Task UpdateProductAsync(Product product)
    {
        await _repo.UpdateAsync(product);
    }

    public async Task DeleteProductAsync(int id)
    {
        await _repo.DeleteAsync(id);
    }
}
