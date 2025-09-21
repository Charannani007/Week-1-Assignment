using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;
namespace ZelisTrainingRazorWebApp.Pages.Trainees
{
    public class IndexModel : PageModel
    {
        public List<Trainee> trainee = new List<Trainee>();
        public Trainee Trainee { get; set; }
        ITrainee tRepo = new ADOTrainee();
        public void OnGet()
        {
            trainee = tRepo.GetAllTrainees();
        }
    }
}
