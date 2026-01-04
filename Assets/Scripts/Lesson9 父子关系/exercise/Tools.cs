using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//拓展方法： 不需要生命周期函数  也不需要继承MonoBehaviour
//1.必须是静态类
public static class Tools
{
    //这个方法  是为Transform写的一个拓展方法
    public static void Sort(this Transform obj)
    {

        //使用List的排序  比较符合需求
        //思路： 把子对象放在一个list容器中 然后对list进行排序
       //排序完毕后  遍历list 去设置这个顺序中的对象的 子对象位置
        List<Transform>list = new List<Transform> ();
        for (int i=0;i<obj.childCount;i++)
        {
            list.Add(obj.GetChild(i));

        }
        //这是根据名字长短进行排序  利用的是list排序
        list.Sort((a, b) =>
        {
            if(a.name.Length < b.name.Length)
            {
                return -1;
            }
            else 
            {
                return 1;
            }
     
        });

        //根据list中的排序结果  重新设置每一个对象的1索引编号
        for(int i=0;i<list.Count;i++)
        {
            list[i].SetSiblingIndex(i);

        }

    }


    public static Transform  CustomFind(this Transform father,string childName)
    {
        //要找的对象
        Transform target = null;

        //如何查找子对象的子对象
        target = father.Find(childName);
        if (target != null)
        {
            return target;  //直接在一代子类就找到了 自然不用下一步
        
        }
        //如果没找到  那么就进入下一代子类查找
        for (int i = 0; i < father.childCount; i++)
        {
            //让子对象去查找 
            //利用递归
           target =  father.GetChild(i).CustomFind(childName);
            if (target != null)
            {
                return target;  //找到了 直接返回

            }

        }




        return target;

    }

}
