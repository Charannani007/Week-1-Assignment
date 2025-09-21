using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Technologys
{
    public class DeleteModel : PageModel
    {
        
        public Technology Technology { get; set; }
        ITechnology techRepo = new ADOTechnology();
        static int empid;
        public void OnGet(int eid)
        {
            empid=eid;
            Technology = techRepo.GetTechnology(eid);
        }

        public IActionResult OnPost()
        {
            techRepo.DeleteTechnology(empid);
            return RedirectToPage("/Technologys/Index");
        }
    }
}
