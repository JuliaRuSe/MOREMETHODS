using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

     class Triangle
    {
        private double a;
        private double b;
        private double c;

    public Triangle(double a)
    {
        this.a = a;
        this.b = a;
        this.c = a;
    }
    public Triangle(double a, double b, double c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public double A()
    {
        return a;
    }
    public double B()
    {
        return b;
    }
    public double C()
    {
        return c;
    }
    public double Perimetr()
    {
        return a + b + c;
    }
    public double Square()
    {
        double p = Perimetr()/2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }
    public bool TrueTriangle()
    {
        if (a + b > c && a + c > b && b + c > a)
        { return true; }
        else { return false; }
    }

}

