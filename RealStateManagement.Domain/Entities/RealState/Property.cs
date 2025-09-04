using RealStateManagement.Domain.Entities.Common;
using RealStateManagement.Domain.Entities.Common.Enums;

namespace RealStateManagement.Domain.Entities.RealState
{
    public class Property : BaseEntity
    {
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string Address { get; private set; } = string.Empty;
        public PropertyType Type { get; private set; }
        public decimal Price { get; private set; }
        public sbyte? BedRoom { get; private set; }
        public sbyte? BathRoom { get; private set; }
        public sbyte? CarSpot { get; private set; }

        public Property(
        string title,
        string description,
        string address,
        PropertyType type,
        decimal price,
        sbyte? bedRoom,
        sbyte? bathRoom,
        sbyte? carSpot,
        Guid? id = null)
            : base(id ?? Guid.NewGuid())
        {
            Title = title;
            Description = description;
            Address = address;
            Type = type;
            Price = price;
            BedRoom = bedRoom;
            BathRoom = bathRoom;
            CarSpot = carSpot;
        }

        private Property() { }
    }
}
