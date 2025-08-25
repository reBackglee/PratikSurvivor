namespace PratikSurvivor.Models
{
    public class CategoryEntity : BaseEntity
    {
        public string Name { get; set; }


       public ICollection<CompetitorEntity> Competitors { get; set; }
    } 
}
