using UnityEngine;

public class Test2 : MonoBehaviour
{
    private int a = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
#if false
        Debug.Log("Start2");
        a = 5;
#endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
