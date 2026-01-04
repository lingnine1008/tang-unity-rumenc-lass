using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Lesson7_exercise : MonoBehaviour
{
    public float rotateSpeed = 10;

    public float headRotateSpeed = 10;
    public float pkPosRotateSpeed = 10;
    //头部位置信息
    public Transform head;
    public Transform PKpos;
    // Start is called before the first frame update

    public Transform sun;
    public Transform earth;
    public Transform moon;

    void Start()
    {
        #region 练习题1
        //1.使用你之前创建的坦克预设体，在坦克下面加一个底座（用自带几何体）
        //让其可以原地旋转，类似一个展览台




        #endregion

        #region 练习题2
        //在第一题的基础上，让坦克的炮台可以自动左右来回旋转，炮管可以自动上下抬起

        #endregion

        #region 练习题3
        //模拟太阳地球月亮之间的旋转移动

        #endregion


    }

    // Update is called once per frame
    void Update()
    {


        this.transform.Rotate(Vector3.up,rotateSpeed * Time.deltaTime);

        //炮台左右来回旋转
        head.Rotate(Vector3.up,headRotateSpeed * Time.deltaTime);
        if (!(head.localEulerAngles.y>=315 && head.localEulerAngles.y <= 360) && head.localEulerAngles.y >= 45 && headRotateSpeed > 0)
        {
            headRotateSpeed = -headRotateSpeed;

        }
        //通过head.localEulerAngles得到的角度 不会出现负数的情况
        //虽然界面上有负数 但是代码里是360度制
        else if(!(head.localEulerAngles.y<=45 && head.localEulerAngles.y>=0) && head.localEulerAngles.y <= 315 && headRotateSpeed < 0)
        {
            headRotateSpeed = -headRotateSpeed;

        }


        //炮口上下旋转
        PKpos.Rotate(Vector3.forward, pkPosRotateSpeed * Time.deltaTime);
        if (!(PKpos.localEulerAngles.z >= 350 && PKpos.localEulerAngles.z <= 360) && PKpos.localEulerAngles.z >= 10 && pkPosRotateSpeed > 0)
        {
            pkPosRotateSpeed = -pkPosRotateSpeed;

        }
        //通过head.localEulerAngles得到的角度 不会出现负数的情况
        //虽然界面上有负数 但是代码里是360度制
        else if (!(PKpos.localEulerAngles.z <= 10 && PKpos.localEulerAngles.z >= 0) && PKpos.localEulerAngles.z <= 350 && pkPosRotateSpeed < 0)
        {
            pkPosRotateSpeed = -pkPosRotateSpeed;

        }


        //太阳自转
        sun.Rotate(Vector3.up,10*Time.deltaTime);
        //地球自转
        earth.Rotate(Vector3.up,10*Time.deltaTime);
        //月亮自转
        moon.Rotate(Vector3.up,10*Time.deltaTime);

        //地球公转
        earth.RotateAround(sun.position,Vector3.up,10*Time.deltaTime);
    }
}
