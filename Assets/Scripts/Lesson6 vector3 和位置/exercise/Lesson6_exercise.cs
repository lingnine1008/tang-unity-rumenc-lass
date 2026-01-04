using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson6_exercise : MonoBehaviour
{

    public int n = 1;
    // Start is called before the first frame update
    void Start()
    {
        #region 练习题1 
        //1.一个空对象上挂载一个脚本  
        //让这个脚本在运行时 在场景中创建一个n层由cube构成的金字塔
        //（实例化预设体或者实例化自带集合体方法）

        //决定层数
        for(int i=0;i<n;i++)
        {
            //每一层创建时，得到一个初始的坐标
            Vector3 pos = new Vector3(-0.5f * i, -1 * i, 0.5f * i); //中心点往左后下偏移

            //决定每层都少个立方体
            for (int j=0;j<(i+1)*(i+1);j++)
            {
                //实例化 立方体
                GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                //设置位置
                //因为是起始位置 + 偏移位置  所以 y不用变
                obj.transform.position = pos + new Vector3(j % (i + 1) * 1, 0, j / (i + 1) * -1);


            }



        }



        #endregion


    }

    // Update is called once per frame
    void Update()
    {
        #region 练习题3
        //使用之前的坦克预设体，让其可以朝自己面向 向前移动
        
        this.transform.Translate(Vector3.forward* 1 * Time.deltaTime);
        #endregion



    }
}
