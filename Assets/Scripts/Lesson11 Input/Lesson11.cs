using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson11 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        

      

        if (Input.anyKeyDown)
        {
            print("有一个键 按下"); 
            print(Input.inputString);
        }

    }
}
