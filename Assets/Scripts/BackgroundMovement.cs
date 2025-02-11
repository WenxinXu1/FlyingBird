using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMovement : MonoBehaviour
{
    public float backgroundSpeed;
    public Renderer backgroundRender;

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Player").Length != 0)
        {
            backgroundRender.material.mainTextureOffset += new Vector2(backgroundSpeed * Time.deltaTime, 0);
        }
    }
}
