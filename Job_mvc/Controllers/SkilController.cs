using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Job_mvc.Controllers
{
    public class SkilController : Controller
    {
        private readonly string URLAP;

        public SkilController(IConfiguration configuration)
        {
            URLAP = configuration["AppSettings:URLAP"];
        }
        private readonly HttpClient _httpClient = new HttpClient();
        Uri URLAPI = new Uri("https://localhost:7201/api/Skils");


        //public async Task<IActionResult> Index()
        //{
        //    var response = await _httpClient.GetFromJsonAsync<List<Skil>>(URLAPI);
        //    return View(response);
        //}

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserID"); // الحصول على معرف المستخدم من الجلسة
            if (userId == null)
            {
                TempData["msg"] = "لم يتم العثور على المستخدم!";
                return RedirectToAction("Login", "Account");
            }

            // استدعاء API لجلب المهارات المرتبطة بالمستخدم فقط
            var response = await _httpClient.GetFromJsonAsync<List<Skil>>(URLAP + "/Skils/user/" + userId);

            return View(response);
        }

        public IActionResult Create(int userId)
        {
            ViewBag.UserId = userId;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Skil depart, int userId)
        {
            if (!ModelState.IsValid)
            {
                TempData["msg"] = "البيانات غير صحيحة!";
                return View(depart);
            }

            var res = await _httpClient.PostAsJsonAsync(URLAP + "/Skils", depart);
            if (res.IsSuccessStatusCode)
            {
                var dat = await res.Content.ReadAsStringAsync();
                var datSkill = JsonConvert.DeserializeObject<Skil>(dat);

                if (datSkill != null)
                {
                    // إضافة العلاقة بين المستخدم والمهارة في API
                    var skai_us = new Skai_us
                    {
                        SearcherId = userId,
                        SkilId = datSkill.Id
                    };

                    var resRelation = await _httpClient.PostAsJsonAsync(URLAP + "/Skai_us", skai_us);
                    if (resRelation.IsSuccessStatusCode)
                    {
                        TempData["msg"] = "تمت إضافة المهارة وربطها بالمستخدم بنجاح!";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            TempData["msg"] = "حدث خطأ أثناء إضافة المهارة!";
            return View(depart);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var resopns = await _httpClient.GetFromJsonAsync<Skil>(URLAPI + "/" + id);
            return View(resopns);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Skil user)
        {
            var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

            if (res.IsSuccessStatusCode)
            {
                var data = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<Skil>(data);

                if (user != null)
                {
                    return RedirectToAction(nameof(Index));
                }

            }


            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<Skil>(URLAPI + "/" + id);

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
