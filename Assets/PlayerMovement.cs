using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

public class Move : MonoBehaviour
{

    float speed = 10f;
    float jumpForce = 30f;
    Rigidbody rd;

    void Start()
    {
        rd = gameObject.GetComponent<Rigidbody>();
    }

    void Update()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        float Vertical = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(Horizontal, 0, Vertical);
        rd.MovePosition(rd.position + move * speed * Time.deltaTime);

        if (Input.GetButton("Jump"))
        {
            rd.AddForce(Vector3.up * jumpForce);
        }
    }

}
