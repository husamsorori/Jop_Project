namespace Job_api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Password { get; set; }
        public string User_type { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public List<Searcher>? Searchers { get; set; }
       
    }
}
