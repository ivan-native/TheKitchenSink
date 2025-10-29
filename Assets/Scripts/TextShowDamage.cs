using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextShowDamage : MonoBehaviour
{
    public TMP_Text damageText; // Assign in Inspector
    public float fadeDuration = 2f; // Time in seconds for fade

    public void Start()
    {
        damageText.text = "";
        damageText.color = new Color(damageText.color.r, damageText.color.g, damageText.color.b, 1f);
    }
    public void ShowDamage(int amount)
    {
        damageText.text = "You lost a heart!";
        damageText.color = new Color(damageText.color.r, damageText.color.g, damageText.color.b, 1f); // reset alpha
        StartCoroutine(FadeText());
    }

    private IEnumerator FadeText()
    {
        float elapsed = 0f;
        Color startColor = damageText.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            damageText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        damageText.text = ""; // clear text after fading
    }
}
