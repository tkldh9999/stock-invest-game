using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    public Button EndingButton;
    public Player player;
    public ProductManager productManager;

    private bool isEndingTriggered;

    void Start()
    {
        EndingButton.onClick.AddListener(Ending);
    }

    void Update()
    {
        if (isEndingTriggered)
        {
            EndingButton.interactable = false;
            return;
        }

        string targetScene = GetEndingSceneName();
        EndingButton.interactable = !string.IsNullOrEmpty(targetScene);
    }

    private string GetEndingSceneName()
    {
        if (player == null || player.debtManager == null || productManager == null)
            return null;

        if (productManager.HasActivePosition)
            return null;

        double totalDebt = player.debtManager.GetTotalDebt(); // 실제 타입(int/long/double)에 맞게 유지

        if (totalDebt <= 0)
        {
            if (player.Won > 10000000)
                return "Ending1";

            if (player.Won <= 0 && Mathf.Abs(player.Mentality) < 50)
                return "Ending2";

            // 0 < Won <= 10,000,000 이거나 Mentality >= 50인 구간
            // 필요하면 기본 엔딩(예: "EndingNormal")을 반환하도록 기획 확정
            return null;
        }

        if (totalDebt > 700000000)
            return "Ending3";

        return null;
    }

    void Ending()
    {
        if (isEndingTriggered)
            return;

        string targetScene = GetEndingSceneName();
        if (string.IsNullOrEmpty(targetScene))
            return;

        isEndingTriggered = true;
        EndingButton.interactable = false;
        SceneManager.LoadScene(targetScene);
    }
}
