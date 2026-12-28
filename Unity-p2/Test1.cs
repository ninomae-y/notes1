using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //系统需要时时刻刻判断我们有没有输入
        //鼠标的输入,点击：0左键 1右键 2滚轮
        if(Input.GetMouseButtonDown(0))
        {
            Debug.Log("按下鼠标左键");
        }
        //持续按下鼠标按键
        if (Input.GetMouseButton(0))
        {
            Debug.Log("每一帧都会调用");
        }
        //鼠标按键抬起
        if(Input.GetMouseButtonUp(0))
        {
            Debug.Log("抬起鼠标左键");
        }
        //键盘按键输入
        if (Input.GetKeyDown(KeyCode.A))
        {
            Debug.Log("按下A键");
        }
        if (Input.GetKey("a"))
        {
            Debug.Log("持续A键");
        }
        if (Input.GetKeyUp(KeyCode.A))
        {
            Debug.Log("松开A键");
        }
        //虚拟轴
        float horizontal = Input.GetAxis("Horizontal");
        if(horizontal!=0)
        {
            Debug.Log(horizontal);
        }
        //虚拟按键
        if (Input.GetButtonDown("Jump"))
        {
            Debug.Log("按下空格");
        }
        if (Input.GetButton("Jump"))
        {
            Debug.Log("空格");
        }
        if (Input.GetButtonUp("Jump"))
        {
            Debug.Log("松开空格");
        }
    }
}
