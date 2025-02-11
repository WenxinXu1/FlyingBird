using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingCamera : MonoBehaviour
{
    public float camSpeed;

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Player").Length != 0)
        {
            transform.position += new Vector3(camSpeed * Time.deltaTime, 0, 0);
        }
    }
}
