using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_mvc.Models
{
    public class Experience // الخبره
    {
        public int Id { get; set; }
        [DisplayName("  اسم الشركه ")]
        public string Name_comp { get; set; }
        [DisplayName("  نوع الخبرة ")]
        public string Type_Exper { get; set; }
        [DisplayName("  تاريخ البدء ")]
        public string Start_Date { get; set; }
        [DisplayName("  تاريخ الانتهاء ")]
        public string End_Date { get; set; }
        [DisplayName("  الخبرة ")]
        public string Name_Exper { get; set; }
        [DisplayName("  الحالة ")]
        public string State { get; set; }
        [DisplayName("  الراتب ")]
        public int Salry { get; set; } // الراتب

        public List<Expier_us>? Expier_Us { get; set; }
        public List<Searcher>? searchers { get; set; }
        //[ForeignKey("SearcherId")]
        //public int SearcherId { get; set; }
        //public Searcher? Searcher { get; set; }

    }
}
