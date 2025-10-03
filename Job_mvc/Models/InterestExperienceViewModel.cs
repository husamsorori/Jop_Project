using System.ComponentModel;

namespace Job_mvc.Models
{
    public class InterestExperienceViewModel
    {
        // بيانات الجدول الأول (Interest)
        public string Name { get; set; }
        // بيانات الجدول الثاني (Interest)
        public string Name_Skil { get; set; }

        // بيانات الجدول الثالث (Experience)
        public string Name_comp { get; set; }
        public string Type_Exper { get; set; }
        public DateTime? Start_Date { get; set; }
        public DateTime? End_Date { get; set; }
        [DisplayName("  الخبرة ")]
        public string Name_Exper { get; set; }
        [DisplayName("  الحالة ")]
        public string State { get; set; }
        [DisplayName("  الراتب ")]
        public int Salry { get; set; } // الراتب
    }

}
