using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;
namespace ZelisTrainingRazorWebApp.Pages.Trainers
{
    public class DeleteModel : PageModel
    {
        public Trainer Trainer { get; set; }
        ITrainer trainer = new ADOTrainer();
        static int Tid;
        public void OnGet(int tid)
        {
            Tid = tid;
            Trainer = trainer.GetTrainer(tid);
        }

        public IActionResult OnPost()
        {
            trainer.DeleteTrainer(Tid);
            return RedirectToPage("/Trainers/Index");
        }
    }
}
