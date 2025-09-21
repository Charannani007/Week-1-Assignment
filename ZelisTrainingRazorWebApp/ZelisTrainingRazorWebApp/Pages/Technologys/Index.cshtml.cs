using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Technologys
{
    public class IndexModel : PageModel
    {
        public List<Technology> Technology = new List<Technology>();
        ITechnology techRepo = new ADOTechnology();
        public void OnGet()
        {
            Technology = techRepo.GetAllTechnologies();
        }
    }
}
