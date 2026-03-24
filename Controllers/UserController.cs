using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using HttpMethodsDemo.Models;

namespace HttpMethodsDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static List<User> users = new()
    {
        new User { Id = 1, Name = "Vanshika", Age = 25 },
        new User { Id = 2, Name = "Rahul", Age = 30 }
    };

    // 🔹 GET - Get all users
    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(users);
    }

    // 🔹 GET by ID
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    // 🔹 POST - Create user
    [HttpPost]
    public IActionResult CreateUser(User user)
    {
        user.Id = users.Max(x => x.Id) + 1;
        users.Add(user);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // 🔹 PUT - Full update
    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, User updatedUser)
    {
        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();

        user.Name = updatedUser.Name;
        user.Age = updatedUser.Age;
        user.IsActive = updatedUser.IsActive;

        return Ok(user);
    }

    // 🔹 PATCH - Partial update
    [HttpPatch("{id}")]
    public IActionResult PatchUser(int id, JsonPatchDocument<User> patchDoc)
    {
        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();

        patchDoc.ApplyTo(user, ModelState);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok(user);
    }

    // 🔹 DELETE - Remove user
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();

        users.Remove(user);
        return NoContent();
    }

    // 🔹 HEAD - Headers only
    [HttpHead]
    public IActionResult HeadUsers()
    {
        return Ok(); // returns headers only
    }

    // 🔹 OPTIONS - Allowed methods
    [HttpOptions]
    public IActionResult GetOptions()
    {
        Response.Headers.Add("Allow", "GET, POST, PUT, PATCH, DELETE, OPTIONS, HEAD");
        return Ok();
    }

    // 🔥 Custom Action - Activate user
    [HttpPost("{id}/activate")]
    public IActionResult ActivateUser(int id)
    {
        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();

        user.IsActive = true;
        return Ok(user);
    }

    // 🔥 Custom Action - Deactivate user
    [HttpPost("{id}/deactivate")]
    public IActionResult DeactivateUser(int id)
    {
        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();

        user.IsActive = false;
        return Ok(user);
    }
}