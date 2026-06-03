using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Simulation17.Areas.AdminPanel.ViewModel;
using Simulation17.DAL;
using Simulation17.Models;

namespace Simulation17.Areas.AdminPanel.Controllers
{
    [Authorize(Roles="Admin,SuperAdmin")]
    [Area("AdminPanel")]
    public class MemberController : Controller
    {
        private LandingDbContext _context { get; }
        public MemberController(LandingDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.team);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if (!ModelState.IsValid)
            {
                return View(createVM);
            }
            Member newMember = new Member
            {
                imageURL = createVM.imageURL,
                FullName = createVM.FullName,
                Profession = createVM.Profession,
                Description = createVM.Description
            };
            await _context.AddAsync(newMember);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int? Id)
        {
            if (Id == null)
            {
                return BadRequest();
            }
            Member existMember = _context.team.Where(m => !m.IsDeleted).FirstOrDefault(m => m.Id == Id);
            if (existMember == null)
            {
                return NotFound();
            }
            return View(existMember);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? Id, Member member)
        {
            if (Id == null)
            {
                return BadRequest();
            }
            Member existMember = _context.team.Where(m => !m.IsDeleted).FirstOrDefault(m => m.Id == Id);
            if (existMember == null)
            {
                return NotFound();
            }
            existMember.FullName = member.FullName;
            if (_context.team.Any(m => m.FullName == member.FullName))
            {
                ModelState.AddModelError("FullName", "This FullName is already exist.");
                return View();
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? Id)
        {
            if (Id == null)
            {
                return BadRequest();
            }
            Member existMember = _context.team.Where(m => !m.IsDeleted).FirstOrDefault(m => m.Id == Id);
            if (existMember == null)
            {
                return NotFound();
            }
            existMember.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
