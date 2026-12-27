using ShopOut.Mod;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopOut.Help
{
    public static class CartManager
    {
        public static ObservableCollection<CartItem> Items { get; private set; }
            = new ObservableCollection<CartItem>();

        public static void Add(CartItem item)
        {
            CartItem existing = Items.FirstOrDefault(
                x => x.ProductID == item.ProductID);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                Items.Add(item);
            }
        }

        public static void Remove(CartItem item)
        {
            Items.Remove(item);
        }

        public static void Clear()
        {
            Items.Clear();
        }

        public static decimal GetTotal()
        {
            return Items.Sum(x => x.Total);
        }
    }
}

