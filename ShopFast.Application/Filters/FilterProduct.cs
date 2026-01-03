using ShopFast.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ShopFast.Application.Filters
{
    public class FilterProduct
    {
        private int _page = 1;
        private int _size = 15;

        public int Page
        {
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }

        public int Size
        {
            get => _size;
            set => _size = value < 1 ? 15 : value > 100 ? 100 : value;
        }
        public string Category { get; set; } = "Todos";
        public decimal MinPrice { get; set; } = 0;
        public decimal MaxPrice { get; set; } = decimal.MaxValue;
        public decimal? Price { get; set; }
    }
}