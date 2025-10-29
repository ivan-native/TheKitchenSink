using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class howToPlay : MonoBehaviour
{
    // Start is called before the first frame update
    public string scene = "Kitchen Scene";
    public void Start()
    {
        SceneManager.LoadScene(scene);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
