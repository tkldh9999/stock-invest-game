using UnityEngine;
using UnityEngine.UI;

public class ChangeProductButton : MonoBehaviour
{
    public ProductManager productManager;
    public string goTO;
    Button button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = gameObject.GetComponent<Button>();
        button.onClick.AddListener(() => { productManager.ChangeNowProduct(goTO); });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
