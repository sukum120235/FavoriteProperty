using FavoriteProperty.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/favorites")]
public class FavoritesController : ControllerBase
{
    [HttpGet("{userId}")]
    public IActionResult Get(string userId)
    {
        return Ok(FavoriteStore.Get(userId));
    }

    [HttpPost("toggle")]
    public IActionResult Toggle(string userId, string propertyId)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest("User is required");

        var fav = FavoriteStore.Toggle(userId, propertyId);
        return Ok(new { favorite = fav });
    }
}
