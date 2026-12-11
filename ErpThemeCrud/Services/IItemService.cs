using ErpThemeCrud.DTO;
using ErpThemeCrud.Models;

namespace ErpThemeCrud.Services
{
    public interface IItemService
    {
        List<Item> GetAll();
        Item? GetById(int id);
        Item Create(ItemDTO dto);
        Item Update(int id, ItemDTO dto);
        bool Delete(int id);

    }
}
