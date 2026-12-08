static class AssemblyLine
{
    public static double SuccessRate(int speed)=> speed switch
    {
        10 => 0.77,
        9 => 0.8,
        >=5 and <=8 => 0.9,
        >=1 and <=4 => 1,
        _ => 0
    };

    public static double ProductionRatePerHour(int speed)
    {
        return SuccessRate(speed)*speed*221;
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        return (int)ProductionRatePerHour(speed)/60;
    }
}
