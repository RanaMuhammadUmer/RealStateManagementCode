namespace RealStateManagement.Application.Dto.Common
{
    public class PagedRequest
    {
        public int PageIndex { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }
}
