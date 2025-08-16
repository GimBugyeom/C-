using System;
using System.Collections.Generic;

namespace Project2_Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //주석

            // 1. 게임을 AI로 만들기 *복습형*
            // 아무 AI 사이트에 들어가서 만들고 싶은 게임을 검색하는 방법
            // 프롬포트 : C#으로 게임을 만들어라 구체적인 정보를 전달해야 AI가 원하는 결과물을 도출할 수 있다.
            // 테트리스 게임, 블록 4개, ..조건 만들어줘. + 함수, 변수

            // 2. 게임을 AI한테 만들어 달라고 했을때의 단점
            // 내가 만드는게 아닌 AI가 게임을 만듬
            // - 내가 게임에 추가하고 싶은 콘텐츠를 스스로 추가하기 어렵다.
            // 남이 만들어 놓은 규칙에서 추가해야 되기 때문에 ( 작성된 코드를 이해를 하지 못한 경우 )
            // 프로그래밍 언어 문법이 존재하는데, 이 문법을 이해하지 못하고 사용하면 에러가 발생함 ( 네이밍 문제 ) 

            // 3. 게임의 구성요소를 Ai에게 작성해달라고 요청해보기. 
            // 게임을 작은 구성 요소를 나누어야 할 필요성을 느꼈다면...
            // 어떻게 나눌 것인가? ➡ Class 객체 지향 프로그래밍
            // Class를 생성하는 것. 클래스의 관계를 설계하는 것.
            // 플레이어*(Player), 목적, 방해요소{enemy, trao, environment}

            // 4. 플레이어가 처음에 소지금을 가지고 게임을 싲가합니다. 이 플레이어는 특정 기간마다 빛을 변제해야 합니다.
            // 플레이어는 아이템을 특정한 소비자에게 판매할 수 있습니다. 소비자는 아이템의 선호도가 존재해서, 소비자만 판매할 수 있는 게임
            // 금액이 다름. (정보) 위의 내용으로 게임을 만든다고 가정하였을 떄, 이 게임에 필요한 클래스를 아래에 정의를 해보기.
            // 객체 : 플레이어(소지금, 남은 빛 변제 기간, 만난 고객 정보)
            // 빛 (수치, 이벤트)
            // 고객 (등급, 소지금)
            // 아이템(고객마다 원하는 종류가 다양하다)

            // 1. 플레이어와 빛 생성
            Player player = new Player("홍길동", money: 1000, debtPeriod: 5);
            Debt debt = new Debt(amount: 500, duePeriod: 5);
            Console.WriteLine($"플레이어 {player.Name}");
            Console.WriteLine($"지금 : {player.Money}원");

            // 2. 아이템 생성
            Item sword = new Item("철검", "무기", 300);
            Item bread = new Item("빵", "음식", 50);

            // 3. 고객 생성
            Customer customer1 = new Customer("상인 A", "VIP", 1000);
            customer1.AddDesiredItem("무기");
            Customer customer2 = new Customer("행인 B", "일반", 200);
            customer1.AddDesiredItem("음식");

            // 플레이어가 만난 고개 등록
            player.MetCustomers.Add(customer1);
            player.MetCustomers.Add(customer2);

            // 4. 간단한 턴 기반 시뮬레이션
            Random rnd = new Random();
            for (int turn = 1; turn <= 5; turn++) 
            {
                Console.WriteLine($"\n===== 턴 {turn} ====");
                Console.WriteLine($"플레이어 잔액: {player.Money}원 | 남은 빚: {debt.Amount}원 | 남은 기한: {debt.DuePeriod}\");\r\n");

                // 랜덤 고객 등장
                Customer currentCustomer = player.MetCustomers[rnd.Next(player.MetCustomers.Count)];
                Console.WriteLine($"오늘의 고객: {currentCustomer.Name} (등급: {currentCustomer.Grade}, 소지금: {currentCustomer.Money}원)");

                // 고객이 원하는 아이템과 거래 시도
                if (currentCustomer.DesiredItems.Contains(sword.Type) && currentCustomer.Money >= sword.BasePrice)
                {
                    Console.WriteLine($"{currentCustomer.Name}이 {sword.Name}을 {sword.BasePrice}원에 구매했습니다!");
                    player.Money += sword.BasePrice;
                    currentCustomer.Money -= sword.BasePrice;
                }
                else if (currentCustomer.DesiredItems.Contains(bread.Type) && currentCustomer.Money >= bread.BasePrice)
                {
                    Console.WriteLine($"{currentCustomer.Name}이 {bread.Name}을 {bread.BasePrice}원에 구매했습니다!");
                    player.Money += bread.BasePrice;
                    currentCustomer.Money -= bread.BasePrice;
                }
                else
                {
                    Console.WriteLine($"{currentCustomer.Name}은 원하는 아이템을 찾지 못했습니다.");
                }

                int payment = 100;
                if (player.Money >= payment && debt.Amount > 0)
                {
                    player.Money -= payment;
                    debt.Amount -= payment;
                    Console.WriteLine($"플레이어가 {payment}원을 상환했습니다! 남은 빚: {debt.Amount}원");
                }

                // 턴 종료 처리
                debt.PassTurn();

                // 기한 체크
                if (debt.IsOverdue())
                {
                    Console.WriteLine("빚을 제때 갚지 못했습니다! 게임 오버!");
                    break;
                }
            }

            Console.WriteLine($"\n게임 종료! 최종 잔액: {player.Money}원, 남은 빚: {debt.Amount}원");
        }

    }
}
