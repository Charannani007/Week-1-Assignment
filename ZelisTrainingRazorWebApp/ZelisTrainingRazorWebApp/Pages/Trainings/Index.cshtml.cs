using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Trainings
{
    public class IndexModel : PageModel
    {
        public Training Training { get; set; }
        public List<Training> training = new List<Training>();
        ITraining tRepo = new ADOTraining();
        public void OnGet()
        {
            training = tRepo.GetAllTrainings();

        }
    }
}
