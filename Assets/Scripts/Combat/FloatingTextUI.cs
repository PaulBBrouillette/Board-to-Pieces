using System.Collections;
using UnityEngine;
using TMPro;

public class FloatingTextUI : MonoBehaviour {
    [SerializeField] private TMP_Text textComponent;
    private float floatSpeed = 50f;
    private float duration = .5f;

    public IEnumerator Float(string message, Color color) {
        textComponent = GetComponent<TMP_Text>();
        textComponent.text = message;
        textComponent.color = color;

        RectTransform rect = GetComponent<RectTransform>();
        Color originalColor = color;
        float elapsed = 0f;

        while (elapsed < duration) {
            elapsed += Time.unscaledDeltaTime;

            rect.anchoredPosition += Vector2.up * floatSpeed * Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;
        }
        Debug.Log("FLOAT STOP");
        Destroy(gameObject);
    }
}