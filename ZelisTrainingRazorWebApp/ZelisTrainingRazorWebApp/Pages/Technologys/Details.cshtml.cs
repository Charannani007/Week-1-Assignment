using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Technologys
{
    public class DetailsModel : PageModel
    {
        ITechnology techRepo = new ADOTechnology();
        public Technology Technology { get; set; }
        public void OnGet(int tid)
        {
            Technology = techRepo.GetTechnology(tid);
           
        }
    }
}
