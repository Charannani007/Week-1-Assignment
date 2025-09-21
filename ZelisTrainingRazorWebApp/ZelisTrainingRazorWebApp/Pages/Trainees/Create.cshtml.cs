using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Trainees
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Trainee Trainee { get; set; }
        ITrainee trainee = new ADOTrainee();
        public void OnGet()
        {

        }
        public IActionResult OnPost()
        {
            trainee.NewTrainee(Trainee);
            return RedirectToPage("/Trainees/Index");

        }
    }
}
