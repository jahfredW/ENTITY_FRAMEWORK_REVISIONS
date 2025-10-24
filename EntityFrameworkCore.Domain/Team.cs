namespace EntityFrameworkCore.Domain
{
    public class Team : BaseDomainModel
    {
        public int TeamId { get; set; } //PRIMARY KEY 
        public string? Name { get; set; } //VARCHAR - NULLABLE EN DB (via le ?)
    }
}
