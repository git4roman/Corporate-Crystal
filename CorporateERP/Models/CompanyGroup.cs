namespace CorporateERP.Models
{
    public class CompanyGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty;
        public string Location { get; set; }= string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    }
}
