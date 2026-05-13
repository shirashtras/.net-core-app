using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface ITodoService
    {
        List<TodoItem> GetAllTodos();
        TodoItem CreateNewTodo(string title);
        bool DeleteTodo(int id);
    }
}
