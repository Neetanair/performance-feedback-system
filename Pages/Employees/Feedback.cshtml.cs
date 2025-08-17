using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace PerformanceFeedback.Pages.Employees
{
    public class FeedbackModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; } // EmployeeId from route

        public void OnGet() { }
    }
}

