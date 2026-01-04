using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Lesson4 : MonoBehaviour
{
    public GameObject myObj;


    // Start is called before the first frame update
    void Start()
    {
        print(this.gameObject.name);
        this.gameObject.name = "Lesson4唐老狮改名";
        print(this.gameObject.name);

        print(this.gameObject.activeSelf);

        print(this.gameObject.isStatic);

        print(this.gameObject.layer);

        print(this.gameObject.tag);

        print(this.gameObject.transform.position);



        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = "唐老狮创建的立方体";


        GameObject obj2 = GameObject.Find("唐老狮");
        if(obj2 !=null)
        {
            print(obj2.name);
        }
        else
        {
            print("没有找到");
        }

        GameObject obj3 = GameObject.FindWithTag("Player");
        if (obj3 != null)
        {
            print("根据tag找的对象"+obj3.name);
        }
        else
        {
            print("根据tag没有找到");
        }


        GameObject[] objs = GameObject.FindGameObjectsWithTag("Player");
        print("找到tag为Player对象的个数" + objs.Length);



        GameObject obj5 = GameObject.Instantiate(myObj);

        //GameObject.Destroy(obj5);

        GameObject.Destroy(obj5, 5);


        GameObject obj6 = new GameObject();
        GameObject obj7 = new GameObject("唐老狮创建的空物体");
        GameObject obj8 = new GameObject("顺便加脚本的空物体", typeof(Lesson2), typeof(Lesson1));


        Lesson1 les1 = obj6.AddComponent(typeof(Lesson1)) as Lesson1;
        Lesson2 les2 = obj6.AddComponent<Lesson2>();


        if(this.gameObject.CompareTag("Player"))
        {
            print("对象的标签 是Player");

        }
        if(this.gameObject.tag=="Player")
        {
            print("对象的标签是  Player");
        }


        obj6.SetActive(false);
        obj7.SetActive(false);
        obj8.SetActive(false);
 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
