using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Test2 : MonoBehaviour
{
    Scene tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //获取当前场景
        Scene scene=SceneManager.GetActiveScene();
        //名称
        Debug.Log(scene.name);
        //场景是否加载完成
        Debug.Log(scene.isLoaded);
        //场景路径
        Debug.Log(scene.path);
        //场景中的游戏物体
        GameObject[] gameObjects = scene.GetRootGameObjects();
        Debug.Log(gameObjects.Length);
        //切换场景
        //SceneManager.LoadScene(1);
        SceneManager.LoadScene("Scene2",LoadSceneMode.Single);
        SceneManager.LoadScene("Scene2",LoadSceneMode.Additive);

        //创建新场景
        //tmp= SceneManager.CreateScene("abc");
        //Debug.Log(tmp.name);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
