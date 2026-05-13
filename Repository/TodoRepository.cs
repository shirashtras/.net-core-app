using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class TodoRepository : ITodoRepository
    {

        private static List<TodoItem> _todos = new();
        private static int _counter = 1;

        public List<TodoItem> GetAll()
        {
            return _todos;
        }

        public TodoItem Create(string title)
        {
            var todo = new TodoItem
            {
                Id = _counter++,   
                Title = title,
                IsDone = false
            };

            _todos.Add(todo);
            return todo;
        }

        public bool Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) 
                return false;

            _todos.Remove(todo);
            return true;
        }
    }

}
