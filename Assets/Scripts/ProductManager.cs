using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProductManager : MonoBehaviour
{
    public PriceGraphDrawer priceGraphDrawer;
    public CurrencyProduct NowProduct;

    [Header("등록된 종목들 (분산투자용 독립 인스턴스)")]
    [SerializeField] List<CurrencyProduct> products = new List<CurrencyProduct>();

    [Header("현재 구매 중인 상품 (자동 동기화)")]
    [SerializeField] List<CurrencyProduct> activeProducts = new List<CurrencyProduct>();

    [Header("공용 거래 UI")]
    public TextMeshProUGUI viewText;
    public TMP_InputField wonamountInput;
    public TMP_InputField leverageInput;
    public Button buybutton;
    public Button sellbutton;

    Dictionary<string, CurrencyProduct> productMap = new Dictionary<string, CurrencyProduct>();

    public IReadOnlyList<CurrencyProduct> ActiveProducts => activeProducts;
    public bool HasActivePosition => activeProducts.Count > 0;

    void Awake()
    {
        productMap.Clear();
        foreach (var product in products)
        {
            if (product == null || string.IsNullOrEmpty(product.ProductName)) continue;
            productMap[product.ProductName] = product;
        }
        RefreshActiveProducts();
    }

    void Start()
    {
        BindButtons();
        RefreshActiveProducts();
        RefreshUI();
    }

    void Update()
    {
        RefreshActiveProducts();
        RefreshUI();
    }

    public void ChangeNowProduct(string productName)
    {
        if (productMap.TryGetValue(productName, out CurrencyProduct target))
        {
            priceGraphDrawer.currencyKey = productName;
            priceGraphDrawer.ClearGraph();
            NowProduct = target;
            BindButtons();
            RefreshUI();
        }
        else
        {
            Debug.LogWarning($"등록되지 않은 종목입니다: {productName}");
        }
    }

    void BindButtons()
    {
        if (buybutton != null)
        {
            buybutton.onClick.RemoveAllListeners();
            buybutton.onClick.AddListener(OnClickBuy);
        }

        if (sellbutton != null)
        {
            sellbutton.onClick.RemoveAllListeners();
            sellbutton.onClick.AddListener(OnClickSell);
        }
    }

    void OnClickBuy()
    {
        if (NowProduct == null) return;

        if (!float.TryParse(wonamountInput.text, out float cost))
        {
            Debug.LogWarning("투자 금액 입력이 올바르지 않습니다.");
            return;
        }

        if (!int.TryParse(leverageInput.text, out int leverage))
        {
            leverage = 1;
        }

        NowProduct.SetPosition(cost, leverage);
        RefreshActiveProducts();
        RefreshUI();
    }

    void OnClickSell()
    {
        if (NowProduct == null) return;
        NowProduct.Sell();
        RefreshActiveProducts();
        RefreshUI();
    }

    void RefreshActiveProducts()
    {
        activeProducts.Clear();
        for (int i = 0; i < products.Count; i++)
        {
            CurrencyProduct product = products[i];
            if (product != null && product.isTrading)
            {
                activeProducts.Add(product);
            }
        }
    }

    void RefreshUI()
    {
        if (NowProduct == null || viewText == null) return;

        string text = $"{NowProduct.ProductName} : {NowProduct.NowPrice:N0}원";
        if (NowProduct.isTrading)
        {
            text += $"\n손익: {NowProduct.Pnl:N0}";
            text += $"\n손익 비율: {NowProduct.Rate}";
        }

        viewText.text = text;

        if (buybutton != null) buybutton.interactable = !NowProduct.isTrading;
        if (sellbutton != null) sellbutton.interactable = NowProduct.isTrading;
    }
}
