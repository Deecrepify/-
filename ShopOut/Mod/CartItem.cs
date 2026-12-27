using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace ShopOut.Mod
{
    public class CartItem : INotifyPropertyChanged
    {
        public int ProductID { get; set; }
        public int VariantID { get; set; }

        public string ProductName { get; set; }
        public string SizeName { get; set; }
        public string ColorName { get; set; }

        public decimal Price { get; set; }
        public string ImagePath { get; set; }

        private int quantity = 1;

        public int Quantity
        {
            get { return quantity; }
            set
            {
                quantity = value;
                OnPropertyChanged("Quantity");
                OnPropertyChanged("Total");
            }
        }

        public decimal Total
        {
            get { return Price * Quantity; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
