using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TodoService:ITodoService
    {
        private readonly ITodoRepository _todoRepository;

        public TodoService(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public List<TodoItem> GetAllTodos()
        {
            return _todoRepository.GetAll();
        }

        public TodoItem CreateNewTodo(string title)
        {
            return _todoRepository.Create(title);
        }

        public bool DeleteTodo(int id)
        {
            return _todoRepository.Delete(id);
        }
    }

}
