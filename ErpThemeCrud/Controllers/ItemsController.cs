using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ErpThemeCrud.Models;
using ErpThemeCrud.Services;
using ErpThemeCrud.DTO;

namespace ErpThemeCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {

        // replaced by the interface + service from day 5
        //public static readonly List<Item> _items = new()
        //{
        //    new Item{Id=1, Name="Iphone 16max", Category="Electronics",UnitPrice=80346.40m,Quantity=20,IsAvail=true},
        //     new Item { Id = 2, Name = "Kind Size Bed", Category = "Home Items", UnitPrice = 50199.50m, Quantity = 12, IsAvail = true },
        //    new Item { Id = 3, Name = "Soap", Category = "Detergent", UnitPrice = 650.00m, Quantity = 0, IsAvail = false }
        //};


        public readonly IItemService _itemService;

        public ItemsController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet]

        public ActionResult<List<Item>> GetAll()
        {
            // return (_item);
            return (_itemService.GetAll());
        }


        [HttpGet("{id}")]
        public ActionResult<Item> GetById(int id)
        {
            //var item = _items.FirstOrDefault(p => p.Id == id);
            var item=_itemService.GetById(id);
            if (item is null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]

        public ActionResult<Item> Create(ItemDTO dto)
        {
            //var nextid = _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1;
            //newItem.Id = nextid;

            //_items.Add(newItem);
            //return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);

            var CreateItem = _itemService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = CreateItem.Id }, CreateItem);


        }

        [HttpPut("{id}")]

        public IActionResult Update(int id,ItemDTO dto)
        {
            //var item = _items.FirstOrDefault(i => i.Id == id);

            //if(item is null)
            //{
            //    return NotFound();
            //}

            //item.Name = updItem.Name;
            //item.Category = updItem.Category;
            //item.Quantity = updItem.Quantity;
            //item.UnitPrice = item.UnitPrice;
            //item.IsAvail = updItem.IsAvail;

            //return NoContent();

            var updatedItem = _itemService.Update(id, dto);
            if (updatedItem == null)
            {
                return NotFound();
            }

            return NoContent();


        }

        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
            //var item = _items.FirstOrDefault(i => i.Id == id);
            //if(item is null)
            //{
            //    return NotFound();
            //}

            //_items.Remove(item);
            //return NoContent();

            var deleted = _itemService.Delete(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
