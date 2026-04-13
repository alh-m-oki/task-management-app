using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagementApp.Data;
using TaskManagementApp.Models;

namespace TaskManagementApp.Pages.ToDoTasks
{
    public class CreateModel : PageModel
    {
        private readonly TaskManagementApp.Data.TaskManagementAppContext _context;

        public CreateModel(TaskManagementApp.Data.TaskManagementAppContext context)
        {
            _context = context;
        }

        //public SelectList statusList { get; set; } = new SelectList(new string[] { "a", "b", "c" });

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public ToDoTask ToDoTask { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            ToDoTask.ExpirationDate = ToDoTask.ExpirationDate.ToUniversalTime().AddHours(9);
            ToDoTask.CreationDate = DateTime.UtcNow.AddHours(9);

            _context.ToDoTask.Add(ToDoTask);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
