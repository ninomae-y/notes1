using UnityEngine;
using UnityEngine.InputSystem;

public class NewInputTest : MonoBehaviour
{
    PlayerInput input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        //切换
        //input.SwitchCurrentActionMap("");
        //开启该动作
        input.currentActionMap.Enable();
        //跳跃按下事件
        input.actions["Jump"].performed += Jump;
        //跳跃松开事件
        input.actions["Jump"].canceled+= Jump;
        //攻击按下事件
        input.actions["Attack"].performed += Attack;
    }

    private void Update()
    {
        //获取Move的Vector2向量
        Vector2 v = input.actions["Move"].ReadValue<Vector2>();
        Debug.Log("水平轴:" + v.x + "垂直轴:" + v.y);
    }

    private void Attack(InputAction.CallbackContext obj)
    {
        Debug.Log("攻击");
    }

    private void Jump(InputAction.CallbackContext obj)
    {
        if(obj.performed)
        {
            Debug.Log("开始跳跃");
        }
        if(obj.canceled)
        {
            Debug.Log("松开跳跃");
        }
    }
}
    
 
