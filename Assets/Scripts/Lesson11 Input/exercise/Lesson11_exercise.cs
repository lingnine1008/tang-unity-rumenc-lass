using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson11_exercise : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float rotateSpeed = 10f;

    public Transform head;
    public float headRotateSpeed = 50f;

    public Transform pkPos;
    public float pkRotateSpeed = 20f;

    //申明子弹预设体
    public GameObject bulletObj;
    //申明子弹生成位置
    public Transform bulletPos;

    // Start is called before the first frame update
    void Start()
    {
        



    }

    // Update is called once per frame
    void Update()
    {
        #region 练习题1
        //使用之前的坦克预设体  用键盘的WASD控制坦克的前进后退  左右转向

        //transform中的   位移和自转
        //input的相关内容

        //Input.GetAxis("Horizontial");
        //Input.GetAxis("Vertical");

        //这公式 是 前进方向*速度*时间*当前是否移动（-1~1）
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime*Input.GetAxis("Vertical"));


        //ad键控制左右转向
        this.transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));


        #endregion


        #region 练习题2
        //在上一层地基础上  鼠标左右移动控制 炮台转向
        //鼠标输入相关

        head.Rotate(Vector3.up * headRotateSpeed * Time.deltaTime * Input.GetAxis("Mouse X"));



        #endregion



        //12 exercise 炮管跟着鼠标滑动上下移动
        pkPos.Rotate(Vector3.forward * pkRotateSpeed * Time.deltaTime * Input.mouseScrollDelta.y);



        #region lesson16练习题1  射出子弹
        if (Input.GetMouseButtonDown(0))
        {
            //实例化一个子弹对象
            GameObject obj = Instantiate(bulletObj);
            //设置对象的位置
            obj.transform.position = bulletPos.position;
            //设置角度
            obj.transform.eulerAngles = bulletPos.eulerAngles;
        
        }


        #endregion

    }
}
