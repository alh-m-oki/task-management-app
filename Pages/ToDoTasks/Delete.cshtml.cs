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
    public class DeleteModel : PageModel
    {
        private readonly TaskManagementApp.Data.TaskManagementAppContext _context;

        public DeleteModel(TaskManagementApp.Data.TaskManagementAppContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ToDoTask ToDoTask { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var todotask = await _context.ToDoTask.FirstOrDefaultAsync(m => m.Id == id);

            if (todotask == null)
            {
                return NotFound();
            }
            else
            {
                ToDoTask = todotask;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var todotask = await _context.ToDoTask.FindAsync(id);
            if (todotask != null)
            {
                ToDoTask = todotask;
                _context.ToDoTask.Remove(ToDoTask);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
