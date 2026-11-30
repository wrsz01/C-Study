
static class SavingsAccount
{
    public static float InterestRate(decimal balance) => balance switch
    {

        < 0 => 3.213f,
        >= 5000 => 2.475f,
        >= 1000 => 1.621f,
        _ => 0.5f
    };


    public static decimal Interest(decimal balance)
    {
        return balance * (decimal)InterestRate(balance) / 100m;
    }

    public static decimal AnnualBalanceUpdate(decimal balance)
    {
        return balance + Interest(balance);
    }

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        decimal total = balance;
        int year = 0;
        while (total < targetBalance)
        {
            total += Interest(total);
            year++;
        }
        return year;
    }
}
