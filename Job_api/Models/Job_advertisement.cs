using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_api.Models
{
    public class Job_advertisement // اعلان توضيف
    {
        public int Id { get; set; }
        [DisplayName(" اسم الوضيفة")]
        public string Name_job { get; set; }
    

        [DisplayName(" نوع الدوام")]
        public string Permanence_type { get; set; }//نوع الدوام
        [DisplayName(" التخصص")]
        public string? Special { get; set; }
        [DisplayName("الموقع ")]

        public string Location { get; set; }
        [DisplayName(" نوع المكان")]
        public string? Type_of_place { get; set; }// نوع المكان
     
        [DisplayName("الوصف ")]
        public string Descrip { get; set; }// الوصف
       
        [DisplayName("الراتب ")]
        public string Salry { get; set; }// الراتب
        [DisplayName("مدة الخبرة ")]
        public string Period_Exper { get; set; }//مدة الخبرة
        [DisplayName(" مدة التقديم ")]
        public string? Period_work { get; set; }// مدة التقديم
        [DisplayName(" فترة العمل")]
        public string? Time_work { get; set; } //فترة العمل



        public List<Order>? Orders { get; set; }


        [DisplayName("   الشركة")]
        [ForeignKey("CompanyId")]
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        [DisplayName("   صاحب العمل")]

        [ForeignKey("Works_FileId")]
        public int Works_FileId { get; set; }
        public Works_File? Works_File { get; set; }
        [DisplayName("   الدولة")]
        [ForeignKey("CountryId")]
        public int CountryId { get; set; }
        public Country? Country { get; set; }


    }
}
