namespace Company_ERP.Models
{
    public class CGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty;
        public string Location { get; set; }= string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Company> Companies { get; set; } = new List<Company>();

    }
}
