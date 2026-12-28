using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestNS;
using System.Collections;
using System.Collections.Generic;

namespace ConsoleApp1
{
#if false
    class Enemy
    {
        public string name;
        public int hp;

        public virtual void Attact()
        {
            Console.WriteLine("敌人发起攻击");
        }

        public Enemy()
        {

        }

        public Enemy(string name)
        {

        }

        public int add(int a,int b)
        {
            return a + b;
        }

        public double add(double a,double b)
        {
            return a + b;
        }

        public int add(int a,int b,int c)
        {
            return a + b + c;
        }
    }
  
    class Slime:Enemy
    {
        public override void Attact()
        {
            base.Attact();
            Console.WriteLine("史莱姆发起攻击");
        }
        public void Move()
        {
            Console.WriteLine("史莱姆移动中");
        }
    }

    public class Tools
    {
        public static int num;

        static Tools()
        {

        }

        public static int add(int a, int b)
        {
            return a + b;
        }

        public void run()
        {
            add(1, 2);
        }
    }

    abstract class Animal
    {
        public abstract void run();

        public abstract void eat();
    }

    class Dog:Animal
    {
        public override void run()
        {
            Console.WriteLine("狗在跑步");
        }

        public override void eat()
        {
            Console.WriteLine("吃狗粮");
        }
    }


    class Animal
    {

    }

    class Dog:Animal,IWeight
    {
        public int getWeight()
        {
            return 10;
        }
    }

    class Item
    {

    }

    class Book : Item,IWeight
    {
        public int getWeight()
        {
            return 20;
        }
    }

    interface IWeight
    {
        int getWeight();
    }

    public class Calc<T>
    {
        public void Swap(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }

        //public void Swap(ref double a,ref double b)
        //{
        //    double temp = a;
        //    a = b;
        //    b= temp;
        //}
    }
#endif

