using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_mvc.Models
{
    public class Order //حاله التوضيف
    {
        public int Id { get; set; }
        [DisplayName("  تاريخ الاستلام ")]
        public string Recept_data { get; set; }//تاريخ الاستلام
        [DisplayName("  تاريخ التقديم ")]
        public string Present_data { get; set; }//تاريخ التقديم
        [DisplayName("  عدد المتقدمين ")]
        public int Number_Present { get; set; }// عدد المقدمين
        [DisplayName("   الحالة ")]
        public int Statuse { get; set; }
        [DisplayName("  القبول ")]
        public int Accept { get; set; }
        [DisplayName("  الرفض ")]
        public int Un_Accept { get; set; }
        [DisplayName("   الوقت ")]
        public string Time { get; set; }

        [DisplayName("  الوظيفه ")]
        [ForeignKey("Job_advertisementId")]
        public int Job_advertisementId { get; set; }
        public Job_advertisement? Job_advertisement { get; set; }

        [DisplayName("  الباحث ")]
        [ForeignKey("SearcherId")]

        public int SearcherId { get; set; }
        public Searcher? Searcher { get; set; }
    }
}
