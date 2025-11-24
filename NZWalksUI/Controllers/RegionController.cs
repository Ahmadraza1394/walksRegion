using Microsoft.AspNetCore.Mvc;
using NZWalksUI.Models;
using NZWalksUI.Models.DTO;
using System.Text;
using System.Text.Json;

namespace NZWalksUI.Controllers
{
    public class RegionController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        public RegionController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            List<RegionDto> response = new List<RegionDto>();
            try
            {
                var client = httpClientFactory.CreateClient();
                var httpResponseMessage = await client.GetAsync("https://localhost:7159/api/regions");
                httpResponseMessage.EnsureSuccessStatusCode();
                response.AddRange(await httpResponseMessage.Content.ReadFromJsonAsync<IEnumerable<RegionDto>>());

            }
            catch (Exception)
            {

                throw;
            }

            //Get all regions from the web api
            return View(response);
        }

        //Get particular page to add region using view
        [HttpGet]
        public IActionResult Add()
        {
            return View();

        }
        //Post region to the web api
        [HttpPost]
        public async Task<IActionResult> Add(AddRegionViewModel model)
        {

            var client = httpClientFactory.CreateClient();
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("https://localhost:7159/api/regions"),
                Content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")
            };

            var HttpResponseMessage = await client.SendAsync(httpRequestMessage);
            HttpResponseMessage.EnsureSuccessStatusCode();

            var response = await HttpResponseMessage.Content.ReadFromJsonAsync<RegionDto>();

            if (response != null)
            {
                return RedirectToAction("Index", "Region");
            }
            return View();
        }

        //Get particular region to update
        [HttpGet]
        public async Task<IActionResult> Edit(Guid Id)
        {

            var client = httpClientFactory.CreateClient();
            var response = await client.GetFromJsonAsync<RegionDto>($"https://localhost:7159/api/regions/{Id.ToString()}");

            if (response is not null)
            {
                return View(response);
            }


            return View(null);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RegionDto request)
        {
            var client = httpClientFactory.CreateClient();
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri($"https://localhost:7159/api/regions/{request.Id}"),
                Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
            };
            var HttpResponseMessage = await client.SendAsync(httpRequestMessage);
            HttpResponseMessage.EnsureSuccessStatusCode();
            var response = await HttpResponseMessage.Content.ReadFromJsonAsync<RegionDto>();
            if (response != null)
            {
                return RedirectToAction("Edit", "Region");
            }
            return View();

        }



        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var client = httpClientFactory.CreateClient();
                var httpResponse = await client.DeleteAsync($"https://localhost:7159/api/regions/{id}");
                httpResponse.EnsureSuccessStatusCode();
                return RedirectToAction("Index");
            }
            catch (HttpRequestException ex)
            {
                // log ex
                TempData["Error"] = "Could not delete the region. It may not exist.";
                return RedirectToAction("Index");
            }
        }






    }
}
