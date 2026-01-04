using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson9_exercise : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        #region 练习题1
        //请为Transform写一个拓展方法 
        //可以将其子对象按名字长短进行排序 改变他们的顺序
        //名字短的在前面  长的在后面
       // this.transform.Sort();


        #endregion

        #region 练习题2
        //请为Transform写一个拓展方法  传入一个名字 查找子对象
        ////即使是子对象的子对象也能查找到

        print(this.transform.CustomFind("sonsonson"));
        #endregion

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
