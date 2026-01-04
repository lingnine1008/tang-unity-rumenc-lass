 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson1 : MonoBehaviour
{
    //当对象（自己这个类对象）被创建时，才会调用该生命周期函数
    protected virtual void Awake() //名字是固定的
    {
        //在Unity中打印信息的两种方式
        //1.没有继承MonoBehavior类的时候
        //Debug.Log("123");
        //Debug.LogError("出错了!!!");
        //Debug.LogWarning("警告！！！");
        print("Awake");
    }

    private void OnEnable()
    {
        print("OnEnable");

    }

    private void Start()
    {
        print("Start");  

    }

    private void FixedUpdate()
    {
        print("FixedUpdate");
    }

    private void Update()
    {
        print("Update");
    }

    private void LateUpdate()
    {
        print("LateUpdate");
    }


    private void OnDisable()
    {
        print("OnDisable");
    }

    private void OnDestroy()
    {
        print("OnDestroy");
    }
}
