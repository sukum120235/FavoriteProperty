using FavoriteProperty.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/properties")]
public class PropertiesController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var result = PropertyStore.Properties
            .OrderBy(p => p.Title)
            .ToList();
        return Ok(result);
    }
}
