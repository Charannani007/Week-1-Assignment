using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Technologys
{
    public class TrainerTechnologyModel : PageModel
    {
        [BindProperty]
        public int TrainerIdInput { get; set; } 

        public List<Technology> Technology { get; set; } = new List<Technology>();

        ITraining trainingRepo = new ADOTraining(); 

        public void OnGet()
        {
            
        }

        public void OnPost()
        {
            if (TrainerIdInput > 0)
            {
                Technology = trainingRepo.GetAllTechnologiesByTrainer(TrainerIdInput);
            }
        }
    }
}
