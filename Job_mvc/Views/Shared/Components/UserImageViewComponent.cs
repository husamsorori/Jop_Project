using Job_mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace Job_mvc.Views.Shared.Components
{
    // UserImageViewComponent.cs
    public class UserImageViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;

        public UserImageViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://localhost:7201/api/Searchers/Image/{userId}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<dynamic>();
                    return View("Default", result?.imageUrl?.ToString());
                }
            }
            catch
            {
                // يمكنك تسجيل الخطأ هنا إذا لزم الأمر
            }

            return View( null);
        }
    }
}
