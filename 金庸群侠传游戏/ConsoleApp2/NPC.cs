using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    abstract class NPC
    {
        //名字
        public abstract string GetName();
        //对话内容
        public abstract string GetContent();
        //开始对话
        public String Say()
        {
            //NPC先说话
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(GetName()+":"+GetContent());
            Console.ForegroundColor = ConsoleColor.White;
            //玩家回复
            string str=Console.ReadLine();
            return str;
        }

        //玩家回答后要不要切换场景，默认不切换
        public virtual Scene GetNextScene(string select)
        {
            return null;
        }

        public virtual void Onselect(string select,Player player) 
        { 
            
        }

    }

    class LaoWang : NPC
    {
        public override string GetName()
        {
            return "老王";
        }

        public override string GetContent()
        {
            return "给我500万，我帮你实现一个梦想! 1.好的，太好了！ 2.骗子";
        }

        public override void Onselect(string select, Player player)
        {
            if(select=="1")
            {
                player.Exper(-3);
            }
        }
    }

    class LiShen : NPC
    {
        public override string GetName()
        {
            return "李婶";
        }

        public override string GetContent()
        {
            return "吃不吃面条，免费的! 1.吃！ 2.骗子";
        }

        public override void Onselect(string select, Player player)
        {
            if(select =="1")
            {
                if(player.Used)
                {
                    //吃过了
                    Console.WriteLine("已经吃过了");
                }
                else 
                {
                    player.Used = true;
                    //获得2经验
                    player.Exper(2);
                }
            }
            else
            {
                return;
            }
        }
    }

    class QiangDaoshan : NPC
    {
        public override string GetName()
        {
            return "强盗山";
        }

        public override string GetContent()
        {
            return "是否前往强盗山？ 1.是 2.否";
        }

        //重写：只有这个 NPC 知道"1"代表前往强盗山
        public override Scene GetNextScene(string select)
        {
            if (select == "1")
            {
                return new Qiangdaoshan();   // 注意是小写 s，指 Scene.cs 里的场景类
            }
            return null;
        }

    }
}
