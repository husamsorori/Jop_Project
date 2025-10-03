using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace Job_mvc.Controllers
{
    public class CompanyController : Controller
    {
        private readonly HttpClient _httpClient = new HttpClient();
        Uri URLAPI = new Uri("https://alumniclubsoft.somee.com/api/Companies");// عنوان ال URL API 
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Company>>(URLAPI);
            return View(response);
        }
        public async Task<IActionResult> Create()
        {
            var depart = await GetCountry();
            var deplist = depart.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name,
            }).ToList();
            ViewBag.Country = new SelectList(deplist, "Value", "Text");
            return View();
        }
        // دالة الاضافة POST
        [HttpPost]
        public async Task<IActionResult> Create(Company depart, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                using var content = new MultipartFormDataContent();
                using var fileStream = file.OpenReadStream();
                content.Add(new StreamContent(fileStream), "file", file.FileName);

                var response = await _httpClient.PostAsync("https://alumniclubsoft.somee.com/api/ImageUpload/upload", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);

                    // استخراج الرابط الصحيح وتخزينه
                    depart.Img = jsonResponse.imageUrl.ToString();
                }
            }

            var res = await _httpClient.PostAsJsonAsync(URLAPI, depart);
            if (res.IsSuccessStatusCode)
            {
                return RedirectToAction("Login", "User");
            }

            return View(depart);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var resopns = await _httpClient.GetFromJsonAsync<Company>(URLAPI + "/" + id);
            var countries = await GetCountry();
            ViewBag.Country = new SelectList(countries, "Id", "Name", resopns.CountryId);

            return View(resopns);

        }
        // دالة التعديل PUT
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Company user, IFormFile profileImage)
        {



            // معالجة رفع الصورة الجديدة
            if (profileImage != null && profileImage.Length > 0)
            {
                using var content = new MultipartFormDataContent();
                using var fileStream = profileImage.OpenReadStream();
                content.Add(new StreamContent(fileStream), "file", profileImage.FileName);

                var response = await _httpClient.PostAsync("https://alumniclubsoft.somee.com/api/ImageUpload/upload", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    user.Img = jsonResponse?.imageUrl?.ToString() ?? user.Img; // استخدم القيمة القديمة إذا كانت الجديدة null
                }
            }
            var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

            if (res.IsSuccessStatusCode)
            {
                var data = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<Company>(data);

                if (user != null)
                {
                    return RedirectToAction("Index", "Home");
                }

            }


            return View(res);
        }
        // دالة الحذف Delete
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<Company>(URLAPI + "/" + id);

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


        public async Task<List<Country>> GetCountry()
        {
            var dep = await _httpClient.GetStringAsync("https://alumniclubsoft.somee.com/api/Countries");
            return JsonConvert.DeserializeObject<List<Country>>(dep);
        }

    }
}
