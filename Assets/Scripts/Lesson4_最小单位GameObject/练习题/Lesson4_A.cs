using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson4_A : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

        //先找到 后做
        //找到场景中名字叫Lesson4_B的对象
        GameObject B =  GameObject.Find("Lesson4_B");
        //再得到该对象上挂载的某一个脚本  然后进行操作即可
        Lesson4_B lb = B.GetComponent<Lesson4_B>();
        if (lb != null)
        {
            lb.enabled = false;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
