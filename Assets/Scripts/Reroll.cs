using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Reroll : MonoBehaviour
{
    public bool RerollDice(GameObject reroll, int rerollValue, GameObject[] dices, int[] diceState)
    {
        if (rerollValue <= 0)
        {
            Debug.Log("rerollValue is 0 or less");
            return false;
        }

        for (int i = 0; i < dices.Length; i++)
        {
            if (diceState[i] == 0)
            {
                int diceValue = Random.Range(1, 7);
                dices[i].GetComponent<TMP_Text>().text = "" + diceValue;
                dices[i].GetComponent<TMP_Text>().color = Color.white;
                diceState[i] = 0;
            }
        }

        Debug.Log("Reroll complete");
        return true;
    }
}
