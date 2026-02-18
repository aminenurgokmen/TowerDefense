using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoneyManager : MonoBehaviour
{
  public static MoneyManager instance;
  public TMP_Text moneyText;

  public int money = 0;

  void Awake()
  {
    instance = this;
  }
  void Start()
  {
    UpdateUI();
  }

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

  public void UpdateUI()
  {
    if(money <= 0)
    {
      money = 0;
    }
    moneyText.text = money.ToString();

    if (UIManager.instance != null)
    {
      UIManager.instance.UpdateTurretCardsAffordability();
    }
  }
}
