using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaskManagementApp.Data;
using TaskManagementApp.Models;

namespace TaskManagementApp.Pages.ToDoTasks
{
    public class IndexModel : PageModel
    {
        private readonly TaskManagementApp.Data.TaskManagementAppContext _context;

        public IndexModel(TaskManagementApp.Data.TaskManagementAppContext context)
        {
            _context = context;
        }

        public IList<ToDoTask> ToDoTask { get;set; } = default!;

        public async Task OnGetAsync()
        {
            ToDoTask = await _context.ToDoTask.ToListAsync();
        }
    }
}
