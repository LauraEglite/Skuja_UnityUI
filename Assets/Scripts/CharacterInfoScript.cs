
using UnityEngine;
using TMPro;
using System;

public class CharacterInfoScript : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_InputField birthYearInput;
    public TMP_Text resultText;
    public TMP_Dropdown characterDropdown;

    public void CalculateAge()
    {
        string characterName = nameInput.text;
        int currentYear = DateTime.Now.Year;

        if (string.IsNullOrWhiteSpace(characterName))
        {
            resultText.text = "Ievadi tēla vārdu!";
            return;
        }

        if (int.TryParse(birthYearInput.text, out int birthYear)
            && birthYear > 0 && birthYear <= currentYear)
        {
            int age = currentYear - birthYear;

            string genderEnding = characterDropdown.value == 0
                ? "veca" : "vecs";

            resultText.text = characterName + " ir "
                + age + " gadus " + genderEnding + "!";
        }
        else
        {
            resultText.text = "Ievadi derīgu dzimšanas gadu!";
        }
    }
}
