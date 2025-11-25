using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public TMP_Text moneyText;

    private int money = 0;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            AddMoney(30);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            AddMoney(15);
        }
    }

    void AddMoney(int amount)
    {
        money += amount;
        /*
                // Para harcadığında sıfırın altına inmesin

                if (money < 0)
                    money = 0;
        */
        UpdateUI();

    }

    void UpdateUI()
    {
        moneyText.text = "Money: " + money.ToString();
    }
}
