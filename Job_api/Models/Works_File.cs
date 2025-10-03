using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_api.Models
{
    public class Works_File  // ملف صحب العمل
    {
        public int Id { get; set; }
        [DisplayName("  الاسم الكامل ")]
        public string Name_full { get; set; }
        [DisplayName("  الوصف ")]
        public string Discrip { get; set; }
        //public string Type { get; set; }
        [DisplayName("  رقم الجوال ")]
        public string Phone { get; set; }
        [DisplayName("  صورة ")]
        public string Img { get; set; }
        [DisplayName("  التخصص ")]
        public string Special { get; set; }
        //public string Location { get; set; } // lingth && width

        [ForeignKey("CompanyId")]
        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public List<Message>? Messages { get; set; }
        public List<Job_advertisement>? Job_advertisements { get; set; }

    }
}
