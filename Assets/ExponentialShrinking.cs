using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExponentialShrinking : MonoBehaviour
{
    public float sizeExponent;
    [SerializeField] Vector3 startingScale = Vector3.one;
    [SerializeField] Vector3 distortionVector = Vector3.zero;
    [SerializeField] float powerMultiplier = 1f;

    // Update is called once per frame
    void FixedUpdate()
    {
        gameObject.transform.localScale = startingScale * Mathf.Exp(Mathf.Pow(sizeExponent, powerMultiplier)) + (Mathf.Exp(Mathf.Pow(sizeExponent, powerMultiplier)) - 1) * distortionVector ;
        
    }
}
