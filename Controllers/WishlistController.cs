using Microsoft.AspNetCore.Mvc;
using SampleWishlistCRUDAPI.Data;
using SampleWishlistCRUDAPI.DTOs;
using SampleWishlistCRUDAPI.Models;
namespace SampleWishlistCRUDAPI.Controllers
{
    [ApiController]
    [Route("api/wishlist")]
    public class WishlistController : ControllerBase
    {
        // 1. Create a wishlist item
        [HttpPost]
        public IActionResult Create([FromBody] CreateWishlistDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Gift))
            {
                return BadRequest(new { error = "Gift is required." });
            }

            var item = new WishlistItem
            {
                Gift = dto.Gift,
                Like = dto.Like
            };

            WishlistRepository.Create(item);

            return CreatedAtAction(
                nameof(GetById),
                new { id = item.Id },
                item
            );
        }

        // 2. Get all wishlist items
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(WishlistRepository.GetAll());
        }

        // 3. Get single wishlist item by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = WishlistRepository.GetById(id);

            if (item == null)
            {
                return NotFound(new { error = "Wishlist item not found." });
            }

            return Ok(item);
        }

        // 4. Update wishlist item
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateWishlistDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Gift))
            {
                return BadRequest(new { error = "Gift is required." });
            }

            var item = WishlistRepository.GetById(id);

            if (item == null)
            {
                return NotFound(new { error = "Wishlist item not found." });
            }

            item.Gift = dto.Gift;
            item.Like = dto.Like;

            return Ok(item);
        }

        // 5. Delete wishlist item
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = WishlistRepository.Delete(id);

            if (!deleted)
            {
                return NotFound(new { error = "Wishlist item not found." });
            }

            return Ok(new { message = "Wishlist item deleted successfully." });
        }
    }
}
