using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Media3D;

namespace My_PortA.Model
{
    public  class ProductOverview
    {
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string COO { get; set; }
        public string? Size { get; set; }
        public string? Material { get; set; }
        public string? Colour { get; set; }

        public string Description { get; set; }



        public int Quantity { get; set; }

    }
}
