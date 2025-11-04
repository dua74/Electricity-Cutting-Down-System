using System.Diagnostics;
using CuttingPortalMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace CuttingPortalMVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public HomeController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> MasterPage()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(IncidentSearchViewModel model)
        {
            var client = _clientFactory.CreateClient("PortalApi");

            var response = await client.PostAsJsonAsync("incidents/search", model);

            if (response.IsSuccessStatusCode)
            {
                var results = await response.Content.ReadFromJsonAsync<List<IncidentSearchResultViewModel>>();

                ViewBag.SearchResults = results;
            }
            else
            {
                ViewBag.SearchError = "›‘· «·»ÕÀ: ·„ Ì „ﬂ‰ «·‰Ÿ«„ „‰ «·Ê’Ê· ·‰ «∆Ã.";
            }

            return View("MasterPage", model);
        }

        [HttpPost]
        public async Task<IActionResult> AddManual(AddManualIncidentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("MasterPage");
            }

            var client = _clientFactory.CreateClient("PortalApi");

            var response = await client.PostAsJsonAsync("incidents/manual", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = $" „ ≈‰‘«¡ «· –ﬂ—… «·ÌœÊÌ… »—ﬁ„ {model.Incident_ID} »‰Ã«Õ.";
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = $"›‘· ≈÷«›… «· –ﬂ—… «·ÌœÊÌ…: {error}";
            }

            return RedirectToAction("MasterPage");
        }



        public async Task<IActionResult> IgnoredIncidents()
        {
            var client = _clientFactory.CreateClient("PortalApi");
            var response = await client.GetAsync("incidents/ignored");

            if (response.IsSuccessStatusCode)
            {
                var ignoredList = await response.Content.ReadFromJsonAsync<List<IgnoredIncidentViewModel>>();
                return View("IgnoredIncidents", ignoredList);
            }

            ViewBag.Error = "›‘· ›Ì  Õ„Ì· ﬁ«∆„… «·ÕÊ«œÀ «·„ Ã«Â·….";
            return View(new List<IgnoredIncidentViewModel>());
        }

        [HttpPost]
        public async Task<IActionResult> DeleteIgnored(int key)
        {
            var client = _clientFactory.CreateClient("PortalApi");
            var response = await client.DeleteAsync($"incidents/ignored/{key}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = " „ „”Õ «· –ﬂ—… «·„ Ã«Â·… »‰Ã«Õ.";
            }
            else
            {
                TempData["ErrorMessage"] = "›‘· „”Õ «· –ﬂ—… «·„ Ã«Â·….";
            }

            return RedirectToAction("IgnoredIncidents");
        }
    }
}
