using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Trainers
{
    public class DetailsModel : PageModel
    {
        public Trainer Trainer { get; set; }
        ITrainer trainer = new ADOTrainer();
        public void OnGet(int tid)
        {
            Trainer = trainer.GetTrainer(tid);
        }
    }
}
