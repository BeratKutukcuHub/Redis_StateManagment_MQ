namespace Abstractions.Abstraction.Common
{
    public class PaginationContent
    {
        private const int MaxPageSize = 50;
        private const int DefaultPageSize = 10;
        private int _page;
        public int Page { get => _page; set => _page = value <= 0? 1 : value; }
        private int _pageSize;
        public int PageSize
        {
            get => _pageSize;
            set
            => _pageSize = value > MaxPageSize ? DefaultPageSize : value;
        } 
            
        public int? TotalPage { get; set; }
        public int? TotalCount { get; set; }
        public bool? HasNext { get; set; }
        public bool? HasPrevious { get; set; }

        public PaginationContent(int page, int pageSize)
        {
            Page = page;
            PageSize = pageSize;
        }
        private PaginationContent(int totalPage, int totalCount, bool hasNext, bool hasPrevious)
        {
            TotalPage = totalPage;
            TotalCount = totalCount;
            HasNext = hasNext;
            HasPrevious = hasPrevious;
        }
        public PaginationContent AddMetadata(int totalPage, int totalCount, bool hasNext, bool hasPrevious)
        {
            return new PaginationContent(totalPage, totalCount, hasNext, hasPrevious);
        }
    }
}