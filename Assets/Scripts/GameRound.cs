using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameRound : MonoBehaviour
{
    // Dice variables
    [SerializeField] GameObject[] dices;
    private int[] diceState;
    // Dice State: 0 is active, 1 is keep, 2 is lock, 3 is put away

    // Other variables
    [SerializeField] GameObject reroll;
    [SerializeField] GameObject addition;
    [SerializeField] GameObject multiplier;
    [SerializeField] GameObject[] scoreSlots;
    [SerializeField] GameObject confirmButton;
    [SerializeField] GameObject confirmMessage;
    [SerializeField] GameObject totalScoreText;
    [SerializeField] GameObject gameOverMessage;
    private int rerollValue;
    private int additionValue;
    private int multiplierValue;
    private int[] scoreSlotsState;
    private int scoreSlotSelected;
    private int totalScore;
    private int gameProgress;
    // Score Slot State: 0 is active, 1 is selected, 2 is locked

    // Script variables
    [SerializeField] Reroll rerollScript;
    [SerializeField] DiceStateChange DSCScript;
    [SerializeField] CalculationScript calcScript;

    void Start()
    {
        if (dices.Length < 5)
        {
            Debug.Log("dices are not complete");
        }

        if (rerollScript == null)
        {
            Debug.Log("rerollScript is null");
        }

        if (DSCScript == null)
        {
            Debug.Log("DSCScript is null");
        }

        if (calcScript == null)
        {
            Debug.Log("calcScript is null");
        }

        diceState = new int[dices.Length];
        scoreSlotsState = new int[scoreSlots.Length];
        scoreSlotSelected = -1;
        totalScore = 0;
        gameProgress = 0;

        NewRound();
    }

    public void NewRound()
    {
        EmptyScoreSlots();

        EmptyDiceRolls();

        //RandomizeDices();

        if (reroll != null)
        {
            rerollValue = 3;
            reroll.GetComponent<TMP_Text>().text = "X" + rerollValue;
        }
        else
        {
            Debug.Log("reroll is null");
        }

        if (addition != null)
        {
            additionValue = 0;
            addition.GetComponent<TMP_Text>().text = "+" + additionValue;
        }
        else
        {
            Debug.Log("addition is null");
        }

        if (multiplier != null)
        {
            multiplierValue = 1;
            multiplier.GetComponent<TMP_Text>().text = "X" + multiplierValue;
        }
        else
        {
            Debug.Log("multiplier is null");
        }

        if (gameOverMessage != null)
        {
            gameOverMessage.SetActive(false);
        }
        else
        {
            Debug.Log("gameOverMessage is null");
        }
    }

    private void EmptyScoreSlots()
    {
        if (gameProgress >= scoreSlots.Length)
        {
            for (int i = 0; i < scoreSlotsState.Length; i++) 
            {
                scoreSlotsState[i] = 0;
            }

            if (totalScoreText != null)
            {
                totalScoreText.GetComponent<TMP_Text>().text = "Total Score: " + 0;
            }
            else
            {
                Debug.Log("totalScoreText is null");
            }

            gameProgress = 0;
        }

        for (int i = 0; i < scoreSlots.Length; i++) 
        {
            if (scoreSlotsState[i] != 2)
            {
                scoreSlots[i].GetComponent<TMP_Text>().text = "-";
                scoreSlots[i].GetComponent<TMP_Text>().color = Color.white;
            }
            
        }
    }

    private void EmptyDiceRolls()
    {
        if (gameProgress < scoreSlots.Length)
        {
            for (int i = 0; i < dices.Length; i++)
            {
                diceState[i] = 0;
                dices[i].GetComponent<TMP_Text>().text = "-";
                dices[i].GetComponent<TMP_Text>().color = Color.white;
            }
        }
    }

    public void RandomizeDices()
    {
        for (int i = 0; i < dices.Length; i++)
        {
            int diceValue = Random.Range(1, 7);
            dices[i].GetComponent<TMP_Text>().text = "" + diceValue;
            dices[i].GetComponent<TMP_Text>().color = Color.white;
            diceState[i] = 0;
        }

        for (int i = 0; i < scoreSlots.Length; i++)
        {
            calcScript.calculateCategoryScore(scoreSlots[i], scoreSlotsState[i], dices);
        }
    }

    public void Reroll()
    {
        if (rerollScript != null)
        {
            if (rerollScript.RerollDice(reroll, rerollValue, dices, diceState))
            {
                rerollValue--;
                reroll.GetComponent<TMP_Text>().text = "X" + rerollValue;
            }
        }

        for (int i = 0; i < scoreSlots.Length; i++)
        {
            calcScript.calculateCategoryScore(scoreSlots[i], scoreSlotsState[i], dices);
        }
    }

    public void SwapState(int diceIndex)
    {
        if (DSCScript != null)
        {
            DSCScript.GetComponent<DiceStateChange>().ChangeDiceState(dices, diceState, diceIndex, 1);
        }
        else
        {
            Debug.Log("DSCScript is null");
        }
    }

    public void SelectScoreSlot(int scoreSlotIndex)
    {
        if (scoreSlotSelected == scoreSlotIndex)
        {
            CancelScoreSlot();
            return;
        }
        else if (scoreSlotsState[scoreSlotIndex] == 2 || scoreSlots[scoreSlotIndex].GetComponent<TMP_Text>().text.Equals("-"))
        {
            return;
        }

        scoreSlotSelected = scoreSlotIndex;

        for (int i = 0; i < scoreSlots.Length; i++)
        {
            if (scoreSlotsState[i] == 2)
            {
                continue;
            }
            scoreSlots[i].GetComponent<TMP_Text>().color = Color.white;
        }

        scoreSlots[scoreSlotSelected].GetComponent<TMP_Text>().color = Color.yellow;

        if (confirmButton != null && confirmMessage != null)
        {
            confirmButton.gameObject.SetActive(true);
            confirmMessage.GetComponent<TMP_Text>().text = "Score for \"" + scoreSlots[scoreSlotSelected].name + "\"?";
        }
        else
        {
            Debug.Log("confirmButton and/or confirmMessage is null");
        }
    }

    public void ConfirmScoreSlot()
    {
        scoreSlots[scoreSlotSelected].GetComponent<TMP_Text>().color = Color.green;
        scoreSlotsState[scoreSlotSelected] = 2;
        if (confirmButton != null)
        {
            confirmButton.gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("confirmButton is null");
        }

        totalScore += int.Parse(scoreSlots[scoreSlotSelected].GetComponent<TMP_Text>().text);

        if (totalScoreText != null)
        {
            totalScoreText.GetComponent<TMP_Text>().text = "Total Score: " + totalScore;
        }
        else 
        {
            Debug.Log("totalScoreText is null");
        }

        scoreSlotSelected = -1;
        gameProgress++;

        Debug.Log(gameProgress);
        Debug.Log(scoreSlots.Length);

        if (gameProgress >= scoreSlots.Length) 
        {
            if (gameOverMessage != null) 
            {
                gameOverMessage.SetActive(true);
            }
            else
            {
                Debug.Log("gameOverMessage is null");
            }
        }
        else
        {
            NewRound();
        } 
    }

    public void CancelScoreSlot()
    {
        scoreSlots[scoreSlotSelected].GetComponent<TMP_Text>().color = Color.white;
        scoreSlotSelected = -1;
        if (confirmButton != null)
        {
            confirmButton.gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("confirmButton and/or cancelButton is null");
        }
    }
}
