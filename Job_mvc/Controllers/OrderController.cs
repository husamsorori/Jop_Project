using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Job_mvc.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient _httpClient = new HttpClient();
        Uri URLAPI = new Uri("https://alumniclubsoft.somee.com/api/Orders");

        public async Task<IActionResult> Index()
        {
            string apiUrl = "https://localhost:7201/api/Orders/GetOrdersByCompany";

            var companyId = HttpContext.Session.GetInt32("UserID") ?? 0;
            var filteredOrders = await _httpClient.GetFromJsonAsync<List<Order>>(apiUrl + "/" + companyId);
            return View(filteredOrders);
        }
        public async Task<IActionResult> Index1()
        {
            string apiUrl = "https://localhost:7201/api/EnhancedJobRecommendation/GetRecommendedApplicantsByCompany";

            var companyId = HttpContext.Session.GetInt32("UserID") ?? 0;
            var filteredOrders = await _httpClient.GetFromJsonAsync<List<OrdersRecommendationResponse>>(apiUrl + "/" + companyId);
            return View(filteredOrders);
        }
        public async Task<IActionResult> GetJobTitle(int jobId)
        {
            string apiUrl = $"https://alumniclubsoft.somee.com/api/Job_advertisement/{jobId}"; // تأكد من أن API لديك يدعم هذا الطلب
            var job = await _httpClient.GetFromJsonAsync<Job_advertisement>(apiUrl);

            if (job != null)
            {
                return Content(job.Name_job); // إرجاع اسم الوظيفة كنص
            }
            return Content("غير معروف");
        }  
        public async Task<IActionResult> GetSearTitle(int jobId)
        {
            string apiUrl = $"https://alumniclubsoft.somee.com/api/Searchers/{jobId}"; // تأكد من أن API لديك يدعم هذا الطلب
            var job = await _httpClient.GetFromJsonAsync<Searcher>(apiUrl);

            if (job != null)
            {
                return Content(job.Full_name); // إرجاع اسم الوظيفة كنص
            }
            return Content("غير معروف");
        }
        
        public async Task<IActionResult> Accepted(int? SearcherId)
        {
            string apiUrl = "https://localhost:7201/api/Orders";

            // جلب كل الطلبات من الـ API
            var response = await _httpClient.GetFromJsonAsync<List<Order>>(apiUrl);

            // التأكد من وجود بيانات
            if (response == null || !response.Any())
            {
                return View(new List<Order>()); // عرض الصفحة بدون بيانات إذا لم يتم العثور على طلبات
            }

            // تصفية البيانات بناءً على SearcherId إذا تم تمريره
            if (SearcherId.HasValue)
            {
                response = response.Where(j => j.SearcherId == SearcherId.Value).ToList();
            }

            return View(response);
        }

       
        public IActionResult Create(int jobId, int userId)
        {
            var model = new Order
            {
                Job_advertisementId = jobId,
                SearcherId = userId
            };
            return View(model); // تأكد من تمرير النموذج إلى الواجهة
        }




        [HttpPost]
        public async Task<IActionResult> Create(Order depart)
        {
            var res = await _httpClient.PostAsJsonAsync(URLAPI, depart);
            if (res.IsSuccessStatusCode)
            {
                var dat = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<Order>(dat);
                if (datuser != null)
                {
                    TempData["msg"] = "تم ارسال الطلب!";
                    return RedirectToAction("Index1", "Job_advertisement");
                }
            }
            return View(res);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var resopns = await _httpClient.GetFromJsonAsync<Order>(URLAPI + "/" + id);
            return View(resopns);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Order user)
        {
            var res = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, user);

            if (res.IsSuccessStatusCode)
            {
                var data = await res.Content.ReadAsStringAsync();
                var datuser = JsonConvert.DeserializeObject<Order>(data);

                if (user != null)
                {
                    return RedirectToAction(nameof(Index));
                }

            }


            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> AcceptOrder(int id)
        {
            try
            {
                // استرداد الطلب من الـ API أولاً
                var res = await _httpClient.GetAsync(URLAPI + "/" + id);
                if (!res.IsSuccessStatusCode)
                {
                    TempData["msg"] = "حدث خطأ أثناء جلب البيانات!";
                    return RedirectToAction(nameof(Index));
                }

                var data = await res.Content.ReadAsStringAsync();
                var order = JsonConvert.DeserializeObject<Order>(data);

                if (order == null)
                {
                    TempData["msg"] = "لم يتم العثور على الطلب!";
                    return RedirectToAction("Index1", "Order");
                }

                // تحديث قيمة Accept إلى 1 فقط
                order.Accept = 1;

                // إرسال البيانات المحدثة إلى API
                var updateRes = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, order);
                if (updateRes.IsSuccessStatusCode)
                {
                    TempData["msg"] = "تم قبول الطلب بنجاح!";
                    return RedirectToAction("Index1", "Order");
                }

                TempData["msg"] = "حدث خطأ أثناء التحديث!";
                return RedirectToAction("Index1", "Order");
            }
            catch (Exception ex)
            {
                TempData["msg"] = "حدث خطأ غير متوقع: " + ex.Message;
                return RedirectToAction("Index1", "Order");
            }
        }
        [HttpPost]
        public async Task<IActionResult> RejectOrder(int id)
        {
            try
            {
                // استرداد الطلب من الـ API أولاً
                var res = await _httpClient.GetAsync(URLAPI + "/" + id);
                if (!res.IsSuccessStatusCode)
                {
                    TempData["msg"] = "حدث خطأ أثناء جلب البيانات!";
                    return RedirectToAction(nameof(Index));
                }

                var data = await res.Content.ReadAsStringAsync();
                var order = JsonConvert.DeserializeObject<Order>(data);

                if (order == null)
                {
                    TempData["msg"] = "لم يتم العثور على الطلب!";
                    return RedirectToAction("Index1", "Order");
                }

                // تحديث قيمة Accept إلى 2 (رفض)
                order.Accept = 2;

                // إرسال البيانات المحدثة إلى API
                var updateRes = await _httpClient.PutAsJsonAsync(URLAPI + "/" + id, order);
                if (updateRes.IsSuccessStatusCode)
                {
                    TempData["msg"] = "تم رفض الطلب بنجاح!";
                    return RedirectToAction("Index1", "Order");
                }

                TempData["msg"] = "حدث خطأ أثناء التحديث!";
                return RedirectToAction("Index1", "Order");
            }
            catch (Exception ex)
            {
                TempData["msg"] = "حدث خطأ غير متوقع: " + ex.Message;
                return RedirectToAction("Index1", "Order");
            }
        }
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<Order>(URLAPI + "/" + id);

            return View(response);
        }
        public async Task<IActionResult> Delete1(int id)
        {
            var response = await _httpClient.DeleteAsync(URLAPI + "/" + id);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index1", "Order");
            }
            return View(response);
        }

    }
}
