using Microsoft.AspNetCore.Mvc;
using Core.Entities;
using API.DTOs;

namespace API.Controllers;


public class BuggyController : BaseApiController
{
    [HttpGet("notfound")]
    public ActionResult GetNotFoundRequest()
    {
        return NotFound();
    }

    [HttpGet("unauthorized")]
    public IActionResult GetUnauthorized()
    {
        return Unauthorized();
    }

    [HttpGet("badrequest")]

    public IActionResult GetBadRequest()
    {
        return BadRequest("not a good request");
    }

    [HttpGet("internalerror")]

    public IActionResult GetInternalError()
    {
        throw new Exception("this is a test exception");
    }

    [HttpPost("validationerror")]

    public IActionResult GetValidationError(CreatProductDto product)
    {
        return Ok();
    }

}