using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public interface ITodoRepository
    {
        List<TodoItem> GetAll();
        TodoItem Create(string title);
        bool Delete(int id);

    }
}
