using UnityEngine;

public class TimeTest : MonoBehaviour
{
    float timer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //游戏从开始到现在所有的时间
        //Debug.Log(Time.time);
        //时间缩放数值
        //Debug.Log(Time.timeScale);
        //Time.timeScale = 0f;
        //固定的时间间隔
        //Debug.Log(Time.fixedDeltaTime);

    }

    // Update is called once per frame
    void Update()
    {
        //时间自增
        timer += Time.deltaTime;
        //Debug.Log(Time.deltaTime);
        //5秒后
        if(timer>5)
        {
            Debug.Log("大于5秒了");
            timer = 0;
        }
    }
}
