using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] float won;
    public float Won
    {
        get { return won; }
    }

    int mentality = 0;
    public int Mentality
    {
        get { return mentality; }
    }
    public TextMeshProUGUI viewMoneyText;
    public TextMeshProUGUI viewMentalityText;

    public MindMessage mindMessage;

    public DebtManager debtManager;

    float hightestWon;
    public float HighestWon
    {
        get { return hightestWon; }
    }

    private static float endinghightestWon;


    public static float EndingHighestWon
    {
        get { return endinghightestWon; }
    }

    float hightestMentalityAbs;
    public float HighestMentalityAbs
    {
        get { return hightestMentalityAbs; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hightestWon = won;
        hightestMentalityAbs = Mathf.Abs(mentality);
    }

    string[] panicMessages = { "안돼.", "그러지마.", "살려줘."};

    // Update is called once per frame

    public float interval = 1.0f;
    private float timer;
    void Update()
    {
        float totalDebt = debtManager.GetTotalDebt();
        viewMoneyText.text = (won).ToString("N0") + "원";
        if (totalDebt > 0)
        {
            viewMoneyText.text += " - " + totalDebt.ToString("N0") + "원";
        }
        viewMentalityText.text = "정신력:" + mentality.ToString();
        if (won > hightestWon)
        {
            hightestWon = won;
        }

        if (Mathf.Abs(mentality) > hightestMentalityAbs)
        {
            hightestMentalityAbs = Mathf.Abs(mentality);
        }

        if (Mentality < -150)
        {
            interval = (9f / 50f) * mentality + 37f;
            timer += Time.deltaTime;

            if (timer >= interval)
            {
                timer -= interval; // 프레임 밀림을 줄이려면 timer -= interval; 고려
                mindMessage.Message(panicMessages[Random.Range(0, panicMessages.Length)]);
            }
        }
        endinghightestWon = hightestWon;
    }


    public void AddMentality(int amount)
    {
        mentality += amount;
        mentality = Mathf.Clamp(mentality, -200, 200);
    }

    public void AddWon(float amount)
    {
        won += amount;
    }

    public bool PayWon(float amount)
    {
        if (won >= amount)
        {
            won -= amount;
            return true;
        }
        else
        {
            Debug.LogWarning("Not enough won to pay.");
        }

        return false;
    }
}
