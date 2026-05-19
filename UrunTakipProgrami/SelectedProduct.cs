using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrunTakipProgrami
{
    public class SelectedProduct
    {
        public string selectedProductId { get; set; } = null!;
        public string selectedBarcode { get; set; } = null!;
        public string selectedProductName { get; set; } = null!;
        public string selectedStockNumber { get; set; } = null!;
        public string selectedCategory { get; set; } = null!;
        public string selectedSalesPrice { get; set; } = null!;
        public string selectedBrand { get; set; } = null!;
        public string selectedUnit { get; set; } = null!;
        public double selectedVat { get; set; }
        public int selectedStock { get; set; }
        public string selectedTotalBalance { get; set; } = null!;
        public string selectedGeneralTotalBalance { get; set; } = null!;
    }
}
