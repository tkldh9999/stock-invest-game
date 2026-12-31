using UnityEngine;
using UnityEngine.UI;

public class DebtButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public DebtManager debtManager;
    public Button button;

    public float debtAmount = 1000f;
    public float interestRate = 0.05f; // 5% interest rate
    public bool isCompound = true; // 복리 여부

    void Start()
    {
        button.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        debtManager.AddDebt(debtAmount, interestRate, isCompound);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
