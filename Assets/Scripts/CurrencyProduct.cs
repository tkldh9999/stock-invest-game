using UnityEngine;

public class CurrencyProduct : MonoBehaviour
{
    bool Trading;

    public bool isTrading => Trading;

    float firstcostwon;
    float costwon;
    float firstCurrencyCost;
    float nowCurrencyRate;
    float nowPrice;

    [SerializeField] PriceManager PriceManager;
    [SerializeField] Player player;

    public MentalityShader mentalityShader;

    public float Cost => costwon;
    public float FirstCost => firstcostwon;
    public float Pnl => Trading ? (costwon - firstcostwon) : 0f;
    public float Rate => nowCurrencyRate;
    public float NowPrice => nowPrice;
    public string ProductName => CurrencyName;

    [SerializeField] string CurrencyName;

    float lastcost;
    float instant_difference;

    // --- 정신력 감정 곡선용 상태 ---
    float peakProfit;          // 포지션 진입 후 최고 미실현 수익
    float troughPnl;           // 고점 이후 최저 미실현 손익
    float mentalStreak;        // 연속 증가/감소 누적 지수
    float mentalAccumulator;   // 정수 AddMentality 전달 전 소수점 누적치

    [Header("정신력 연출 튜닝")]
    [SerializeField] float baseSensitivity = 15f;        // 최고 자산 대비 기본 민감도
    [SerializeField] float greedDropPenalty = 2.5f;      // 고점 대비 하락 시 추가 타격 배율
    [SerializeField] float reboundBoost = 2.0f;          // 낙폭 회복 시 추가 상승 배율
    [SerializeField] float assetLossPenalty = 20f;       // 현재 자산 대비 손실 시 정신력 감소 배율
    [SerializeField] float profitOverheatPenalty = 15f;  // 현재 자산 대비 큰 이익 시 정신력 감소 배율
    [SerializeField] float streakGainStep = 0.25f;       // 연속 상승 시 가속 폭
    [SerializeField] float streakLossStep = 0.25f;       // 연속 하락 시 감속 폭
    [SerializeField] float maxStreakMultiplier = 2.5f;
    [SerializeField] float minStreakMultiplier = 0.35f;
    [SerializeField] float sellEntrySensitivity = 2f; // 진입가 대비 손익률 가중치
    [SerializeField] float sellAssetSensitivity = 2f; // 매도 후 재산 증감률 가중치

    int Leverage;

    private void ManageMentality(float costwon, float firstcostwon)
    {
        // --- 정신력 시스템 (조건 1~4 + 현재 자산 대비 손실/이익 감소 반영) ---
        float pnl = costwon - firstcostwon;
        float baseScale = Mathf.Max(1f, player.HighestWon);
        float currentAsset = Mathf.Max(1f, player.Won + costwon);

        if (pnl > peakProfit)
        {
            peakProfit = pnl;
            troughPnl = pnl; // 새 고점을 찍으면 낙폭 기준 초기화
        }
        else if (pnl < troughPnl)
        {
            troughPnl = pnl;
        }

        // 1. 최고 자산 대비 즉각 손익 비율
        float rawDelta = (instant_difference / baseScale) * baseSensitivity;

        // 2. 최고 수익에서 떨어질 때의 급격한 감소 (욕심/FOMO 손실)
        float greedDropDelta = 0f;
        if (instant_difference < 0f && peakProfit > 0f)
        {
            float drawdownFromPeak = Mathf.Max(0f, peakProfit - pnl);
            float dropRatio = drawdownFromPeak / Mathf.Max(1f, peakProfit);
            float stepDropRatio = (-instant_difference) / Mathf.Max(1f, peakProfit);
            greedDropDelta = -(stepDropRatio * (1f + dropRatio) * greedDropPenalty * baseSensitivity * 0.2f);
        }

        // 3. 떨어졌다가 다시 오를 때의 급격한 회복
        float reboundDelta = 0f;
        if (instant_difference > 0f && peakProfit > troughPnl)
        {
            float lostDepth = Mathf.Max(0f, peakProfit - troughPnl);
            float recovered = Mathf.Max(0f, pnl - troughPnl);
            float reboundRatio = Mathf.Clamp01(recovered / Mathf.Max(1f, lostDepth));
            float stepRiseRatio = instant_difference / Mathf.Max(1f, lostDepth);
            reboundDelta = stepRiseRatio * (1f + reboundRatio) * reboundBoost * baseSensitivity * 0.2f;
        }

        // 4. 현재 자산 대비 손실/이익 비율에 따른 정신력 감소
        float assetLossDelta = 0f;
        float profitOverheatDelta = 0f;
        if (instant_difference < 0f)
        {
            float lossRatio = (-instant_difference) / currentAsset;
            assetLossDelta = -(lossRatio * assetLossPenalty);
        }
        else if (instant_difference > 0f)
        {
            float gainRatio = instant_difference / currentAsset;
            profitOverheatDelta = (gainRatio * profitOverheatPenalty);
        }

        // 5. 누적 추세에 따른 가속(상승) / 감속(하락 누적 시 회복 둔화)
        float combinedRaw = rawDelta + greedDropDelta + reboundDelta + assetLossDelta + profitOverheatDelta;
        if (combinedRaw > 0f)
        {
            mentalStreak = Mathf.Clamp(mentalStreak + streakGainStep, -4f, 6f);
        }
        else if (combinedRaw < 0f)
        {
            mentalStreak = Mathf.Clamp(mentalStreak - streakLossStep, -6f, 4f);
        }

        float streakMultiplier = mentalStreak >= 0f
            ? Mathf.Min(maxStreakMultiplier, 1f + mentalStreak * 0.25f)
            : Mathf.Max(minStreakMultiplier, 1f / (1f + (-mentalStreak) * 0.45f));

        // 상승은 누적에 따라 빨라지고, 하락 누적 상태에서는 상승분이 둔화됨
        float finalDelta = combinedRaw >= 0f
            ? combinedRaw * streakMultiplier
            : combinedRaw * (1f + Mathf.Max(0f, -mentalStreak) * 0.15f);

        mentalAccumulator += finalDelta;
        mentalAccumulator = Mathf.Clamp(mentalAccumulator, -5f, 5f); // 빚 누적 방지

        int intDelta = (int)mentalAccumulator;
        if (intDelta != 0)
        {
            player.AddMentality(intDelta);
            mentalAccumulator -= intDelta;
        }

    }

