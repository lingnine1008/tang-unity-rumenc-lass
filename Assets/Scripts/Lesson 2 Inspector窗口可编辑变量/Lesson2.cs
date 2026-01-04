using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum E_TestEnum
{
    Normal,
    Player,
    Monster
}

[System.Serializable]
public struct MyStruct
{
    public int age;
    public bool sex;

}

[System.Serializable]
public class MyClass
{
    public int age;
    public bool sex;

}

public class Lesson2 : MonoBehaviour
{
    private int i1;
    protected string str1;




    [SerializeField]
    private int privateInt;
    [SerializeField]
    protected string protectedStr;

    private void Start()
    {
        print(privateInt);
        print(protectedStr);
    }



    public int publicInt = 10;
    public bool  publicBool = false;



    [HideInInspector]
    public int publicInt2 = 50;


    public int[] array;
    public List<int> list;
    public E_TestEnum type;
    public GameObject gameObj;

    //自定义变量 
    public MyStruct myStruct;
    public MyClass myClass;
    //字典也不行
    public Dictionary<int, string> myDict;



    [Header("基础属性")]
    public int age;
    public bool sex;
    [Header("战斗属性")]
    public int atk;
    public int def;




    [Tooltip("闪避")]
    public int miss;

    [Space()]
    public int crit;

    [Range(0, 10)]
    public float luck;



    [Multiline(4)]
    public string tips;

    [TextArea(3, 4)]
    public string Life;



    [ContextMenuItem("重置钱", "Test")]
    public int money;
    private void Test()
    {
        money = 99;
    }


    [ContextMenu("ciallo~")]
    private void TestFun()
    {
        print("测试方法");
    }


}
