using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_mvc.Models
{
    public class interest //الاهتمام
    {
        public int Id { get; set; }
        [DisplayName("  الاهتمام ")]
        public string Name { get; set; }
        public List<Interst_us>? Interst_uss { get; set; }
        public List<Searcher>? searchers { get; set; }

    }
}
