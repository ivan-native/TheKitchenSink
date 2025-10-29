using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    float elapsed;
    // Update is called once per frame
    void Update()
    {
        elapsed += Time.deltaTime;

        int minutes = Mathf.FloorToInt(elapsed / 60);
        int seconds = Mathf.FloorToInt(elapsed % 60);
        text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
