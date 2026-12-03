using System;
using System.Collections.Generic;

// 1. 补全接口定义：加上 DistanceTravelled 属性
public interface IRemoteControlCar
{
    int DistanceTravelled { get; }
    void Drive();
}

// 2. 让量产车实现 IRemoteControlCar 和 IComparable<ProductionRemoteControlCar>
public class ProductionRemoteControlCar : IRemoteControlCar, IComparable<ProductionRemoteControlCar>
{
    public int DistanceTravelled { get; private set; }
    public int NumberOfVictories { get; set; }

    public void Drive()
    {
        DistanceTravelled += 10;
    }

    // 实现 CompareTo 方法，按胜场数（NumberOfVictories）升序排列
    public int CompareTo(ProductionRemoteControlCar other)
    {
        if (other == null) return 1;
        return this.NumberOfVictories.CompareTo(other.NumberOfVictories);
    }
}

// 3. 让实验车实现 IRemoteControlCar
public class ExperimentalRemoteControlCar : IRemoteControlCar
{
    public int DistanceTravelled { get; private set; }

    public void Drive()
    {
        DistanceTravelled += 20;
    }
}

public static class TestTrack
{
    // 4. 调用传入车辆的 Drive() 方法
    public static void Race(IRemoteControlCar car)
    {
        car.Drive();
    }

    // 5. 将两辆车放入列表并排序返回
    public static List<ProductionRemoteControlCar> GetRankedCars(
        ProductionRemoteControlCar prc1,
        ProductionRemoteControlCar prc2)
    {
        var cars = new List<ProductionRemoteControlCar> { prc1, prc2 };
        cars.Sort(); // 会自动调用 ProductionRemoteControlCar 的 CompareTo 方法
        return cars;
    }
}
