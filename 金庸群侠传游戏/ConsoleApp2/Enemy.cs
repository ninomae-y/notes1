using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Enemy
    {
        //名称
        public string Name {  get; set; }
        //生命值
        public int HP {  get; set; }
        //攻击力
        public int Attack {  get; set; }
        public bool GetHit(Player player)
        {
            //判断是否进行了暴击
            if(new Random().Next(0,100)<player.SAttact)
            {
                //暴击
                Console.WriteLine("玩家攻击了" + Name + "造成了" + player.Attact * 2 + "点暴击伤害");
                //减血
                HP -= player.Attact * 2;
            }
            else
            {
                //普通攻击
                Console.WriteLine("玩家攻击了" + Name + "造成了" + player.Attact  + "点伤害");
                //减血
                HP-= player.Attact ;
            }
            //判断敌人有没有死亡
            if(HP<=0)
            {
                //敌人死亡
                Console.WriteLine("玩家击败了" + Name + "!");
                return true;
            }
            return false;
        }
    }

    class Qiangdao:Enemy
    {
        public Qiangdao()
        {
            Name = "强盗";
            Attack = 10;
            HP = 50;
        }
    }

    class Bigqiangdao : Enemy
    {
        public Bigqiangdao()
        {
            Name = "大强盗";
            Attack = 30;
            HP = 60;
        }
    }

}
