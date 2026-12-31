using UnityEngine;
using UnityEngine.UI;

public class UIOnOff : MonoBehaviour
{
    public Button button;
    public GameObject targetObject;
    public bool OnOff = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created !!!!!
    void Start()
    {
        if (button != null)
        {
            if (OnOff)
            {
                button.onClick.AddListener(On);
            }
            else
            {
                button.onClick.AddListener(Off);
            }
        }
    }

    void On()
    {
        targetObject.SetActive(true);
    }

    void Off()
    {
        targetObject.SetActive(false);
    }
}
