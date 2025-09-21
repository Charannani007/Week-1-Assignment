using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;
namespace ZelisTrainingRazorWebApp.Pages.Trainings
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Training Training { get; set; }
        ITraining tRepo = new ADOTraining();
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            tRepo.NewTraining(Training);
            return RedirectToPage("/Trainings/Index");
        }
    }
}
