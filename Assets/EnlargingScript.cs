using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnlargingScript : MonoBehaviour
{
    [SerializeField] Vector3 maxScale;
    [SerializeField] float enlargingDuration;
    [SerializeField] Vector3 startingScale;

    private float time = 0f;

    // Update is called once per frame
    void FixedUpdate()
    {
        time += Time.deltaTime;

        gameObject.transform.localScale = startingScale + maxScale * (time/enlargingDuration);

        if(time >= enlargingDuration)
        {
            time = 0f;
        }
    }
}
