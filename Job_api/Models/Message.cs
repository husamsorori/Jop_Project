using System.ComponentModel.DataAnnotations.Schema;

namespace Job_api.Models
{
    public class Message// الدردشات
    {
        public int Id { get; set; }
        public string Content { get; set; }// المحتوى
        public string? Time { get; set; }

        public string? Date_of_receipt { get; set; }//تاريخ الاستلام
        //public string Works_Fileid { get; set; }


        [ForeignKey("SearcherId")]
        public int SearcherId { get; set; }
        public Searcher? Searcher { get; set; }

        [ForeignKey("Works_FileId")]
        public int Works_FileId { get; set; }
        public Works_File? Works_File { get; set; }
    }
}
