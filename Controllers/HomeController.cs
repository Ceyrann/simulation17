using Microsoft.AspNetCore.Mvc;
using Simulation17.DAL;
using Simulation17.Models;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace Simulation17.Controllers
{
    public class HomeController : Controller
    {
        private LandingDbContext _context{ get; }
        public HomeController(LandingDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Member> team = _context.team.ToList();
            return View(team);
        }
    }
}
