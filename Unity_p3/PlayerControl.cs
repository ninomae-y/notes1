using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Security.Cryptography;

public class PlayerControl : MonoBehaviour
{
    public Terrain[] terrains;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //获取水平轴
        float horizontal = Input.GetAxis("Horizontal");
        //获取垂直轴
        float vertical = Input.GetAxis("Vertical");
        //得到一个玩家要移动的向量
        Vector3 dir = new Vector3(horizontal, 0, vertical);
        if(dir!=Vector3.zero)
        {
            //移动
            transform.Translate(dir * Time.deltaTime*3);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //当前地形的名称
        string name = collision.gameObject.name;
        //Debug.Log(name);
        //重新命名
        name = name.Replace("Terrain_(", "").Replace(")", "");
        //,分割
        string[] pos_s = name.Split(",");
        //得到x和z的偏移数值
        float x = float.Parse(pos_s[0]);
        float z = float.Parse(pos_s[2]);
        //计算出周围地面
        List<string> names = new List<string>();
        for (int i = -5; i <= 5; i += 5)
        {
            for (int j = -5; j <= 5; j += 5)
            {
                //拼接游戏周围地面的名称，Format拼接字符串
                string tmp = string.Format("Terrain_({0:0.00}, 0.00, {1:0.00})", x + i, z + j);
                //Debug.Log(tmp);
                names.Add(tmp);
            }
        }
        //激活周围地面
        foreach (string tmp in names)
        {
            //显示
            SetTerrain(tmp, true);
        }
        //隐藏远处看不到的地面
        foreach (Terrain terrain in terrains)
        {
            //如果是看不到的地面
            if (!names.Contains(terrain.name))
            {
                //隐藏
                SetTerrain(terrain.name, false);
            }
        }
    }

    void SetTerrain(string name, bool active)
    {
        foreach (Terrain terrain in terrains)
        {
            //判断地形是否包含该名称
            if (terrain.name == name)
            {
                terrain.gameObject.SetActive(active);
            }
        }
    }
}
