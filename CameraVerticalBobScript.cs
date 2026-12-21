using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraVerticalBobScript : MonoBehaviour
{
    public float bobAccelerant = 1f;
    public Vector3 startPosition = Vector3.zero;
    public Vector3 endPosition = Vector3.zero;

    private float bobRate = 1.0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        bobRate = Mathf.PingPong(Time.time * bobAccelerant, 1f);
        transform.position = Vector3.Lerp(startPosition, endPosition, bobRate);
    }
}
