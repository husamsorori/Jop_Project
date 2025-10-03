using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_api.Models
{
    public class Skil// 
    {
        public int Id { get; set; }
        [DisplayName("  المهارة ")]
        public string Name { get; set; }

        public List<Searcher>? searchers { get; set; }
        public List<Skai_us>? skai_Us { get; set; }
       
    }
}
