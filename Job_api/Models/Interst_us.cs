using System.ComponentModel.DataAnnotations.Schema;

namespace Job_api.Models
{
    public class Interst_us
    {
        public int Id { get; set; }
        [ForeignKey("SearcherId")]
        public int SearcherId { get; set; }
        public Searcher? Searcher { get; set; }
        [ForeignKey("interestId")]
        public int interestId { get; set; }
        public interest? interest { get; set; }
    }
}
