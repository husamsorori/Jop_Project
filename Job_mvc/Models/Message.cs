using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_mvc.Models
{
    public class Message// الدردشات
    {
        public int Id { get; set; }
        [DisplayName("  المحتوى ")]
        public string Content { get; set; }// المحتوى
        [DisplayName("  الوقت ")]
        public string? Time { get; set; }
        [DisplayName("  تاريخ الاستلام ")]

        public string? Date_of_receipt { get; set; }//تاريخ الاستلام
        //public string Works_Fileid { get; set; }

        [DisplayName("  الباحث ")]
        [ForeignKey("SearcherId")]
        public int SearcherId { get; set; }
        public Searcher? Searcher { get; set; }
        [DisplayName("  الشركة ")]

        [ForeignKey("Works_FileId")]
        public int Works_FileId { get; set; }
        public Works_File? Works_File { get; set; }
    }
}
