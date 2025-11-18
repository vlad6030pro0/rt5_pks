using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rt5
{
    public class Storage
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public float Capacity { get; set; }
        public string Address { get; set; }
        public Product[] Products { get; set; }

        public static Storage Create()
        {
            return new Storage();
        }

        public void Change()
        {

        }

        public void PrintInfo()
        {

        }
    }
}
