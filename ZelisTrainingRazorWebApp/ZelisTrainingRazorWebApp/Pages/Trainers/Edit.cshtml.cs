using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Trainers
{
    public class EditModel : PageModel
    {
        [BindProperty]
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
            trainer.UpdaterTrainer(Tid, Trainer);   
            return RedirectToPage("/Trainers/Index");
        }
    }
}
