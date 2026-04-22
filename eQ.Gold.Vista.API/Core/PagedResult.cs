using eQ.Gold.Vista.API.Core.Enums;

namespace eQ.Gold.Vista.API.Core
{
    public class PagedResult<T>
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SortColumn { get; set; } = string.Empty;
        public SortDirection SortDirection { get; set; }
        public List<T> Results { get; set; } = new();
    }
}
