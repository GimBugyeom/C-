public class Pitch
{
    public string Info { get; set; }

    public Pitch(string info)
    {
        Info = info;
    }
}

public class Pitcher
{
    public string Name { get; set; }
    public float PitchSpeed { get; set; }
    public float Control { get; set; }
    private Random rand = new Random();

    public Pitcher(string name)
    {
        Name = name;
    }

    public Pitch ThrowPitch()
    {
        bool inZone = rand.NextDouble() < Control;
        float speed = PitchSpeed + (float)(rand.NextDouble() * 5 - 2.5);
        return new Pitch($"Speed: {speed} km/h, InZone: {inZone}");
    }
}