    private void Update()
    {
        nowPrice = PriceManager.GetPrice(CurrencyName);
        if (Trading)
        {
            nowCurrencyRate = ((nowPrice - firstCurrencyCost) / firstCurrencyCost) * Leverage;
            costwon = firstcostwon + firstcostwon * nowCurrencyRate;

            instant_difference = costwon - lastcost;
            ManageMentality(costwon, firstcostwon);
            lastcost = costwon;
        }

        if (costwon <= 0)
        {
            costwon = 0;
            Sell();
        }
    }

    public void SetPosition(float cost, int leverage)
    {
        if (!Trading && leverage > 0 && leverage < 6)
        {
            bool bought = player.PayWon(cost);
            if (!bought)
            {
                Debug.LogWarning("no money");
                return;
            }
            this.firstcostwon = cost;
            this.costwon = cost;
            this.lastcost = cost;
            this.Leverage = leverage;
            this.firstCurrencyCost = PriceManager.GetPrice(CurrencyName);
            Trading = true;
        }
    }

    public void Sell()
    {
        if (Trading)
        {
            float sellPrice = PriceManager.GetPrice(CurrencyName);
            float entryPrice = firstCurrencyCost;
            float realizedPnl = costwon - firstcostwon;

            // 1. 진입가 대비 증감률
            float entryReturnRate = entryPrice > 0f
                ? (sellPrice - entryPrice) / entryPrice
                : (firstcostwon > 0f ? realizedPnl / firstcostwon : 0f);

            // 2. 매도 직전/직후 재산 증감률
            float beforeAsset = Mathf.Max(1f, player.Won);
            player.AddWon(costwon);
            float afterAsset = Mathf.Max(1f, player.Won);
            float assetChangeRate = (afterAsset - beforeAsset) / beforeAsset;

            // 두 비율을 합산해 매도 시점 정신력 변동치 계산
            float sellMentalRaw =
                (entryReturnRate * sellEntrySensitivity) +
                (assetChangeRate * sellAssetSensitivity);

            // 소수점 누적분과 합쳐 정수 반영
            mentalAccumulator += sellMentalRaw;
            int sellMentalDelta = Mathf.Clamp(Mathf.RoundToInt(mentalAccumulator), -20, 20);
            if (sellMentalDelta != 0)
            {
                player.AddMentality(sellMentalDelta);
                mentalAccumulator -= sellMentalDelta;
            }

            Trading = false;
            costwon = 0f;
            firstcostwon = 0f;
            firstCurrencyCost = 0f;
            nowCurrencyRate = 0f;
            peakProfit = 0f;
            troughPnl = 0f;
            mentalStreak = 0f;
            mentalAccumulator = 0f;
        }
    }
}
