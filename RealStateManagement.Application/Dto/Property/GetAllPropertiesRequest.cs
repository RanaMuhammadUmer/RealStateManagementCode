using RealStateManagement.Application.Dto.Common;

namespace RealStateManagement.Application.Dto.Property
{
    public class GetAllPropertiesRequest : PagedRequest
    {
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public int? BedRooms { get; init; }
        public int? BathRooms { get; init; }
        public string? Type { get; init; }
    }
}
