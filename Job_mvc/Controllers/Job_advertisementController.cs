using System.Reflection.PortableExecutable;
using System.Text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace Job_mvc.Controllers
{
    public class Job_advertisementController : Controller
    {
        private readonly HttpClient _httpClient = new HttpClient();
        Uri URLAPI = new Uri("https://localhost:7201/api/Job_advertisement");
        Uri URLAPI1 = new Uri("https://localhost:7201/api/EnhancedJobRecommendation/recommend");
        private readonly string JobsApiUrl = "https://localhost:7201/api/Job_advertisement";
        public async Task<IActionResult> Index2()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Job_advertisement>>(URLAPI);
            return View(response);
        }
        public async Task<IActionResult> Index3()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                // يمكنك إما إعادة عرض بدون بيانات أو إعادة توجيه للصفحة الرئيسية
                return RedirectToAction("Login", "Account");
            }

            string apiUrl = "https://localhost:7201/api/Job_advertisement";
            var response = await _httpClient.GetFromJsonAsync<List<Job_advertisement>>(apiUrl);

            // تصفية النتائج بناءً على userId
            response = response.Where(j => j.CompanyId == userId.Value).ToList();
            Console.WriteLine($"تم فلترة البيانات حسب UserID: {userId.Value}");

            return View(response);
        }
        //public async Task<IActionResult> Index3(int? CompanyId)
        //{
        //    var userId = HttpContext.Session.GetInt32("UserID");
        //    string apiUrl = "https://localhost:7201/api/Job_advertisement";
        //    var response = await _httpClient.GetFromJsonAsync<List<Job_advertisement>>(apiUrl);


        //    if (CompanyId.HasValue)
        //    {
        //        response = response.Where(j => j.CompanyId == CompanyId.Value).ToList();
        //        Console.WriteLine($"تم فلترة البيانات حسب CompanyId: {CompanyId.Value}");
        //    }

        //    return View(response);
        //}

        public async Task<IActionResult> Index1()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            string apiUrl1 = "https://localhost:7201/api/EnhancedJobRecommendation/recommend";

            var response = await _httpClient.GetFromJsonAsync<List<JobRecommendationResponse>>(apiUrl1 + "/" + userId);
            return View(response);
        }
        public async Task<IActionResult> GetCompanyName(int companyId)
        {
            try
            {
                var company = await _httpClient.GetFromJsonAsync<Company>($"https://alumniclubsoft.somee.com/api/Companies/{companyId}");
                return Content(company?.Name_Company ?? "غير معروف");
            }
            catch
            {
                return Content("غير معروف");
            }
        }
        public async Task<IActionResult> GetCountryName(int countryId)
        {
            try
            {
                if (countryId <= 0)
                    return Content("غير معروف11");

                var country = await _httpClient.GetFromJsonAsync<Country>($"https://alumniclubsoft.somee.com/api/Countries/{countryId}");

                // تحقق إضافي من وجود البيانات
                if (country == null || string.IsNullOrEmpty(country.Name))
                    return Content("غير معروف");

                return Content(country.Name);
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ للتصحيح
                return Content("غير معروف");
            }
        }


        public async Task<List<Country>> GetCountry()
        {
            var dep = await _httpClient.GetStringAsync("https://alumniclubsoft.somee.com/api/Countries");
            return JsonConvert.DeserializeObject<List<Country>>(dep);
        }

        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserID"); // الحصول على معرف المستخدم من الجلسة

            var model = new Job_advertisement
            {
                CompanyId = userId.Value // تعيين القيمة للحقل CompanyId
            };

            var depart = await GetCountry();
            var deplist = depart.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name,
            }).ToList();
            ViewBag.Country = new SelectList(deplist, "Value", "Text");

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(Job_advertisement depart)
        {
            // الحصول على UserID من الجلسة
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return RedirectToAction("Login"); // أو معالجة أخرى
            }

            // تعيين CompanyId من الجلسة
            depart.CompanyId = userId.Value;
            depart.Works_FileId = 2;

            if (ModelState.IsValid)
            {
                var res = await _httpClient.PostAsJsonAsync(URLAPI, depart);

                if (res.IsSuccessStatusCode)
                {
                    var dat = await res.Content.ReadAsStringAsync();
                    var datuser = JsonConvert.DeserializeObject<Job_advertisement>(dat);

                    if (datuser != null)
                    {
                        return RedirectToAction(nameof(Index3));
                    }
                }
            }

            // إذا فشلت العملية، إعادة تعيين ViewBag وإعادة النموذج
            var countries = await GetCountry();
            ViewBag.Country = new SelectList(countries.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }), "Value", "Text");

            return View(depart);
        }
        //[HttpPost]
        //public async Task<IActionResult> Create(Job_advertisement depart)
        //{
        //    var res = await _httpClient.PostAsJsonAsync(URLAPI, depart);
        //    if (res.IsSuccessStatusCode)
        //    {
        //        var dat = await res.Content.ReadAsStringAsync();
        //        var datuser = JsonConvert.DeserializeObject<Job_advertisement>(dat);
        //        if (datuser != null)
        //        {
        //            return RedirectToAction(nameof(Index3));

        //        }

        //    }
        //    return View(res);
        //}

        public async Task<IActionResult> Edit(int id)
        {
            var resopns = await _httpClient.GetFromJsonAsync<Job_advertisement>(URLAPI + "/" + id);
            var countries = await GetCountry();
            ViewBag.Country = new SelectList(countries, "Id", "Name", resopns.CountryId);

            return View(resopns);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Job_advertisement user)
        {


            var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

            if (res.IsSuccessStatusCode)
            {
                var data = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<Job_advertisement>(data);

                if (user != null)
                {
                    return RedirectToAction(nameof(Index3));
                }

            }


            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<Job_advertisement>(URLAPI + "/" + id);

            return View(response);
        }
        public async Task<IActionResult> Delete1(int id)
        {
            var response = await _httpClient.DeleteAsync(URLAPI + "/" + id);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index3));
            }
            return View(response);
        }

        //public async Task<IActionResult> Accepted(int? Id)
        //{
        //    var response = await _httpClient.GetFromJsonAsync<Job_advertisement>(URLAPI + "/" + Id);

        //    return View(response);

        //}

    }
}
