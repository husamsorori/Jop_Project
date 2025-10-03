using System.ComponentModel.DataAnnotations.Schema;

namespace Job_mvc.Models
{
    public class Expier_us
    {
        public int Id { get; set; }
        [ForeignKey("SearcherId")]
        public int SearcherId { get; set; }
        public Searcher? Searcher { get; set; }

        [ForeignKey("ExperienceId")]
        public int ExperienceId { get; set; }
        public Experience? Experience { get; set; }
    }
}
