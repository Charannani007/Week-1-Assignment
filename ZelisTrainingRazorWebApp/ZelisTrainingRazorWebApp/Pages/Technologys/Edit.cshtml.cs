using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Technologys
{
  
    public class EditModel : PageModel
    {
        [BindProperty]
        public Technology Technology { get; set; }
        static int tempid;
        ITechnology techRepo = new ADOTechnology();
        public void OnGet(int tid)
        {
            tempid = tid;
            Technology = techRepo.GetTechnology(tid);
        }

        public IActionResult OnPost()
        {
            techRepo.UpdateTechnology(tempid, Technology);
            return RedirectToPage("/Technologys/Index");
        }
    }
}
