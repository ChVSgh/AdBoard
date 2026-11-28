using System;

namespace ServicesSpace
{
    public enum AdSortMode
    {
        DateDesc = 0,
        PriceAsc = 1,
        PriceDesc = 2
    }

    //параметры поиска (FR-05, FR-06)
    public class AdFilter
    {
        public string Query = "";
        public int CategoryId = 0;
        public decimal? PriceFrom = null;
        public decimal? PriceTo = null;
        public string City = "";
        //0 - за всё время
        public int DaysBack = 0;
        public AdSortMode Sort = AdSortMode.DateDesc;
    }
}
