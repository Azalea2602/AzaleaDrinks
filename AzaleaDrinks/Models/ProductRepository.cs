using System.Collections.Generic;
using System.Linq;

namespace AzaleaDrinks.Models
{
    public class ProductRepository
    {
        public List<AzaleaDrinks.Product> All(string keyword = null)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                var products = db.Products.Where(p => p.IsActive);

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim();
                    products = products.Where(p =>
                        p.Name.Contains(keyword) ||
                        p.Description.Contains(keyword));
                }
                return products.OrderBy(p => p.ProductId).ToList();
            }
        }
        public AzaleaDrinks.Product Get(int id)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                return db.Products.FirstOrDefault(p =>
                    p.ProductId == id && p.IsActive);
            }
        }
    }

}