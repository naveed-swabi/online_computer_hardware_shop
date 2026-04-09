namespace OnlineComputerPartShop.Models
{
    public class StoreSearchModel
    {
        public string? SearchTerm { get; set; }
        public string? Brand { get; set; }
        public string? Category { get; set; }
        public string? SortBy { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}