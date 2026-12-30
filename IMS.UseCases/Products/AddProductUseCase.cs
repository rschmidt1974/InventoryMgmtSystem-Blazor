using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Products
{
    public class AddProductUseCase : IAddProductUseCase
    {
        private readonly IProductRepository productRespository;

        public AddProductUseCase(IProductRepository productRespository)
        {
            this.productRespository = productRespository;
        }

        public async Task ExecuteAsync(Product product)
        {
            await this.productRespository.AddProductAsync(product);
        }
    }
}
