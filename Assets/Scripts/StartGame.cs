using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public string gameSceneName = "Level One";

    public void Start()
    {
        SceneManager.LoadScene(gameSceneName);
    }


    void Update()
    {

    }
}
