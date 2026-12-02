using Blue.Hammerhead.Data;
using Blue.Hammerhead.Domain.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Blue.Hammerhead.Api
{
    [ApiController]
    [Route("[controller]")]
    public class CatalogController : ControllerBase
    {
        private readonly StoreContext _db;

        public CatalogController(StoreContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var items = _db.Items
                .Include(item => item.Ratings)
                .ToList();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            var item = _db.Items
                .Include(item => item.Ratings)
                .FirstOrDefault(item => item.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPost]
        public IActionResult Post(Item item)
        {
            _db.Items.Add(item);
            _db.SaveChanges();

            return Ok(item);
        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, Item item)
        {
            var existingItem = _db.Items.Find(id);

            if (existingItem == null)
            {
                return NotFound();
            }

            existingItem.Name = item.Name;
            existingItem.Description = item.Description;
            existingItem.Brand = item.Brand;
            existingItem.Price = item.Price;

            _db.SaveChanges();

            return Ok(existingItem);
        }

        [HttpDelete("{id:int}")]
        [Authorize("delete:catalog")]
        public IActionResult Delete(int id)
        {
            var item = _db.Items.Find(id);

            if (item == null)
            {
                return NotFound();
            }

            _db.Items.Remove(item);
            _db.SaveChanges();

            return Ok();
        }

        [HttpPost("{id:int}/ratings")]
        public IActionResult PostRating(int id, Rating rating)
        {
            var item = _db.Items
                .Include(item => item.Ratings)
                .FirstOrDefault(item => item.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            item.Ratings.Add(rating);
            _db.SaveChanges();

            return Ok(rating);
        }
    }
}