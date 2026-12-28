using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Test
    {
        public delegate void TestDelegate();
        TestDelegate testDelegate;
        public void run()
        {
            //testDelegate = add;
            //testDelegate();
            //testDelegate = add2;
            //testDelegate();
            //test(null);
            //testDelegate += add;
            //testDelegate += add2;
            //testDelegate();
            //testDelegate -= add;
            testDelegate = delegate ()
            {
                Console.WriteLine("计算完成3");
            };
            testDelegate = () =>
            {
                Console.WriteLine("计算完成4");
            };
            testDelegate();
        }

        public void add()
        {
            Console.WriteLine("计算完成");
        }

        public void add2()
        {
            Console.WriteLine("计算完成2");
        }



        public void test(TestDelegate td)
        {
            if (td != null)
            {

            }
        }
    }
}
