using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Player
    {
        public int HP {  get; set; }
        public int Attact {  get; set; }
        public int SAttact {  get; set; }
        public int Level {  get; set; }
        public int ex{  get; set; }
        public int MaxHP {  get; set; }
        public bool Used {  get; set; }

        //被攻击
        public bool GetHit(Enemy enemy)
        {
            Console.WriteLine("敌人攻击力玩家，造成了" + enemy.Attack + "点伤害！");
            //减少血量
            HP-=enemy.Attack;
            //判断玩家死亡
            if(HP<=0)
            {
                return true;
            }
            return false;
        }

        public void Exper(int num)
        {
            if (num > 0)
            {
                //每杀死一个强盗加1点经验
                Console.WriteLine("获得" + num + "点经验");
                ex += num;
                //每获得3点经验升一级，并回满血
                if (ex >= 3)
                {
                    ex %= 3;
                    Level++;
                    Console.WriteLine("升级成功,当前等级为：" + Level + "级,血量已回满");
                    HP = MaxHP;
                }
            }
            else
            {
                //失去经验
                Console.WriteLine("失去"+Math.Abs(num)+"点经验");
                ex += num;
                if (ex < 0)
                {
                    ex = 0;
                    if (Level > 0)
                    {
                        Level--;
                        Console.WriteLine("等级下降，当前等级为：" + Level + "级");
                    }
                }
            }
        }
    }
}
