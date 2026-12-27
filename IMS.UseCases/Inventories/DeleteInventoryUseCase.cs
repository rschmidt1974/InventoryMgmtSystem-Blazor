using IMS.UseCases.Inventories.Interfaces;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Inventories
{
    public class DeleteInventoryUseCase : IDeleteInventoryUseCase
    {
        private readonly IInventoryRespository inventoryRespository;

        public DeleteInventoryUseCase(IInventoryRespository inventoryRespository)
        {
            this.inventoryRespository = inventoryRespository;
        }

        public async Task ExecuteAsync(int inventoryId)
        {
            await this.inventoryRespository.DeleteInventoryByIdAsync(inventoryId);
        }
    }
}
