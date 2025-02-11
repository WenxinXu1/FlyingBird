using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gameover : MonoBehaviour
{
    public GameObject gameoverPanel;
    public static bool panelActive;

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectsWithTag("Player").Length == 0 && StartGame.startGame)
        {
            gameoverPanel.SetActive(true);
            StartGame.startGame = false;
            panelActive = true;

        }

        if (Input.GetKeyUp(KeyCode.Escape)) 
        {
            Application.Quit();
        }
    }

    public void Restart()
    {
        //StartGame.startGame = true;
        panelActive = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
