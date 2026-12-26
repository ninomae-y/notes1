using JetBrains.Annotations;
using UnityEngine;

public class Test : MonoBehaviour
{
    //
    public GameObject go;
    void Start()
    {
#if false
        Debug.Log("这是一个Debug文本");
        Debug.LogWarning("这是一个警告");
        //Debug.LogError("这是一个错误");

        //是真正的激活状态，就是是否显示出来了
        Debug.Log(go.activeInHierarchy);
        //自己的激活属性，代表激活状态的✅有没有被打上
        Debug.Log(go.activeSelf);
#endif

    }

    private void Update()
    {
#if false
        //画一条从（1,0,0）到（1,3,1）的黄色线段，只显示一帧
        Debug.DrawLine(new Vector3(1, 0, 0), new Vector3(1, 3, 1),Color.yellow);
        //画一条从（1,0,0）沿着（0,1,0）方向长1的红色射线，只显示一帧
        Debug.DrawRay(new Vector3(1, 0, 0), new Vector3(0, 1, 0), Color.red);
#endif
    }
}
