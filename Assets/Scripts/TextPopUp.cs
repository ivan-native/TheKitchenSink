using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextPopUp : MonoBehaviour
{

    public TextMeshProUGUI text;
    public float floatSpeed = 25f; // speed to float up
    public float fadeDuration = 1f; // time to fade out

    private float elapsedTime = 0f;

    public void Setup(int damage)
    {
        text.text = damage.ToString();
    }

    private void Update()
    {
        // Move upward
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime);

        // Fade out
        elapsedTime += Time.deltaTime;
        float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
        Color c = text.color;
        c.a = alpha;
        text.color = c;

        // Destroy after fade
        if (elapsedTime > fadeDuration)
        {
            Destroy(gameObject);
        }
    }
}
