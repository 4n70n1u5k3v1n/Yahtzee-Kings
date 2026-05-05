using TMPro;
using UnityEngine;

public class DiceStateChange : MonoBehaviour
{
    public void ChangeDiceState(GameObject[] dices, int[] diceState, int diceIndex, int targetState)
    {
        // Swapping states exclusively between active and keep (0 and 1)
        if (diceState[diceIndex] < 2 && targetState == 1 && !dices[diceIndex].GetComponent<TMP_Text>().text.Equals("-"))
        {
            if (diceState[diceIndex] == 0)
            {
                diceState[diceIndex]++;
                dices[diceIndex].GetComponent<TMP_Text>().color = Color.yellow;
            }
            else
            {
                diceState[diceIndex]--;
                dices[diceIndex].GetComponent<TMP_Text>().color = Color.white;
            }
        }
        else if (targetState > 1)
        {
            diceState[diceIndex] = targetState;
        }
    }
}
