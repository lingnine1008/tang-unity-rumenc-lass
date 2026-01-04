using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson22 : MonoBehaviour
{
    // Start is called before the first frame update
    AudioSource audioSource;

    public GameObject obj;

    public AudioClip clip;
    void Start()
    {
        #region 知识点1 代码控制播放停止 
        audioSource = this.GetComponent<AudioSource>();


        #endregion



    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            audioSource.PlayDelayed(5);
        
        }
         


        if (Input.GetKeyDown(KeyCode.P))
        { 
            audioSource.Play();
        
        
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            audioSource.Stop();
        
        }
        if (Input.GetKeyDown(KeyCode.Space))
        { 
            audioSource.Pause();
        }
        if (Input.GetKeyDown(KeyCode.X))
        { 
            audioSource.UnPause();

        }



        #region 知识点2 如何检测音效播放完毕
        if (audioSource.isPlaying)
        {
            print("播放中");
            
        }
        else
        {
            print("播放完毕");
        }


        #endregion


        #region 知识点3 如何动态处理音效播放
        //1，直接在要播放的音效对象上挂载脚本  控制播放


        //2. 实例化挂在了音效源脚本的对象
        //这种方法 用的比较少
        Instantiate(obj);

        //3，用一个AudioSource来控制播放不同的音效




        #endregion


    }
}
