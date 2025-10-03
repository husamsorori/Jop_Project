using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Common;

namespace Job_mvc.Controllers
{
    public class UserController : Controller
    {
        private readonly HttpClient _httpClient=new HttpClient();
        Uri URLAPI = new Uri("https://alumniclubsoft.somee.com/api/Users");

        public async Task<IActionResult> Index()
        {
            var response =await _httpClient.GetFromJsonAsync<List<User>>(URLAPI);
            return View(response);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Userlogin userlogin)
        {
            var res = await _httpClient.PostAsJsonAsync("https://alumniclubsoft.somee.com/api/Users/Userlogin", userlogin);

            if (res.IsSuccessStatusCode)
            {
                var read = await res.Content.ReadFromJsonAsync<Models.Token>();

                if (read != null && !string.IsNullOrEmpty(read.token))
                {
                    HttpContext.Session.SetString("GetToken", read.token);
                    HttpContext.Session.SetString("GetuserType", read.userType);
                    HttpContext.Session.SetInt32("UserID", read.id);

                    Console.WriteLine($"تم تسجيل الدخول كـ {read.userType} - UserID: {read.id}");

                    if (read.userType == "Admin")
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        return RedirectToAction("Index2", "Job_advertisement");
                    }
                }

            
        }

            ViewBag.ErrorMessage = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";
            return View(userlogin);
        }

        //public async Task<IActionResult> Login(Userlogin userlogin)
        //{
        //    var res = await _httpClient.PostAsJsonAsync<Userlogin>("https://localhost:7201/api/Users/Userlogin", userlogin);
        //    if (res.IsSuccessStatusCode)
        //    {
        //        var read = await res.Content.ReadFromJsonAsync<Models.Token>();

        //        var tken = read?.token;

        //        if (!string.IsNullOrEmpty(tken))
        //        {
        //            HttpContext.Session.SetString("GetToken", tken);
        //            return RedirectToAction("Index", "Job_advertisement");

        //        }

        //    }

        //    return View(userlogin);

        //}
        public IActionResult Create()
        {
            return View();
        }




        [HttpPost]
        public async Task<IActionResult> Create(User depart)
        {
            var res = await _httpClient.PostAsJsonAsync(URLAPI, depart);
            if (res.IsSuccessStatusCode)
            {
                var dat = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<User>(dat);
                if (datuser != null)
                {
                    return RedirectToAction(nameof(Index));

                }

            }
            return View(res);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var resopns = await _httpClient.GetFromJsonAsync<User>(URLAPI + "/" + id);
            return View(resopns);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, User user)
        {
            var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

            if (res.IsSuccessStatusCode)
            {
                var data = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<User>(data);

                if (user != null)
                {
                    return RedirectToAction(nameof(Index));
                }

            }


            return View(res);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<User>(URLAPI + "/" + id);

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