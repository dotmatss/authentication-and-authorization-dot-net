using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TodoApi.Controllers
{

    [ApiController]
    [Route("api/todo")]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TodoController(AppDbContext db)
        {
            _db = db;
        }

        private int UserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<ActionResult<List<TodoResponse>>> GetAll()
        {
            var todos = await _db.TodoItems
                .Where(t => t.UserId == UserId)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TodoResponse(
                    t.Id, t.Title, t.IsCompleted, t.CreatedAt
                ))
                .ToListAsync();

            return todos;
        }

        [HttpPost]
        public async Task<ActionResult<TodoResponse>> Create(CreateTodoRequest req)
        {
            var todo = new TodoItem
            {
                Title = req.Title,
                UserId = UserId
            };

            await _db.TodoItems.AddAsync(todo);
            await _db.SaveChangesAsync();

            return new TodoResponse(todo.Id, todo.Title, todo.IsCompleted, todo.CreatedAt);
        }
    }
}
