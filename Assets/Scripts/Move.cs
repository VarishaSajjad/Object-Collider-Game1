using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Move : MonoBehaviour
{

    [SerializeField] float speed = 4.8f;
    public float jumpForce = 0.8f;
    Rigidbody rb; 
    void Start()
    {
        rb  = GetComponent<Rigidbody>();
    }

     
    void Update()
    {
         float  x = Input.GetAxis("Horizontal");
         float  z = Input.GetAxis("Vertical");
        if (Input.GetKey(KeyCode.Space))
        {
            transform.Translate(x * speed * Time.deltaTime, jumpForce, z * speed * Time.deltaTime);
            GetComponent<Rigidbody>().useGravity = true;
        }

        transform.Translate(x*speed*Time.deltaTime,0,z*speed*Time.deltaTime);
       
    }


}
