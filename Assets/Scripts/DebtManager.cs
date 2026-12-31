using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
class Debt
{
    public float startAmount;
    public float amount;
    public float interestRate;
    public bool isCompound; // 복리 여부
}
public class DebtManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Button RepayButton;
    List<Debt> debts;
    void Start()
    {
        debts = new List<Debt>();
        RepayButton.onClick.AddListener(() => RepayAll(player.Won));
    }

    public Player player;

    public void AddDebt(float amount, float interestRate, bool isCompound)
    {
        Debt newDebt = new Debt
        {
            startAmount = amount,
            amount = amount,
            interestRate = interestRate,
            isCompound = isCompound
        };
        debts.Add(newDebt);

        player.AddWon(amount);
    }

    // Update is called once per frame
    [SerializeField] private float interval = 30f;
    [SerializeField] private float interval2 = 1f;
    private float timer;
    private float timer2;

    public float GetTotalDebt()
    {
        float totalDebt = 0f;
        for (int i = 0; i < debts.Count; i++)
        {
            totalDebt += debts[i].amount;
        }
        return totalDebt;
    }

    public void RepayAll(float amount)
    {
        if (player.Won >= amount)
        {
            player.AddWon(-amount);
            float remainingAmount = amount;
            for (int i = 0; i < debts.Count; i++)
            {
                Debt currentDebt = debts[i];
                if (remainingAmount >= currentDebt.amount)
                {
                    remainingAmount -= currentDebt.amount;
                    currentDebt.amount = 0f;
                }
                else
                {
                    currentDebt.amount -= remainingAmount;
                    remainingAmount = 0f;
                    break;
                }
            }
            player.AddWon(remainingAmount);
            debts.RemoveAll(debt => debt.amount <= 0f);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        timer2 += Time.deltaTime;
        if (timer >= interval)
        {
            timer -= interval; // 누적 오차 줄이기
            for (int i = 0; i < debts.Count; i++)
            {
                Debt currentDebt = debts[i];
                if (currentDebt.isCompound)
                {
                    currentDebt.amount *= (1 + currentDebt.interestRate);
                }
                else
                {
                    currentDebt.amount += currentDebt.startAmount * currentDebt.interestRate;
                }
            }
        }

        if (timer2 >= interval2)
        {
            timer2 -= interval2; // 누적 오차 줄이기
            float totalDebt = GetTotalDebt();
            if (totalDebt > 0f)
            {
                player.AddMentality((int) -(totalDebt / (Mathf.Max(totalDebt - player.Won, 0f) + 20000f))); // 0으로 나누는 것을 방지
            }
        }
    }
}
