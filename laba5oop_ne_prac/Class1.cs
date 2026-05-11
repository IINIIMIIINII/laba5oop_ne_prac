using System;
using System.Collections.Generic;
using System.Text;

namespace laba5oop_ne_prac
{
    interface IParent
    {
        string Info();
        bool Method1();
        string Method2();
    }
    class Child1 : IParent
    {
        double b, c;
        public Child1(double b, double c){this.b = b;this.c = c;}
        public string Info() {return $"Лінійне рівняння: {b}x + {c} = 0";}
        public bool Method1()
        {
            if (b == 0 && c != 0)
                return false;
            else return true;
        }
        public string Method2()
        {
            double x = -c / b;
            return $"Корінь: x = {x}";
        }
    }
    class Child2 : IParent
    {
        double a, b, c;
        public Child2(double a, double b, double c){this.a = a;this.b = b;this.c = c;}

        public string Info(){return $"Квадратне рівняння: {a}x^2 + {b}x + {c} = 0";}
        public bool Method1()
        {
            double D = b * b - 4 * a * c;
            if (D < 0)
                return false;
            else return true;
        }
        public string Method2()
        {
            double D = b * b - 4 * a * c;
            double x1 = (-b + Math.Sqrt(D)) / (2 * a);
            double x2 = (-b - Math.Sqrt(D)) / (2 * a);
            return $"Корені: x1 = {x1}, x2 = {x2}";
        }
    }
}
