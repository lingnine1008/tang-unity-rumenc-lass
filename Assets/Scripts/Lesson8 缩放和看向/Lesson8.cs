using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Lesson8 : MonoBehaviour
{
    public Transform lookAtObj;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //this.transform.localScale += Vector3.one * Time.deltaTime;
       // this.transform.LookAt(Vector3.zero);
        this.transform.LookAt(lookAtObj);
    }
}
