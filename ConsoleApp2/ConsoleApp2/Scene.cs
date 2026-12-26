using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    abstract class Scene
    {
        //当前场景
        public static Scene CurrentScene= null;
        //加载新场景
        public static void LoadScene(Scene scene)
        {
            CurrentScene = scene;
        }
        //对象的字段和方法
        //是否是安全场景
        public bool isSafe;
        //包含NPC
        public NPC[] npcs;
        //获取场景名称
        public abstract string GetName();
        //场景切换
        public static void Change()
        {
            Console.WriteLine("是否回到长安？ 1.是 2.否 ");
            string str=Console.ReadLine();
            if(str =="1")
            {
                Scene.LoadScene(new ChangAn());
            }
            return;
        }

    }
    class ChangAn : Scene
    {
        public ChangAn()
        {
            isSafe = true;
            npcs = new NPC[] {new LaoWang(),new LiShen(),new QiangDaoshan()};
           
        }

        public override string GetName()
        {

            return "长安";
        }
    }

    class Qiangdaoshan:Scene
    {
        public Qiangdaoshan()
        {
            isSafe = false;
        }

        public override string GetName()
        {
            return "强盗山";
        }
    }
}
