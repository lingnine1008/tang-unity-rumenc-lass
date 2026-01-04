using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Lesson4_Exercise : MonoBehaviour
{
    public GameObject tank;
    // Start is called before the first frame update
    void Start()
    {
        #region 练习题1
        //一个空物体上挂了一个脚本，游戏运行时该脚本可以  实例化 出之前的 坦克预设体
        GameObject tankobj = GameObject.Instantiate(tank);
        tankobj.name = "坦克";
        #endregion

        #region 练习题2
        //一个脚本A一个脚本B 脚本A挂载A对象上  脚本B挂载B对象上
        //实现在A脚本的start函数将B对象上的B脚本失活（用GameObject相关知识点）


        #endregion


        #region 练习题3
        //一个对象A和一个对象B，在A上挂一个脚本
        //通过这个脚本可以让B对象改名，失活，延迟删除，立即删除
        //可以在Inspector窗口进行设置，让B实现不同的效果（提示：GameObject,枚举）





        #endregion
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
