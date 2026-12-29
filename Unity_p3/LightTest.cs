using UnityEngine;

public class LightTest : MonoBehaviour
{

    //灯光组件
    private Light light;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //获取灯光组件
        light = GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        //鼠标左键开启灯光
        if(Input.GetMouseButtonDown(0))
        {
            light.enabled = true;
        }
        //鼠标右键关闭灯光
        if (Input.GetMouseButtonDown(1))
        {
            light.enabled=false;
        }

        //获取鼠标滚轮数值
        float value = Input.GetAxis("Mouse ScrollWheel");
        //修改灯光强度
        light.intensity += value;
        //修改灯光范围
        light.range+= value;
    }
}
