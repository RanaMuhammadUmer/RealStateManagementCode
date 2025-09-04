namespace RealStateManagement.Domain.Entities.Common
{
    public class BaseEntity
    {
        public Guid Id { get; init; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreateBy { get; set; } = string.Empty;
        public string? UpdateBy { get; set; }

        protected BaseEntity(Guid id) => Id = id;

        protected BaseEntity()
        {
        }
    }
}
