using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateObstacles : MonoBehaviour
{
    public GameObject obstacles;
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;
    private float interval;
    private float spawnTime;

    // Update is called once per frame
    void Update()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        float randomDistance = Random.Range(14, 18);
        interval = Random.Range(1.3f, 1.7f);

        if (GameObject.FindGameObjectsWithTag("Player").Length != 0) { 
            if (Time.time > spawnTime)
            {
                Instantiate(obstacles, transform.position + new Vector3(randomX, randomY, 0), Quaternion.identity);
                Instantiate(obstacles, transform.position + new Vector3(randomX, randomY - randomDistance, 0), Quaternion.identity);

                spawnTime = Time.time + interval;
            }
        }
    }
}
