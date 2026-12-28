using UnityEngine;

public class TransformTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
        //获取位置
        Debug.Log(transform.position);
        Debug.Log(transform.localPosition);
        //获取旋转
        Debug.Log(transform.rotation);
        Debug.Log(transform.localRotation);
        Debug.Log(transform.eulerAngles);
        //获取缩放
        Debug.Log(transform.localScale);
        //向量
        Debug.Log(transform.forward);
        Debug.Log(transform.right);
        Debug.Log(transform.up);
        */
        //父子关系
        //获取父物体
        //transform.parent.gameObject
        //子物体个数
        //Debug.Log(transform.childCount);
        //接触与子物体的父子关系
        //transform.DetachChildren();
        //获取子物体
        Transform trans=transform.Find("Child");
        transform.GetChild(0);
        //判断一个物体是不是另外一个物体的子物体
        bool res = transform.IsChildOf(transform);
        Debug.Log(res);
        //设置为父物体
        trans.SetParent(transform);
    }

    // Update is called once per frame
    void Update()
    {
        //时时刻刻都看向000点
        //transform.LookAt(Vector3.zero);
        //旋转
        //transform.Rotate(Vector3.up, 1);
        //绕某个物体旋转
        //transform.RotateAround(Vector3.zero, Vector3.up, 5);
        //移动
        //transform.Translate(Vector3.forward * 0.1f);

    }
}
