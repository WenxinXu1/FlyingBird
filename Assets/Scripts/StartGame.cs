using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    public GameObject player;
    public Transform parent;
    public GameObject startText;
    public static bool startGame = false;

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectsWithTag("Player").Length == 0 && !startGame && !Gameover.panelActive)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Destroy(startText);
                Instantiate(player, transform.position, Quaternion.identity, parent);
                startGame = true;
            }
        }
    }
}
