using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rt5
{
    public class Product
    {
        public int Id { get; set; }
        public int ProviderId { get; set; }
        public string Title { get; set; }
        public float UnitCapacity { get; set; }
        public float UnitPrice { get; set; }
        public int ExpirationDate { get; set; }

        public static Product Create()
        {
            return new Product();
        }

        public void Change()
        {

        }

        public void PrintInfo()
        {

        }

        public void Delete()
        {

        }
    }
}
