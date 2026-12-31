using TMPro;
using UnityEngine;

public class MindMessage : MonoBehaviour
{
    public GameObject MessagePrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Message(string message)
    {
        GameObject messageObj = Instantiate(MessagePrefab, transform.position, Quaternion.identity);
        messageObj.transform.SetParent(MessagePrefab.transform.parent, false);
        RectTransform rectTransform = messageObj.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = new Vector2(Random.Range(-927f, 927f), Random.Range(-908f, 908f));
        rectTransform.rotation = Quaternion.Euler(0,0, Random.Range(-30, 30));
        float scale = Mathf.Max((message.Length * (-2f / 7f)) + 31f / 7f, 1f);
        rectTransform.localScale = new Vector3(scale, scale, 1);
        messageObj.GetComponent<TextMeshProUGUI>().text = message;
        messageObj.SetActive(true);

        TextFadeOut textFadeOut = messageObj.GetComponent<TextFadeOut>();
        textFadeOut.StartFadeOut();
    }
}
