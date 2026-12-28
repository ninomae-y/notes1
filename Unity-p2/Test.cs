using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Assets路径 移动端、主机游戏可读不可写  PC端：可读可写
        Debug.Log(Application.dataPath + "/test.txt");
        //持久化路径可读可写
        Debug.Log(Application.persistentDataPath);
        //Assets下面的streamAssetsPath路径
        Debug.Log(Application.streamingAssetsPath);
        //临时文件
        Debug.Log(Application.temporaryCachePath);
        //后台运行
        Debug.Log(Application.runInBackground);
        //打开一个网址
        Application.OpenURL("http://...");
        //退出
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
