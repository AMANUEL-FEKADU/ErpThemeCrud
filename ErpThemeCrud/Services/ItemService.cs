using ErpThemeCrud.DTO;
using ErpThemeCrud.Models;

namespace ErpThemeCrud.Services
{
    public class ItemService : IItemService
    {
        private readonly List<Item> _items = new()
        {
            new Item { Id = 1, Name = "Iphone 16max", Category = "Electronics", UnitPrice = 80346.40m, Quantity = 20, IsAvail = true },
            new Item { Id = 2, Name = "Kind Size Bed", Category = "Home Items", UnitPrice = 50199.50m, Quantity = 12, IsAvail = true },
            new Item { Id = 3, Name = "Soap", Category = "Detergent", UnitPrice = 650.00m, Quantity = 0, IsAvail = false }
        };

        public List<Item> GetAll()
        {
            return _items;
        }

        public Item? GetById(int id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }

        public Item Create(ItemDTO dto)
        {
            var nextId = _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1;

            var newItem = new Item
            {
                Id = nextId,
                Name = dto.Name,
                Category = dto.Category,
                UnitPrice = dto.UnitPrice,
                Quantity = dto.Quantity,
                IsAvail = dto.IsAvail
            };

            _items.Add(newItem);
            return newItem;
        }

        public Item? Update(int id, ItemDTO dto)
        {
            var existingItem = _items.FirstOrDefault(i => i.Id == id);
            if (existingItem == null)
            {
                return null;
            }

            existingItem.Name = dto.Name;
            existingItem.Category = dto.Category;
            existingItem.UnitPrice = dto.UnitPrice;
            existingItem.Quantity = dto.Quantity;
            existingItem.IsAvail = dto.IsAvail;

            return existingItem;
        }

        public bool Delete(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item == null)
            {
                return false;
            }

            _items.Remove(item);
            return true;
        }
    }
}
