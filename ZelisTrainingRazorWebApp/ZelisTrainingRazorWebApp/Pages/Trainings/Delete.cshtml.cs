using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Trainings
{
    public class DeleteModel : PageModel
    {
        public Training Training { get; set; }
        ITraining tRepo = new ADOTraining();
        static int Tid;
        public void OnGet(int tid)
        {
            Tid = tid;
            Training = tRepo.GetTraining(tid);
        }

        public IActionResult OnPost()
        {
            tRepo.DeleteTraining(Tid);
            return RedirectToPage("/Trainings/Index");
        }
    }
}
