
using Microsoft.AspNetCore.Mvc;

namespace Job_mvc.ViewComponents
{
    public class ProfileICompanyViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private readonly string imgsApiUrl = "https://localhost:7201/api/Searchers/CompanyImage";

        public ProfileICompanyViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
      
        }

        public async Task<IViewComponentResult> InvokeAsync(int userId)
        {
            try
            {
                // 1. استخدام GetFromJsonAsync بدلاً من GetAsync + ReadFromJsonAsync
                var result = await _httpClient.GetFromJsonAsync<ImageResponse1>(imgsApiUrl + "/"+ userId);


                // 2. استخدام نموذج محدد بدلاً من dynamic
                return View("Default", result?.imageUrl);
            }
            catch (HttpRequestException ex)
            {
                System.Diagnostics.Debug.WriteLine($"HTTP Error: {ex.Message}");
                return View("Default", (string)null);

            }
        }
    }

    // 3. نموذج مساعد لتحليل الاستجابة
    public class ImageResponse1
    {
        public string imageUrl { get; set; }
    }
}