using System;
using System.Security.AccessControl;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        //lab_6_1 lab_6_1 = new lab_6_1();
        //lab_6_1.Main();

        //lab_6_2 lab_6_2 = new lab_6_2(); // Create object
        //lab_6_2.TaskMain();

        lab_6_3 obj = new lab_6_3();
        await obj.Main();
    }
}