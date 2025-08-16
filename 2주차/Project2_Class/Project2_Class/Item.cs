using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2_Class
{
    internal class Item
    {
        public string Name { get; }
        public string Type { get; }    // 아이템 종류 (예: 무기, 음식, 장신구)
        public int BasePrice { get; }

        public Item(string name, string type, int basePrice)
        {
            Name = name;
            Type = type;
            BasePrice = basePrice;
        }
    }
}
