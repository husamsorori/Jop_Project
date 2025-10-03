using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_mvc.Models
{
    public class Searcher // الباحث
    {
        public int Id { get; set; }
        [DisplayName("  الاسم ")]
        public string Full_name { get; set; }
       
        [DisplayName("  الدوام ")]
        public string? Type_work_hours { get; set; }//الدوام 

        [DisplayName("  الموقع ")]
        public string? Location { get; set; }//الدوام
        [DisplayName("  التخصص ")]
        public string? Special { get; set; }// التخصص
        [DisplayName("  الجنس ")]
        public string? Gendr { get; set; }//الدوام 
        [DisplayName("  العمر ")]
        public string? age { get; set; }
        public string TokenNotification { get; set; }
        [DisplayName("  السيرة الذاتيه ")]
        public string? Cv { get; set; }//الدوام 
        [DisplayName("  الحاله الاجتماعية ")]
        public string? Sta { get; set; }//الح 
     
        [DisplayName("  مستوى التعليم ")]
        public string Education_level { get; set; }// مستوى التعليم
        [DisplayName("  الصوره ")]
        public string? Img { get; set; }
        [DisplayName("  الرقم ")]
        public string? Phone { get; set; }
        [DisplayName("  الايميل ")]
        public string Email { get; set; }
        [DisplayName("  كلمة المرور ")]

        public string Pass { get; set; }
        [DisplayName("  تاريخ الميلاد ")]
        public string? B_Date { get; set; } 
        
        [ForeignKey("UserId")]
        public int? UserId { get; set; }
        public User? User { get; set; }
        public List<Message>? Messages { get; set; }
        public List<Skai_us>? skai_Us { get; set; }
        public List<Interst_us>? Interst_uss { get; set; }
        public List<Expier_us>? Expier_Us { get; set; }
        public List<Order>? Orders { get; set; }

    }
}
