public class Batter
{
    public string Name { get; set; }
    public float Contact { get; set; } // 0.0 ~ 1.0
    public float Power { get; set; } // 0.0 ~ 1.0


    private Random rand = new Random();


    public Batter(string name)
    {
        Name = name;
    }


    // 스윙
    public AtBatResult Swing(bool isCalledStrike, Pitch pitch)
    {
        double hitChance = Contact - (pitch.Speed / 200); // 단순 확률 계산
        double roll = rand.NextDouble();


        if (isCalledStrike)
        {
            if (roll > hitChance) return AtBatResult.Miss;
        }
        else
        {
            if (roll > hitChance) return AtBatResult.Ball;
        }


        // 맞으면 Power에 따라 결과 결정
        double powerRoll = rand.NextDouble();
        if (powerRoll < Power * 0.1) return AtBatResult.HomeRun;
        else if (powerRoll < Power * 0.3) return AtBatResult.Triple;
        else if (powerRoll < Power * 0.6) return AtBatResult.Double;
        else return AtBatResult.Single;
    }
}