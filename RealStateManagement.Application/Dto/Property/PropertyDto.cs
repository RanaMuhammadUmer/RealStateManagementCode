namespace RealStateManagement.Application.Dto.Property
{
    public class PropertyDto
    {
        public Guid Id { get; set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string Address { get; private set; } = string.Empty;
        public string Type { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public sbyte? BedRoom { get; private set; }
        public sbyte? BathRoom { get; private set; }
        public sbyte? CarSpot { get; private set; }
    }
}
