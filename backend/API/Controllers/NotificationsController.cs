
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class NotificationsController(
    IGenericRepository<Notifications> repo) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult> GetNotifications()
    {
        return Ok(await repo.ListAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Notifications>> GetNotification(int id)
    {
        var notification = await repo.GetByIdAsync(id);

        if (notification == null)
            return NotFound();

        return Ok(notification);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateNotification(
        int id, Notification notification)
    {
        if (id != notification.Id)
            return BadRequest("Notification ID mismatch");

        if (!repo.Exists(id))
            return NotFound();

        repo.Update(notification);

        if (await repo.SaveAllAsync())
            return NoContent();

        return BadRequest("Problem updating notification");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        var notification = await repo.GetByIdAsync(id);

        if (notification == null)
            return NotFound();

        repo.Remove(notification);

        if (await repo.SaveAllAsync())
            return NoContent();

        return BadRequest("Problem deleting notification");
    }
}
