using System.ComponentModel;

namespace Job_mvc.Models
{
    public class OrdersRecommendationResponse
    {
      
        public int orderId { get; set; }
        [DisplayName("  تاريخ الاستلام ")]
        public string recept_data { get; set; }
        [DisplayName("  تاريخ التقديم ")]
        public string present_data { get; set; }
        [DisplayName("   عدد المتقدمين ")]
        public int number_Present { get; set; }
        [DisplayName("   الحالة ")]
        public int statuse { get; set; }
        [DisplayName("  الحالة ")]
        public int accept { get; set; }

        public int un_Accept { get; set; }
        [DisplayName("   الوقت ")]
        public string time { get; set; }
        [DisplayName("  الوظيفه ")]
        public int job_advertisementId { get; set; }
        [DisplayName("  الوظيفه ")]
        public string name_job { get; set; }
        [DisplayName("  الباحث ")]
        public int searcherId { get; set; }
        [DisplayName("  الباحث ")]
        public string full_name { get; set; }
        [DisplayName("  نسبة التشابة ")]
        public int matchPercentage { get; set; }

        public SimilarityDetails1 similarityDetails1 { get; set; }
    }

    public class SimilarityDetails1
    {
        public int TypeWork { get; set; }
        public int Location { get; set; }
        public int Special { get; set; }
        public int JobTitle { get; set; }
        public int Experience { get; set; }
    }
}
