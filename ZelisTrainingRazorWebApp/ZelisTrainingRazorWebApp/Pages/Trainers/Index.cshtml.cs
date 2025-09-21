using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Trainers
{
    public class IndexModel : PageModel
    {
        public List<Trainer> Trainer = new List<Trainer>();
        ITrainer trainer = new ADOTrainer();
        public void OnGet()
        {
            Trainer = trainer.GetAllTrainers();
        }
    }
}
