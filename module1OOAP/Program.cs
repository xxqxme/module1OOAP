using System;
using System.Collections.Generic;

public interface IFacade
{
    double GetPrice();
    string GetInfo();
}

public class SolidFacade : IFacade
{
    private double area;
    private double pricePerM2;
    private string material;

    public SolidFacade(double area, double pricePerM2, string material)
    {
        this.area = area;
        this.pricePerM2 = pricePerM2;
        this.material = material;
    }

    public double GetPrice() => area * pricePerM2;

    public string GetInfo() =>
        $"Суцільний фасад ({material}), площа: {area}, цiна: {GetPrice()}";
}

public class GlassFacade : IFacade
{
    private double area;
    private double pricePerM2;
    private string material;

    public GlassFacade(double area, double pricePerM2, string material)
    {
        this.area = area;
        this.pricePerM2 = pricePerM2;
        this.material = material;
    }

    public double GetPrice() => area * pricePerM2;

    public string GetInfo() =>
        $"Вітрина ({material}), площа: {area}, цiна: {GetPrice()}";
}

public interface IFacadeFactory
{
    IFacade CreateSolid(double area);
    IFacade CreateGlass(double area);
}

public class WoodFactory : IFacadeFactory
{
    public IFacade CreateSolid(double area) =>
        new SolidFacade(area, 1000, "Дерево");

    public IFacade CreateGlass(double area) =>
        new GlassFacade(area, 1200, "Дерево");
}

public class PlasticFactory : IFacadeFactory
{
    public IFacade CreateSolid(double area) =>
        new SolidFacade(area, 700, "Пластик");

    public IFacade CreateGlass(double area) =>
        new GlassFacade(area, 900, "Пластик");
}

class Program
{
    static void Main()
    {
        IFacadeFactory factory = new WoodFactory();

        List<IFacade> order = new List<IFacade>();

        order.Add(factory.CreateSolid(2));
        order.Add(factory.CreateGlass(1.5));

        double total = 0;

        foreach (var facade in order)
        {
            Console.WriteLine(facade.GetInfo());
            total += facade.GetPrice();
        }

        Console.WriteLine("Загальна вартiсть: " + total);
    }
}