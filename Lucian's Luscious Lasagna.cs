class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;
    }

    public int RemainingMinutesInOven(int a)
    {
        return 40 - a;
    }

    public int PreparationTimeInMinutes(int a)
    {
        return a * 2;
    }

    public int ElapsedTimeInMinutes(int a, int b)
    {
        return a * 2 + b;
    }
}
