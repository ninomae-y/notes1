using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ConsoleApp2
{
    internal class Game
    {
        //声明玩家对象
        Player player;

        // <summary>清空控制台输入缓冲区里积压的按键</summary>
        private static void ClearInputBuffer()
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);   // true = 读取但不回显到屏幕上
            }
        }

        public void Start()
        {
            //提示
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("欢迎来到金庸群侠传的世界！");
            Thread.Sleep(1000);
            Console.WriteLine("你喜欢挑战吗? 1.喜欢 2.不喜欢");
            //输入
            string str=Console.ReadLine();
            player= new Player();
            if(str=="1")
            {
                //喜欢
                player.HP = player.MaxHP=70;
                player.Attact = 20;
                player.SAttact = 30;
                player.Level = 0;
                player.ex = 0;
            }
            else
            {
                //不喜欢
                player.HP = player.MaxHP = 100;
                player.Attact = 25;
                player.SAttact = 10;
                player.Level = 0;
                player.ex = 0;
            }
            Thread.Sleep(1000);
            Console.WriteLine("主角创建成功,属性为 血量："+player.HP+" 攻击力："+player.Attact+" 暴击率："+player.SAttact);
            Console.ForegroundColor= ConsoleColor.White;

            //初始化游戏场景
            Scene.LoadScene(new ChangAn());
            //游戏循环
            while(true)
            {
                if(Scene.CurrentScene.isSafe)
                {
                    //当前在安全场景
                    //拼接字符串
                    string sceneStr = Scene.CurrentScene.GetName()+":";
                    //遍历NPC
                    for(int i = 0;i<Scene.CurrentScene.npcs.Length;i++)
                    {
                        sceneStr += i + "." + Scene.CurrentScene.npcs[i].GetName();
                    }
                    //显示出来
                    Console.ForegroundColor= ConsoleColor.Yellow;
                    Console.WriteLine();
                    Console.WriteLine(sceneStr);
                    Console.ForegroundColor=ConsoleColor.White;
                    //玩家输入选择
                    string indexStr=Console.ReadLine();
                    int index = int.Parse(indexStr);
                    //拿到当前想对话的NPC了
                    NPC npc=Scene.CurrentScene.npcs[index];
                    //与NPC对话
                    string selectStr= npc.Say();
                    //交给NPC自己判断回答，要不要切换场景
                    Scene nextScene = npc.GetNextScene(selectStr);
                    if (nextScene != null)
                    {
                        Scene.LoadScene(nextScene);
                    }
                    //显示玩家选择的结果
                    Console.WriteLine("你选择的结果是："+selectStr);
                    Thread.Sleep(1000);
                    npc.Onselect(selectStr, player);
                }
                else 
                {
                    //当前在危险场景
                    //按下回车进行移动
                    Console.WriteLine("按下回车键前进");
                    ClearInputBuffer();     // 先丢弃战斗期间/历史攒下的所有按键
                    Console.ReadLine();
                    //判断是否遇到敌人
                    Enemy enemy = null;
   
                    if (new Random().Next(0,100)<50)
                    {

                        //创建敌人
                        Console.WriteLine("遇见敌人，可选择难度！  1.强盗  2.大强盗");
                        string str1 = Console.ReadLine();
                        if (str1 == "1")
                        {
                            enemy = new Qiangdao();
                            Thread.Sleep(1000);
                        }
                        else if (str1 == "2")
                        {
                            enemy = new Bigqiangdao();
                            Thread.Sleep(1000);
                        }
                        bool isPlayer = true;
                        while(true)
                        {
                            if (isPlayer)
                            {
                                //玩家攻击，下一次就是敌人攻击
                                isPlayer = false;
                                //计算伤害
                                bool res = enemy.GetHit(player);
                                if (res)
                                {
                                    //敌人死亡，
                                    Console.WriteLine("玩家胜利");
                                    if(enemy.Name=="大强盗")
                                    {
                                        player.Exper(2);
                                    }
                                    else
                                    {
                                        player.Exper(1);
                                    }
                                    if(player.Level==5)
                                    {
                                        Console.WriteLine("恭喜通关");
                                        return;
                                    }
                                    Scene.Change();
                                    break;
                                }
                            }
                            else
                            {
                                //敌人攻击，下一次就是玩家攻击
                                isPlayer = true;
                                //计算伤害
                                bool res = player.GetHit(enemy);
                                if(res)
                                {
                                    //玩家死亡，游戏结束
                                    Console.WriteLine("玩家死亡，游戏结束");
                                    return;
                                    Console.ReadLine();
                                }
                            }
                            Thread.Sleep(1000);
                        }
                    }
                }
            }
        }
    }
}
