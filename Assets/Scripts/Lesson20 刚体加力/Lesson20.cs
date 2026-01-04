using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Lesson20 : MonoBehaviour
{
    Rigidbody rigidBody;
    // Start is called before the first frame update
    void Start()
    {
        rigidBody = this.GetComponent<Rigidbody>();


        rigidBody.AddForce(Vector3.forward * 10); rigidBody.AddForce(Vector3.forward * 10);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
