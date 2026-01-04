using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ubeobj : MonoBehaviour
{
    public int HP = 3;
    //当子弹碰到了物体 就减少血量  血量为0是 就移除

    private void OnTriggerEnter(Collider other)
    {
        //由于场景上 只有子弹是触发器  所以我们可以不用进行任何其他判断  就可以完成这个功能
        HP -= 1;
        if(HP < 0)
        {
            Destroy(this.gameObject);

        }


    }



}
