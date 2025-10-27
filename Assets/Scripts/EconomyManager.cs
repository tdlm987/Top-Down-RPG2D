using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EconomyManager : Singleton<EconomyManager>
{
    private TMP_Text coinText;
    private int coinAmount=0;
    const string COIN_TEXT_HASH = "txtCoin";
    public void UpdateCurrentCoin()
    {
        ++coinAmount;
        if (coinText == null)
        {
            coinText=GameObject.Find(COIN_TEXT_HASH).GetComponent<TMP_Text>();
        }
        coinText.text= coinAmount.ToString("D3");
    }
}
