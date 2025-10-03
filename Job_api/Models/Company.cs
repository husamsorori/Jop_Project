using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_api.Models
{
    public class Company
    {
        public int Id { get; set; }
        [DisplayName("  نوع الشركة ")]
        public string? Type_Company { get; set; }
        [DisplayName("  اسم الشركة ")]
        public string Name_Company { get; set; }
        [DisplayName("  الايميل ")]
        public string? Email { get; set; }
        [DisplayName("  كلمة المرور ")]

        public string? Pass { get; set; }
        [DisplayName("  الموقع ")]
        public string? Location { get; set; }
        public string? TokenNotification { get; set; }
        [DisplayName("  الفرع ")]
        public string? Section { get; set; }// الفرع
        [DisplayName("  الوصف ")]
        public string? Desc { get; set; }// الوصف
        [DisplayName("  التخصص ")]
        public string? Special { get; set; }// التخصص
        [DisplayName("  صورة ")]
        public string? Img { get; set; }// الصوره
        [DisplayName("  الجوال ")]
        public string? Phone { get; set; }
        [DisplayName("  جوال اخر ")]
        public string? Phone2 { get; set; }
        public List<Works_File>? Works_Files { get; set; }
        public List<Job_advertisement>? Job_advertisements { get; set; }

        [DisplayName("   الدولة")]
        [ForeignKey("CountryId")]
        public int? CountryId { get; set; }
        public Country? Country { get; set; }
    }
}
