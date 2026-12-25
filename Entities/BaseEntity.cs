namespace ClinicSystem.Entities
{
    public class BaseEntity<TEntity>
    {
        public TEntity Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
