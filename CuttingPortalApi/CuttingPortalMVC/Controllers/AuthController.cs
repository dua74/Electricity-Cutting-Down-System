

using CuttingPortalMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Json; 
namespace CuttingPortalMVC.Controllers
{
    public class AuthController : Controller
    {
        
        private readonly IHttpClientFactory _clientFactory;

        public AuthController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("MasterPage", "Home");
            }
            return View(); 
        }

        
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {

                return View(model);
            }

            var client = _clientFactory.CreateClient("PortalApi");

            var response = await client.PostAsJsonAsync("auth/login", new
            {
                username = model.Username,
                password = model.Password
            });

            if (response.IsSuccessStatusCode)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Username), 
                };

                var claimsIdentity = new ClaimsIdentity(
                    claims, "CookieAuth"); 
                var authProperties = new AuthenticationProperties
                {
                   
                    IsPersistent = model.RememberMe 
                };

                await HttpContext.SignInAsync(
                    "CookieAuth",
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return RedirectToAction("MasterPage", "Home");
            }
            else
            {
            
                ModelState.AddModelError(string.Empty, "اسم المستخدم أو كلمة المرور غير صحيحة.");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login", "Auth");
        }
    }
}