using UnityEngine;

public class TimeTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //游戏从开始到现在所有的时间
        //Debug.Log(Time.time);
        //时间缩放数值
        Debug.Log(Time.timeScale);
        //Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
