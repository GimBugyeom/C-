using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2_Class
{
    internal class Customer
    {
        public string Name { get; }
        public string Grade { get; }      // 고객 등급 (예: VIP, 일반, 가난한 고객 등)
        public int Money { get; set; }    // 고객의 소지금
        public List<string> DesiredItems { get; } // 고객이 원하는 아이템 종류

        public Customer(string name, string grade, int money)
        {
            Name = name;
            Grade = grade;
            Money = money;
            DesiredItems = new List<string>();
        }

        public void AddDesiredItem(string itemName) => DesiredItems.Add(itemName);
    }
}
