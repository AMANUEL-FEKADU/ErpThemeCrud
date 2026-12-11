using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ErpThemeCrud.Models;

namespace ErpThemeCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        public static readonly List<Item> _items = new()
        {
            new Item{Id=1, Name="Iphone 16max", Category="Electronics",UnitPrice=80346.40m,Quantity=20,IsAvail=true},
             new Item { Id = 2, Name = "Kind Size Bed", Category = "Home Items", UnitPrice = 50199.50m, Quantity = 12, IsAvail = true },
            new Item { Id = 3, Name = "Soap", Category = "Detergent", UnitPrice = 650.00m, Quantity = 0, IsAvail = false }
        };

        [HttpGet]

        public ActionResult<List<Item>> GetAll()
        {
            return (_items);
        }


        [HttpGet("{id}")]
        public ActionResult<Item> GetById(int id)
        {
            var item = _items.FirstOrDefault(p => p.Id == id);
            if(item is null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]

        public ActionResult<Item> Create(Item newItem)
        {
            var nextid = _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1;
            newItem.Id = nextid;

            _items.Add(newItem);

            return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
        }


    }
}
