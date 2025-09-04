using RealStateManagement.Domain.Entities.Common;

namespace RealStateManagement.Domain.Entities.RealState
{
    public class Favorite : BaseEntity
    {
        public Guid UserId { get; private set; }
        public Guid PropertyId { get; private set; }

        public Favorite(Guid userId, Guid propertyId, Guid? id = null) : base(id ?? Guid.NewGuid())
        {
            UserId = userId;
            PropertyId = propertyId;
        }

        private Favorite() { }
    }
}