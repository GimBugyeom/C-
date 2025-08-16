using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2_Class
{
    internal class Debt
    {
        public int Amount { get; set; }   // 빚 수치
        public int DuePeriod { get; set; } // 변제 기한 (턴)

        public Debt(int amount, int duePeriod)
        {
            Amount = amount;
            DuePeriod = duePeriod;
        }

        // 이벤트: 턴이 지남 → 기한 감소
        public void PassTurn()
        {
            if (DuePeriod > 0) DuePeriod--;
        }

        // 이벤트: 기한이 끝났을 때
        public bool IsOverdue() => DuePeriod <= 0 && Amount > 0;
    }
}
