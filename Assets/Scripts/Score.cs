using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public Transform boarder;
    public LayerMask layer;
    private float score;
    private float lastDetection;

    private void Start()
    {
        lastDetection = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Player").Length != 0)
        {
            if (Physics2D.Raycast(boarder.position, Vector2.up, 30f, layer))
            {
                if (transform.position.x - lastDetection > 2)
                {
                    score += 1;
                    scoreText.text = ((int)score).ToString();
                    lastDetection = transform.position.x;
                }

                //lastDetection = transform.position.x;
            }
        }
        


    }
}
