using laba5oop_ne_prac;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

for (int i = 0; i < 5; i++)
{
    try
    {
        double a, b, c;

        Console.WriteLine("Введіть число a: ");
        a = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введіть число b: ");
        b = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введіть число c: ");
        c = Convert.ToDouble(Console.ReadLine());
        IParent new_Child;

        if (a == 0) {new_Child = new Child1(b, c);}
        else {new_Child = new Child2(a, b, c);}
        Console.WriteLine(new_Child.Info());
        if (new_Child.Method1()) {Console.WriteLine(new_Child.Method2());}
        else {Console.WriteLine("Рівняння не має коренів.");}

        Console.WriteLine("-------------------------");
    }
    catch { i--; Console.WriteLine("Помилка вводу данних. Спробуйте знову."); Console.WriteLine("-------------------------"); }
}
