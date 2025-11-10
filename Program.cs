using System;
using System.Linq;

class greek
{
    int i;
    string name;
    bool flag;

    public greek(int i, string name, bool flag)
    {
          this.i = i;
            this.name = name;
            this.flag = flag;
    }

    public static void Main()
    {
        greek obj = new greek(12, "tayyab" , true);
        Console.WriteLine($"i: {obj.i}, name: {obj.name}, flag: {obj.flag}");
        greek obj1 = new greek(15, "ahmed", false);
        Console.WriteLine($"i: {obj1.i}, name: {obj1.name}, flag: {obj1.flag}");


    }
}
