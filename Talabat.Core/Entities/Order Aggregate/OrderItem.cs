using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Order_Aggregate
{
	public class OrderItem : BaseEntity
	{
        public OrderItem()
        {
            
        }
        public OrderItem(ProductItemOrdered product, decimal price, int quantatity)
		{
			Product = product;
			Price = price;
			Quantatity = quantatity;
		}

		public ProductItemOrdered Product { get; set; }
        public decimal Price { get; set; }
        public int Quantatity { get; set; }
    }
}
