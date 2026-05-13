using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Services;
using System.Xml.Linq;


namespace Todo_List.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }


        [HttpGet]
        [Route("GetAll")]
        public ActionResult GetAllTodos()
        {
            Log.Information("GetAllTodos was called");
            var res = _todoService.GetAllTodos();
            return Ok(res);
        }

        [HttpPost]
        public ActionResult CreateNewToDo(string title)
        {
            Log.Information("CreateNewToDo called with Title={Title}", title);
            var res = _todoService.CreateNewTodo(title);
            return Ok(res);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteToDo(int id)
        {
            Log.Information("DeleteToDo called with Id={Id}", id);

            var res = _todoService.DeleteTodo(id);

            if (!res)
            {
                Log.Error("Delete failed. Todo with Id={Id} not found", id);
                return NotFound("Todo not found");
            }

            return Ok("Deleted");
        }



    }
}
