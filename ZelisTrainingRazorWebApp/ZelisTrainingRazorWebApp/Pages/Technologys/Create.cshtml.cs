using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingRazorWebApp.Pages.Technologys
{
    
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Technology Technology { get; set; }
        ITechnology techRepo = new ADOTechnology();
        public void OnGet()
        {

        }
        public IActionResult OnPost()
        {
            techRepo.NewTechnology(Technology);
            return RedirectToPage("/Technologys/Index");
        }
    }
}
