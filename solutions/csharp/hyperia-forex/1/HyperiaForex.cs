using System;

public struct CurrencyAmount
{
    private decimal amount;
    private string currency;

    public CurrencyAmount(decimal amount, string currency)
    {
        this.amount = amount;
        this.currency = currency;
    }

    private static void CheckCurrency(CurrencyAmount left, CurrencyAmount right)
    {
        if (!string.Equals(left.currency, right.currency, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Currencies do not match."); // 补上了 new
    }

    // 1. 相等性运算符
    public static bool operator ==(CurrencyAmount left, CurrencyAmount right)
    {
        CheckCurrency(left, right);
        return left.amount == right.amount;
    }

    public static bool operator !=(CurrencyAmount left, CurrencyAmount right) => !(left == right);

    // 2. 比较运算符
    public static bool operator >(CurrencyAmount left, CurrencyAmount right)
    {
        CheckCurrency(left, right);
        return left.amount > right.amount;
    }

    public static bool operator <(CurrencyAmount left, CurrencyAmount right)
    {
        CheckCurrency(left, right);
        return left.amount < right.amount;
    }

    // 3. 算术运算符
    public static CurrencyAmount operator +(CurrencyAmount left, CurrencyAmount right)
    {
        CheckCurrency(left, right);
        return new CurrencyAmount(left.amount + right.amount, left.currency);
    }

    public static CurrencyAmount operator -(CurrencyAmount left, CurrencyAmount right)
    {
        CheckCurrency(left, right);
        return new CurrencyAmount(left.amount - right.amount, left.currency);
    }

    public static CurrencyAmount operator *(CurrencyAmount left, decimal multiplier) =>
        new CurrencyAmount(left.amount * multiplier, left.currency);

    public static CurrencyAmount operator *(decimal multiplier, CurrencyAmount right) =>
        new CurrencyAmount(multiplier * right.amount, right.currency);

    public static CurrencyAmount operator /(CurrencyAmount left, decimal divisor) =>
        new CurrencyAmount(left.amount / divisor, left.currency);

    // 4. 类型转换运算符（改为 implicit 转 decimal，explicit 转 double）
    public static implicit operator decimal(CurrencyAmount c) => c.amount;

    public static explicit operator double(CurrencyAmount c) => (double)c.amount;
}