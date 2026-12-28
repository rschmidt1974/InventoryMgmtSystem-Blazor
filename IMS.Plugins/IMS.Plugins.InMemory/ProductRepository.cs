using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory
{
    public class ProductRepository : IProductRepository
    {
        private List<Product> _products;

        public ProductRepository()
        {
            _products = new List<Product>()
            {
                new Product { ProductId = 1, ProductName = "Bike Seat", Quantity = 10, Price = 2},
                new Product { ProductId = 2, ProductName = "Bike Frame", Quantity = 10, Price = 15}
            };
        }

        public Task AddInventoryAsync(Product product)
        {
            // Check if the inventory name already exists
            if (_products.Any(x => x.ProductName.Equals(product.ProductName, StringComparison.OrdinalIgnoreCase)))
            { return Task.CompletedTask; }

            // Assign a new ProductId based on the maximum existing ProductId
            var maxId = _products.Max(x => x.ProductId);
            product.ProductId = maxId + 1;

            _products.Add(product);
            return Task.CompletedTask;
        }

        public Task DeleteInventoryByIdAsync(int productId)
        {
            var product = _products.FirstOrDefault(x => x.ProductId == productId);
            if (product != null)
            {
                _products.Remove(product);
            }
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return await Task.FromResult(_products);

            return _products.Where(x => x.ProductName.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await Task.FromResult(_products.FirstOrDefault(x => x.ProductId == productId));
        }

        public Task UpdateProductAsync(Product product)
        {
            // Check if the product name already exists for a different product
            if (_products.Any(x => x.ProductId != product.ProductId && 
            x.ProductName.Equals(product.ProductName, StringComparison.OrdinalIgnoreCase)))
            { return Task.CompletedTask; }

            // Find the product to update
            var productToUpdate = _products.FirstOrDefault(x => x.ProductId == product.ProductId);
            if (productToUpdate != null)
            {
                productToUpdate.ProductName = product.ProductName;
                productToUpdate.Quantity = product.Quantity;
                productToUpdate.Price = product.Price;
            }
            return Task.CompletedTask;
        }
    }
}
