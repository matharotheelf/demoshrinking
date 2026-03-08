using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFalling : MonoBehaviour
{
    public float fallingMultiplier = 0f;
    [SerializeField] Vector3 fallingForce = Vector3.down;

    private Rigidbody myRigidbody;

    private void Start()
    {
        myRigidbody = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        myRigidbody.AddForce(fallingForce*fallingMultiplier);

        if(fallingMultiplier == 0)
        {
            myRigidbody.velocity = Vector3.zero;
        }

    }
}
