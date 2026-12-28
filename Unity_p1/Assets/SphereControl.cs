using UnityEngine;

public class SphereControl : MonoBehaviour
{
    public GameObject prefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //获取脚本所挂载的游戏物体本身
        //GameObject go = this.gameObject;
        //打印物体名字
        //Debug.Log(go.name);
        //打印物体标签
        //Debug.Log(go.tag);
        //打印物体所在图层的编号
        //Debug.Log(go.layer);

        //获取激活状态
        //Debug.Log(go.activeInHierarchy);
        //Debug.Log(go.activeSelf);
        //设置激活状态
        //go.SetActive(false);
        //获取组件
        //1.获取Transform组件
        Transform trans = this.transform;
        //2.获取其他组件
        Collider collider=this.GetComponent<Collider>();
        collider.enabled = false;
        //3.获取父物体组件
        Test test=this.GetComponentInParent<Test>();
        //4.获取子物体组件
        CapsuleCollider cc = this.GetComponentInChildren<CapsuleCollider>();
        //动态添加组件
        AudioSource audio = gameObject.AddComponent<AudioSource>();
        //通过物体名称找到物体
        //GameObject cube1= GameObject.Find("Cube (1)");
        //cube1.name = "new cube";
        //通过标签找到物体
        //cube1 = GameObject.FindWithTag("Person");
        //cube1.name = "new cube1";
        //GameObject.FindGameObjectsWithTag("Person");
        //通过代码实例化预制体
        GameObject cube1= Instantiate(prefab, Vector3.zero, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