    internal class Program
    {
        static void Main(string[] args) 
        {
#if false
            Slime slime = new Slime();
            slime.add(1, 2);
            slime.add(1.0, 2.3);
            slime.add(1, 2, 3);
            slime.Attact();
            Tools.add(1, 2);

        /*
        class Person
        {
            public string name="李逍遥";
            public int age;
            public void test()
            {
                Console.WriteLine(name);
            }

            public Person(string cName,int  cAge) 
            {
                this.name = cName;
                this.age = cAge;
                Console.WriteLine("创建了对象");
            }

            ~Person()
            {
                name = "已销毁";
                age = 0;
            }
        }
        */
 /*       static int calc(int a,int b,int c=2)
        {
            int num = a + b * c*3;
            Console.WriteLine(num);
            return num;
        }
 */
        /*struct Person 
        {
            public string Name;
            public int age;
            public State state;
        }
        enum State
        {
            idle=10,
            walk,
            run,
            jump=22,
            attack,
            die

        }
        */
        /*
        static void test(ref int n,out int o)
        {
            n++;
            Console.WriteLine(n);
            o = 9;
        }
        */
            /*
            Person person = new Person("李逍遥", 19);
            Person person2 = new Person("王小虎",22);
            */
            /*
            int a = 2;
            int b;
            test(ref a,out b);
            Console.WriteLine(b);
            */
            /*
            int n=calc(4,5);
            Console.WriteLine(n);
            */
            /*Person person1 = new Person();
            person1.Name = "李逍遥";
            person1.age = 20;
            person1.state = State.idle;
            Person person2= new Person();
            person2.Name = "王小虎";
            person2.age = 30;
            Person person3 = person1;
            person1.age = 10;
            Console.WriteLine((int)person3.state);
            */

            /*
            int hp;
            hp = 10;
            hp = 7;
            bool isOpen = false;
            isOpen = true;
            int mp = 10;
            float speed = 1.0f;
            double speed2 = 1.0;
            const int attack = 10;
            */
            /*
            string name = "k/";
            name = "ss";
            Console.WriteLine(name);
            name = "张" + "无忌"+5;
            int length = name.Length;
            Console.WriteLine(name);
            Console.WriteLine(length);
            bool res = name.Contains("5");
            //name = "";
            //name = null;
            res = string.IsNullOrEmpty(name);
            Console.WriteLine(res);
            string newName= name.Replace("11", "");
            Console.WriteLine(newName);
            name = "sd\"df\\/sd//dd\nef";
            name = @"abc\ndef";
            Console.WriteLine(name);
            */
            /*
            string item0 = "血瓶";
            string item1 = "蓝瓶";
            string[] items = new string[4];
            string[] items2 = new string[] {"1","2","3","4"};
            items[0] = "5";
            items[1] = "6";
            */
            /*
            int a = 2/3;
            a++;
            a = a + 1;
            ++a;
            int num = 1;
            num += 1;
            num = num + 1;
            */
            /*
            int a = 10;
            int b = 20;
            bool res = a < b;
            res = true && false;
            res = a > 5 || b > 5;
            res = !true;
            Console.WriteLine(res);
            */
            /*
            int a = 1;
            long b = 1;
            int c = 1;
            c = a;
            a = (int)b;
            b = a;
            a = (int)(b + c);
            object obj = a;
            a = (int)obj;
            */
            /*
            int hp =11+;
            if (hp == 0)
            {
                Console.WriteLine("角色死亡");
            }
            else if (hp <= 3)
            {
                Console.WriteLine("角色危险");
            }
            else
            {
                Console.WriteLine("角色健康");
            }
            */
            /*
            int state = 0;
            switch (state)
            {
                case 0:
                    Console.WriteLine("空闲");
                    break;
                case 1:
                    Console.WriteLine("师门任务");
                    break;
                default:
                    Console.WriteLine("状态错误");
                    break;

            }
            int a = 4;
            int b = 7;
            int c;
            c = a > b ? a : b;
            */
            /*
            int a = 6;
            while(a<5)
            {
                Console.WriteLine(a);
                a++;
            }
            do {

            } while (a<5);
            for(int i=0;i<5;i++)
            {
                Console.WriteLine(i);
            }
            string[] names = new string[] { "1","2","3","4"};
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine(names[i]);
            }
            foreach(string name in names)
            {
                   Console.WriteLine(name);
            }
            */
            /*
            int[] nums = new int[] {8,4,13,6,1 };
            for(int i=0;i<nums.Length-1; i++)
            {
                for(int j=0;j<nums.Length-1-i;j++)
                {
                    if (nums[j] > nums[j+1])
                    {
                        int tmp = nums[j + 1];
                        nums[j + 1] = nums[j];
                        nums[j] = tmp;
                    }
                }
            }
            foreach (int n in nums)
            { 
                Console.WriteLine(n);
            }
            */

            Book book= new Book();
            Item item = book;
            IWeight weight = new Book() ;
            weight.getWeight();
            Book book2 = (Book)item;

            int a=2, b=23;
            Calc<int> calc = new Calc<int>();
            calc.Swap(ref a, ref b);

            //int[] a = new int[]{ 1,2,3};
            //ArrayList array = new ArrayList();
            //array.Add(1);
            //array.Add(2);
            //array[0] = 44;
            //array.Remove(2);//删除2
            //array.RemoveAt(0);//删除第0个
            //Console.WriteLine(array.Count);
            Hashtable ht=new Hashtable();
            ht.Add("name","李逍遥");
            ht.Add("age", 17);
            ht["name"] = "王小虎";
            ht.Remove("name");
            Console.WriteLine(ht.Count);
            Console.ReadKey();

            List <int> list=new List<int> ();
            list.Add(0);
            list.Add(1);
            list[0] = 3;
            list.Insert(1, 5);
            list.Remove(5);
            list.RemoveAt(0);
            list.Clear();
            int count = list.Count();
            bool res=list.Contains(0);
            foreach (int i in list)
            {

            }
            Dictionary<string,string>die=new Dictionary<string,string>();
            die.Add("name", "x");
            die["age"] = "33";
            die.Remove("name");
            die.Clear();
            int count1 = die.Count;
            res=die.ContainsKey("name");
            res=die.Keys.Contains("name");
            res = die.ContainsValue("x");
            res=die.Values.Contains("x");
            foreach(KeyValuePair<string,string> pair in die)
            {
                string key = pair.Key;
                string value = pair.Value;
            }
            var res2 = die.ContainsKey("name");
#endif 
            Test test= new Test();
            test.run();
            //if(test==null)
            //{
            //    Console.WriteLine("test是空引用");
            //}
            Console.ReadKey();
        }
    }
}
