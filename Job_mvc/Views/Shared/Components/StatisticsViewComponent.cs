using Job_mvc.Models;
using Job_mvc.Models.ViewModels; // أضف هذا السطر
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Job_mvc.ViewComponents
{
    public class StatisticsViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;

        public StatisticsViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var companiesTask = _httpClient.GetFromJsonAsync<List<Company>>("https://localhost:7201/api/Companies");
                var jobsTask = _httpClient.GetFromJsonAsync<List<Job_advertisement>>("https://localhost:7201/api/Job_advertisement");
                var ordersTask = _httpClient.GetFromJsonAsync<List<Order>>("https://localhost:7201/api/Orders");

                await Task.WhenAll(companiesTask, jobsTask, ordersTask);

                return View(new StatisticsViewModel
                {
                    CompaniesCount = companiesTask.Result?.Count ?? 0,
                    JobsCount = jobsTask.Result?.Count ?? 0,
                    OrdersCount = ordersTask.Result?.Count ?? 0
                });
            }
            catch
            {
                return View(new StatisticsViewModel
                {
                    CompaniesCount = 0,
                    JobsCount = 0,
                    OrdersCount = 0
                });
            }
        }
    }
}