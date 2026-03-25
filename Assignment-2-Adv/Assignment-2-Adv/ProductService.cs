using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_Adv
{
    

    public class ProductService
    {
        public List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();

            foreach (var p in products)
            {
                if (filter(p))
                    result.Add(p);
            }

            return result;
        }

        public void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var p in products)
            {
                action(p);
            }
        }

        public List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
        {
            List<string> result = new();

            foreach (var p in products)
            {
                result.Add(transformer(p));
            }

            return result;
        }

        public List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new();

            foreach (var p in products)
            {
                if (condition(p))
                    result.Add(p);
            }

            return result;
        }
    }
}
