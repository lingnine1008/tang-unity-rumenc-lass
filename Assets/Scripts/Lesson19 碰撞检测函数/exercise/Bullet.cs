using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson19_exercise : MonoBehaviour
{
    public float moveSpeed = 10f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.gameObject.CompareTag("Ground"))
    //    {
    //        Destroy(this.gameObject);

    //    }
        

    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground")||other.gameObject.CompareTag("Monster"))
        {
            Destroy(this.gameObject);

        }



    }
}
