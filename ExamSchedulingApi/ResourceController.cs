using ExamBooking.BusinessLogic;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly ResourceManager _resourceManager;

    public ResourcesController(ResourceManager resourceManager)
    {
        _resourceManager = resourceManager;
    }

    // [HttpGet]
    // public IActionResult GetAllResources()
    // {
    //     return Ok(_resourceManager.GetAllResources());
    // }

    [HttpGet("rooms/available")]
    public IActionResult GetAvailableRooms(DateTime start, DateTime end)
    {
        return Ok(_resourceManager.GetAvailableRooms(start, end));
    }

    // [HttpPost]
    // public IActionResult CreateResource([FromBody] ResourceRequest request)
    // {
    //     Resource resource = request.Type switch
    //     {
    //         "Room" => new ExaminationRoom(request.
    //             request.Name, request.Category, 
    //             request.Capacity ?? 0, request.ExpiryDate),
    //         _ => new GenericResource(
    //             request.Name, request.Type, 
    //             request.Quantity, request.Category, 
    //             request.ExpiryDate)
    //     };

    //     _resourceManager.AddResource(resource, request.TeacherId);
    //     return CreatedAtAction(nameof(GetResource), new { id = resource.ResourceID }, resource);
    // }

    [HttpPut("{id}")]
    public IActionResult UpdateResource(int id, [FromBody] ResourceRequest request)
    {
        var resource = _resourceManager.GetResourceById(id);
        if (resource == null) return NotFound();

        resource.Name = request.Name;
        resource.Quantity = request.Quantity;
        resource.IsAvailable = request.IsAvailable;
        resource.ExpiryDate = request.ExpiryDate;

        if (resource is ExaminationRoom room && request.Capacity.HasValue)
            room.Capacity = request.Capacity.Value;

        _resourceManager.UpdateResource(resource);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteResource(int id)
    {
        bool deleted = _resourceManager.RemoveResource(id);
        return deleted ? NoContent() : NotFound();
    }
}

public record ResourceRequest(
    string Name, string Type, string Category,
    int Quantity, bool IsAvailable, DateTime ExpiryDate,
    int TeacherId, int? Capacity = null);