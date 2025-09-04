namespace RealStateManagement.Application.Dto.Common
{
    public class PagedResponse<TResponse>
    {
        public IEnumerable<TResponse> Items { get; init; } = [];
        public int PageIndex { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public bool HasNextPage => TotalCount > PageIndex * PageSize;
    }
}
