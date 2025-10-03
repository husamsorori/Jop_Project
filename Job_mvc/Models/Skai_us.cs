using System.ComponentModel.DataAnnotations.Schema;

namespace Job_mvc.Models
{
    public class Skai_us
    {
        public int Id { get; set; }
        [ForeignKey("SearcherId")]
        public int SearcherId { get; set; }
        public Searcher? Searcher { get; set; }
        [ForeignKey("SkilId")]
        public int SkilId { get; set; }
        public Skil? Skil { get; set; }
    }
}
