using IMS.CoreBusiness;
using IMS.UseCases.Inventories.Interfaces;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Inventories
{
    public class AddInventoryUseCase : IAddInventoryUseCase
    {
        private readonly IInventoryRespository inventoryRespository;

        public AddInventoryUseCase(IInventoryRespository inventoryRespository)
        {
            this.inventoryRespository = inventoryRespository;
        }

        public async Task ExecuteAsync(Inventory inventory)
        {
            await this.inventoryRespository.AddInventoryAsync(inventory);
        }
    }
}
