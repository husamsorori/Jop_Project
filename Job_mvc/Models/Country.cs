namespace Job_mvc.Models
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Company>? Companys { get; set; }

    }
}
