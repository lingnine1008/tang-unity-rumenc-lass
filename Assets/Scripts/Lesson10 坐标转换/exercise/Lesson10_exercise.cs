using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson10_exercise : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
      


    }

    [ContextMenu("左前方创建空物体")]

    void TestFun1()
    {
        #region 练习题1
        //一个物体A 不管在什么位置  写一个方法，只要执行这个方法
        //就可以在它左前方（-1，0，1）处创建一个空物体

        Vector3 pos = this.transform.TransformPoint(new Vector3(-1,0,1)); //将相对自己左前方的点 转化成 世界坐标点
        GameObject obj = new GameObject("左前方物体");
        obj.transform.position = pos;



        #endregion

      

    }

    [ContextMenu("面前创建三个球体")]
    void TestFun2()
    {
        #region 练习题2
        //一个物体A 不管在什么位置 写一个方法
        //只要执行这个方法  就可以在它前面创建出 3个球体
        //位置分别为 001 002 003

        //GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        //obj.transform.position = this.transform.TransformPoint(new Vector3(0, 0, 1));

        //GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        //obj.transform.position = this.transform.TransformPoint(new Vector3(0, 0, 2));

        //GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        //obj.transform.position = this.transform.TransformPoint(new Vector3(0, 0, 3));
        
        for(int i = 1; i <= 3; i++)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.transform.position = this.transform.TransformPoint(Vector3.forward*i);
        }


        #endregion


    }


}
