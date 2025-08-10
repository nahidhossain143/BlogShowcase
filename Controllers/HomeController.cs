using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using PortfolioBlogShowcase.Models;

namespace PortfolioBlogShowcase.Controllers
{
    public class HomeController : Controller
    {
        private static readonly List<Project> Projects = new List<Project>
        {
            new Project{ Id=1, Title="BookLink", ShortDescription="Book exchange platform", Description="A small platform for book exchange, React + Node demo.", Year=2024, Tags = new List<string>{"React","MERN"}, DemoUrl="https://github.com/jnkarim/BookLink" },
            new Project{ Id=2, Title="Movie Libraby", ShortDescription="IMDb type platform", Description="Windows Forms shopping cart with JSON save/load.", Year=2025, Tags = new List<string>{"C#","WinForms"}, DemoUrl="https://github.com/nahidhossain143/MovieLibrary" }
            // add more projects here
        };

        public ActionResult Index()
        {
            return View(Projects);
        }

        public ActionResult Details(int id)
        {
            var p = Projects.FirstOrDefault(x => x.Id == id);
            if (p == null) return HttpNotFound();
            return View(p);
        }
    }
}
