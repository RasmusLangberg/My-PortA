using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public  class ProductOverview
    {
        public int ProductID { get; set; }
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string? Size { get; set; }
        public string Description { get; set; }



        public int Quantity { get; set; }

    }
}
