using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2_Class
{
    internal class Player
    {
        public string Name { get; }
        public int Money { get; set; }                  // 소지금
        public int RemainingDebtPeriod { get; set; }    // 남은 빚 변제 기간 (턴 단위)
        public List<Customer> MetCustomers { get; }     // 만난 고객 정보 저장

        public Player(string name, int money, int debtPeriod)
        {
            Name = name;
            Money = money;
            RemainingDebtPeriod = debtPeriod;
            MetCustomers = new List<Customer>();
        }
    }
}
