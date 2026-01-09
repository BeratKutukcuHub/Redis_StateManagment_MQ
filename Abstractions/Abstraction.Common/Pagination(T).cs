namespace Abstractions.Abstraction.Common
{
    public class Pagination<T>
    {
        public PaginationContent Metadata { get; set; }
        public List<T> Data { get; set; }
        public Pagination(List<T> data, PaginationContent metadata)
        {
            Data = data;
            Metadata = metadata;
        }
    }
}