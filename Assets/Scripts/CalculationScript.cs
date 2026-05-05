using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.Windows;

public class CalculationScript : MonoBehaviour
{
    public void calculateCategoryScore(GameObject scoreSlot, int scoreSlotState, GameObject[] dices)
    {
        if (scoreSlotState == 2)
        {
            return;
        }

        string slotName = scoreSlot.name;
        int score = 0;
        if (slotName.Equals("Ones"))
        {
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 1)
                {
                    score++;
                }
            }
        }
        else if (slotName.Equals("Twos"))
        {
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 2)
                {
                    score += 2;
                }
            }
        }
        else if (slotName.Equals("Threes"))
        {
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 3)
                {
                    score += 3;
                }
            }
        }
        else if (slotName.Equals("Fours"))
        {
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 4)
                {
                    score += 4;
                }
            }
        }
        else if (slotName.Equals("Fives"))
        {
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 5)
                {
                    score += 5;
                }
            }
        }
        else if (slotName.Equals("Sixes"))
        {
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 6)
                {
                    score += 6;
                }
            }
        }
        else if (slotName.Equals("3 of a Kind"))
        {
            int duplicateValue = DuplicatesExist(3, dices);
            if (duplicateValue != 0)
            {
                for (int i = 0; i < dices.Length; i++)
                {
                    score += int.Parse(dices[i].GetComponent<TMP_Text>().text);
                }
            }
        }
        else if (slotName.Equals("4 of a Kind"))
        {
            int duplicateValue = DuplicatesExist(4, dices);
            if (duplicateValue != 0)
            {
                score = 4 * duplicateValue;
            }
        }
        else if (slotName.Equals("Small Straight"))
        {
            bool one = false;
            bool two = false;
            bool three = false;
            bool four = false;
            bool five = false;
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 1)
                {
                    one = true;
                }
                else if (diceValue == 2)
                {
                    two = true;
                }
                else if (diceValue == 3)
                {
                    three = true;
                }
                else if (diceValue == 4)
                {
                    four = true;
                }
                else if (diceValue == 5)
                {
                    five = true;
                }

                if (one && two && three && four && five)
                {
                    score = 30;
                }
            }
        }
        else if (slotName.Equals("Large Straight"))
        {
            bool two = false;
            bool three = false;
            bool four = false;
            bool five = false;
            bool six = false;
            for (int i = 0; i < dices.Length; i++)
            {
                int diceValue = int.Parse(dices[i].GetComponent<TMP_Text>().text);
                if (diceValue == 2)
                {
                    two = true;
                }
                else if (diceValue == 3)
                {
                    three = true;
                }
                else if (diceValue == 4)
                {
                    four = true;
                }
                else if (diceValue == 5)
                {
                     five = true;
                }
                else if (diceValue == 6)
                {
                    six = true;
                }

                if (two && three && four && five && six)
                {
                    score = 30;
                }
            }
        }
        else if (slotName.Equals("Full House"))
        {
            int duplicateValue3 = DuplicatesExist(3, dices);
            int duplicateValue2 = DuplicatesExist(2, dices);
            if (duplicateValue3 != 0 && duplicateValue2 != 0)
            {
                for (int i = 0; i < dices.Length; i++)
                {
                    score += int.Parse(dices[i].GetComponent<TMP_Text>().text);
                }
            }
        }
        else if (slotName.Equals("Yacht"))
        {
            int duplicateValue = DuplicatesExist(5, dices);
            if (duplicateValue != 0)
            {
                score = 50;
            }
        }
        else if (slotName.Equals("Chance"))
        {
            for (int i = 0; i < dices.Length; i++)
            {
                score += int.Parse(dices[i].GetComponent<TMP_Text>().text);
            }
        }
        else
        {
            Debug.Log("unidentified slotName");
        }

        scoreSlot.GetComponent<TMP_Text>().text = "" + score;
    }

    //private bool SlotIsEmpty(GameObject scoreSlot)
    //{
    //    string score = scoreSlot.GetComponent<TMP_Text>().text;
    //    if (!int.TryParse(score, out int a))
    //    {
    //        return true;
    //    }
    //    return false;
    //}

    private int DuplicatesExist(int duplicatesNumber, GameObject[] dices)
    {
        // Only works for 2 duplicates and more
        if (duplicatesNumber < 2)
        {
            Debug.Log("duplicatesNumber is less than 3");
            return 0;
        }

        for (int i = 0; i < dices.Length; i++)
        {
            string diceValue = dices[i].GetComponent<TMP_Text>().text;
            int duplicates = 0;
            for (int j = 0; j < dices.Length; j++)
            {
                string currentValue = dices[j].GetComponent<TMP_Text>().text;
                if (i == j)
                {
                    continue;
                }

                if (diceValue == currentValue)
                {
                    duplicates++;
                }
            }

            if (duplicates + 1 == duplicatesNumber)
            {
                return int.Parse(diceValue);
            }
        }
        //joe here
        return 0;
    }
}
