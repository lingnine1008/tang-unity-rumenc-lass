using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Lesson3 : MonoBehaviour
{
    public Lesson3 otherLesson3; 
    // Start is called before the first frame update
    void Start()
    {
        print(this.gameObject.name);

        print(this.transform.position); //位置
        print(this.transform.eulerAngles); //角度
        print(this.transform.lossyScale);  //缩放大小

        //this.enabled = false;



        ////获取别的信息
        //print(otherLesson3.gameObject.name);
        //print(otherLesson3.transform.position);



        Lesson3_test t = this.GetComponent("Lesson3_test") as Lesson3_test;
        print(t);


        t = this.GetComponent(typeof(Lesson3_test)) as Lesson3_test;
        print(t);


        //泛型
        t = this.GetComponent<Lesson3_test>();
        print(t);



        Lesson3[] array = this.GetComponents<Lesson3>();
        print(array.Length);
        List<Lesson3> list = new List<Lesson3>();
        this.GetComponents<Lesson3>(list);
        print(list.Count);


        t = this.GetComponentInChildren<Lesson3_test>();
        print(t);


        //数组形式
        Lesson3_test[] Its = this.GetComponentsInChildren<Lesson3_test>(true);
        print(Its.Length);

        //list形式
        List<Lesson3_test> list2 = new List<Lesson3_test>();
        this.GetComponentsInChildren<Lesson3_test>(true, list2);


        //单个脚本
        t = this.GetComponentInParent<Lesson3_test>();
        print(t);
        //多个脚本
        Its = this.GetComponentsInParent<Lesson3_test>();
        print(Its.Length);


    }


}
