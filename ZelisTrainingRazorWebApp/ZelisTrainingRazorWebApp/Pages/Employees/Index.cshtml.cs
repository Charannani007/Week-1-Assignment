using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;
namespace ZelisTrainingRazorWebApp.Pages.Employees
{
    public class IndexModel : PageModel
    {
        public List<Employee> emp = new List<Employee>();
        IEmployee empRepo = new ADOEmployee();

        public void OnGet()
        {
            emp = empRepo.GetAllEmployees();
        }
    }
}
