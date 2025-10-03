using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Job_mvc.Controllers
{
    public class MassageController : Controller
    {
        private readonly HttpClient _httpClient = new HttpClient();
        Uri URLAPI = new Uri("https://localhost:7201/api/Messages\r\n");

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Message>>(URLAPI);
            return View(response);
        }

        public IActionResult Create()
        {
            return View();
        }




        [HttpPost]
        public async Task<IActionResult> Create(Message depart)
        {
            var res = await _httpClient.PostAsJsonAsync(URLAPI, depart);
            if (res.IsSuccessStatusCode)
            {
                var dat = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<Message>(dat);
                if (datuser != null)
                {
                    return RedirectToAction(nameof(Index));

                }

            }
            return View(res);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var resopns = await _httpClient.GetFromJsonAsync<Message>(URLAPI + "/" + id);
            return View(resopns);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Message user)
        {
            var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

            if (res.IsSuccessStatusCode)
            {
                var data = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<Message>(data);

                if (user != null)
                {
                    return RedirectToAction(nameof(Index));
                }

            }


            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<Message>(URLAPI + "/" + id);

            return View(response);
        }
        public async Task<IActionResult> Delete1(int id)
        {
            var response = await _httpClient.DeleteAsync(URLAPI + "/" + id);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(response);
        }

    }
}
