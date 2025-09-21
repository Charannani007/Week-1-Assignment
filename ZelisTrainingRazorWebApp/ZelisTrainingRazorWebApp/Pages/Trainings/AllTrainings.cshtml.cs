using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;
using System.Collections.Generic;

namespace ZelisTrainingRazorWebApp.Pages.Trainings
{
    public class TrainerTrainingModel : PageModel
    {
        [BindProperty]
        public int TrainerIdInput { get; set; }

        public List<Training> Trainings { get; set; } = new List<Training>();

        ITraining trainingRepo = new ADOTraining();

        public void OnGet()
        {
           
        }

        public void OnPost()
        {
            if (TrainerIdInput > 0)
            {
                Trainings = trainingRepo.GetAllTechnologiesInTraining(TrainerIdInput);
            }
        }
    }
}
