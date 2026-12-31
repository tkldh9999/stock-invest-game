using System.Collections;
using TMPro;
using UnityEngine;

public class TextFadeOut : MonoBehaviour
{
    private TextMeshProUGUI tmpText;

    [Header("사라지는 데 걸리는 시간(초)")]
    public float fadeDuration = 5.0f;

    private void Awake()
    {
        tmpText = GetComponent<TextMeshProUGUI>();
    }

    public void StartFadeOut()
    {
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        float elapsedTime = 0f;
        Color startColor = tmpText.color;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.SmoothStep(startColor.a, 0f, elapsedTime / fadeDuration);

            // TMP는 color 구조체의 a(알파) 값을 변경하여 투명도 조절
            tmpText.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            yield return null;
        }

        tmpText.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
        Destroy(gameObject); // 텍스트 오브젝트 제거
    }
}
