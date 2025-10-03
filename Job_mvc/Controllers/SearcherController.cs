using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace Job_mvc.Controllers
{
    public class SearcherController : Controller
    {
        private readonly HttpClient _httpClient = new HttpClient();
        Uri URLAPI = new Uri("https://alumniclubsoft.somee.com/api/Searchers");
        private const string API_UPLOAD_URL = "https://alumniclubsoft.somee.com/api/ImageUpload/upload";


        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Searcher>>(URLAPI);
            return View(response);
        }
        //public IActionResult Cv()
        //{
        //    return View();
        //} 
        public IActionResult Create()
        {
            ViewBag.EducationLevels = new List<SelectListItem>
    {
        new SelectListItem { Value = "ثانوية", Text = "ثانوية" },
        new SelectListItem { Value = "دبلوم", Text = "دبلوم" },
        new SelectListItem { Value = "بكالوريوس", Text = "بكالوريوس" },
        new SelectListItem { Value = "ماجستير", Text = "ماجستير" },
        new SelectListItem { Value = "دكتوراه", Text = "دكتوراه" },
        new SelectListItem { Value = "غير ذلك", Text = "غير ذلك" }
    };
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Create(Searcher depart, IFormFile file)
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

        public IActionResult CreateCv()
        {
            return View();
        }


        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<Searcher>(URLAPI + "/" + id);

            // تعبئة القائمة المنسدلة للمستوى التعليمي
            ViewBag.EducationLevels = new List<SelectListItem>
    {
        new SelectListItem { Value = "ثانوية", Text = "ثانوية" },
        new SelectListItem { Value = "دبلوم", Text = "دبلوم" },
        new SelectListItem { Value = "بكالوريوس", Text = "بكالوريوس" },
        new SelectListItem { Value = "ماجستير", Text = "ماجستير" },
        new SelectListItem { Value = "دكتوراه", Text = "دكتوراه" },
        new SelectListItem { Value = "غير ذلك", Text = "غير ذلك" }
    };

            return View(response);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Searcher user, IFormFile profileImage, IFormFile cvFile)
        {
            try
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

                // معالجة رفع ملف السيرة الذاتية الجديد
              
                if (cvFile != null && cvFile.Length > 0)
                {
                    using var cvContent = new MultipartFormDataContent();
                    using var cvStream = cvFile.OpenReadStream();
                    cvContent.Add(new StreamContent(cvStream), "file", cvFile.FileName);

                    var cvResponse = await _httpClient.PostAsync("https://alumniclubsoft.somee.com/api/ImageUpload/uploadPdf", cvContent);

                    if (cvResponse.IsSuccessStatusCode)
                    {
                        var cvResponseContent = await cvResponse.Content.ReadAsStringAsync();

                        try
                        {
                            var cvJsonResponse = JsonConvert.DeserializeObject<dynamic>(cvResponseContent);

                            // التعديل هنا: استخدام pdfUrl بدلاً من fileUrl
                            if (cvJsonResponse != null && cvJsonResponse.pdfUrl != null)
                            {
                                user.Cv = cvJsonResponse.pdfUrl.ToString();
                            }
                            else
                            {
                                ModelState.AddModelError("", "فشل في رفع الملف: الاستجابة لا تحتوي على رابط الملف");
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", "حدث خطأ في معالجة استجابة السيرفر");
                        }
                    }
                    else
                    {
                        var errorContent = await cvResponse.Content.ReadAsStringAsync();
                        ModelState.AddModelError("", $"فشل في رفع الملف: {cvResponse.StatusCode}");
                          
                    }
                }

                var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

                if (res.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    var errorContent = await res.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "فشل في حفظ التعديلات. الرجاء المحاولة مرة أخرى.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "حدث خطأ غير متوقع أثناء حفظ التعديلات");
            }

            // إعادة تعبئة القائمة المنسدلة في حالة الخطأ
            ViewBag.EducationLevels = new List<SelectListItem>
    {
        new SelectListItem { Value = "ثانوية", Text = "ثانوية" },
        new SelectListItem { Value = "دبلوم", Text = "دبلوم" },
        new SelectListItem { Value = "بكالوريوس", Text = "بكالوريوس" },
        new SelectListItem { Value = "ماجستير", Text = "ماجستير" },
        new SelectListItem { Value = "دكتوراه", Text = "دكتوراه" },
        new SelectListItem { Value = "غير ذلك", Text = "غير ذلك" }
    };

            return View(user);
        }

        public async Task<IActionResult> Cv(int? Id)
        {
            var response = await _httpClient.GetFromJsonAsync<Searcher>(URLAPI + "/" + Id);

            return View(response);

        }


        //public async Task<IActionResult> Edit(int id)
        //{
        //    var resopns = await _httpClient.GetFromJsonAsync<Searcher>(URLAPI + "/" + id);
        //    return View(resopns);

        //}

        //[HttpPost]
        //public async Task<IActionResult> Edit(int id, Searcher user)
        //{
        //    var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

        //    if (res.IsSuccessStatusCode)
        //    {
        //        var data = await res.Content.ReadAsStringAsync();
        //        var datuser = JsonConvert.DeserializeObject<Searcher>(data);

        //        if (user != null)
        //        {
        //            return RedirectToAction(nameof(Index));
        //        }

        //    }


        //    return View(res);
        //}

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetFromJsonAsync <Searcher>(URLAPI + "/" + id);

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
