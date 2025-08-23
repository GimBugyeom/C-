// 오늘 주제 : 게임에 등장할 클래스를 만들어 보자
// 1. 아이템 클래스, 생성해보기
// AI를 사용하여서, 아이템 이름, 가격, 아이템의 타입을 분류
// 어떤 분류인가? (포션, 장착 가능한 것, 연급 재료.....)
// 2. 열거형 enum 사용하여서 Item 클래스를 생성
// 2:15분 까지 Item 클래스를 위의 내용으로 생성해보세요.

// 이 클래스를 재사용 하는 방법을 배워봅시다.

// Program.cs - 간단한 야구 게임 예제

using System;

namespace MyBaseballGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // 객체 생성 (너가 클래스 구현할 때 아래 생성자/속성 사용 가능해야 함)
            Pitcher pitcher = new Pitcher("홍길동") { PitchSpeed = 140f, Control = 0.85f };
            Batter batter = new Batter("김철수") { Contact = 0.65f, Power = 0.55f };
            Umpire ump = new Umpire("심판왕");

            Console.WriteLine("=== 1대1 배팅 시뮬레이션 ===");
            Console.WriteLine($"{pitcher.Name} (투수) vs {batter.Name} (타자)\n");

            int ballCount = 0;
            int strikeCount = 0;
            int pitchNumber = 0;

            while (true)
            {
                pitchNumber++;
                Console.WriteLine($"--- 투구 {pitchNumber} ---");

                // 투수는 투구를 던짐 (Pitch 객체 반환)
                Pitch pitch = pitcher.ThrowPitch();
                Console.WriteLine($"투구 속도: {pitch.Speed} km/h, InZone?: {pitch.InZone}");

                // 심판 판정
                bool calledStrike = ump.Judge(pitch);
                Console.WriteLine($"심판 판정: {(calledStrike ? "스트라이크!" : "볼")}");

                // 타자 스윙 (심판 판정과 투구 정보를 보냄)
                AtBatResult result = batter.Swing(calledStrike, pitch);
                Console.WriteLine($"타격 결과: {result}");

                // 카운트 업데이트 (간단 규칙)
                if (result == AtBatResult.StrikeOut)
                {
                    Console.WriteLine($"{batter.Name}이 삼진 당했습니다! 이 타석 종료.");
                    break;
                }
                else if (result == AtBatResult.Walk)
                {
                    Console.WriteLine($"{batter.Name}이 볼넷으로 걸어나갔습니다!");
                    break;
                }
                else if (result == AtBatResult.Single || result == AtBatResult.Double ||
                         result == AtBatResult.Triple || result == AtBatResult.HomeRun)
                {
                    Console.WriteLine($"{batter.Name}의 안타! 타격으로 경기의 흐름이 바뀝니다.");
                    break;
                }
                else if (result == AtBatResult.Ball)
                {
                    ballCount++;
                    Console.WriteLine($"볼 카운트: {ballCount}");
                    if (ballCount >= 4)
                    {
                        Console.WriteLine("볼넷! 타자는 1루로 갑니다.");
                        break;
                    }
                }
                else if (result == AtBatResult.Miss || result == AtBatResult.Foul)
                {
                    // 파울은 스트라이크카운트 증가(단, 2스트라이크 이후 파울은 스트라이크 증가 X)
                    if (result == AtBatResult.Foul)
                    {
                        if (strikeCount < 2)
                        {
                            strikeCount++;
                            Console.WriteLine($"스트라이크 카운트: {strikeCount}");
                            if (strikeCount >= 3)
                            {
                                Console.WriteLine($"{batter.Name} 삼진!");
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("파울 (2스트라이크 상태, 스트라이크 증가 없음)");
                        }
                    }
                    else // Miss(헛스윙)
                    {
                        strikeCount++;
                        Console.WriteLine($"헛스윙! 스트라이크 카운트: {strikeCount}");
                        if (strikeCount >= 3)
                        {
                            Console.WriteLine($"{batter.Name} 삼진!");
                            break;
                        }
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n=== 시뮬레이션 종료 ===");
        }
    }
}