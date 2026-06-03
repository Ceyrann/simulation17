using Microsoft.AspNetCore.Identity;

namespace Simulation17.Areas.AdminPanel.ViewModel
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
        public bool IsActivated  { get; set; }
    }
}
