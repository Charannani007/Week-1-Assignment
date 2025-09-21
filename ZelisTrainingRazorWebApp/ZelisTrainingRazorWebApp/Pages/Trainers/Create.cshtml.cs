using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Trainers
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Trainer Trainer { get; set; }

        ITrainer trainer = new ADOTrainer();
        public void OnGet()
        {
        }

        public IActionResult onPost()
        {
            trainer.NewTrainer(Trainer);
            return RedirectToPage("/Trainers/Index");
        }
    }
}
