
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CharacterSelectionScript : MonoBehaviour
{
    public GameObject femaleCharacter;
    public GameObject maleCharacter;
    public TMP_Text descriptionText;
    public ScrollRect descriptionScroll;

    void Start()
    {
        ChangeCharacter(0);
    }

    public void ChangeCharacter(int index)
    {
        femaleCharacter.SetActive(index == 0);
        maleCharacter.SetActive(index == 1);

        if (index == 0)
        {
            descriptionText.text = "Sievietes tēls\n\n" +
                "Izveido savu unikālo stilu, kombinējot dažādus apģērbus, apavus un aksesuārus.\n\n" +
                "Izvēlies elegantu, sportisku vai ikdienišķu apģērbu. Eksperimentē ar krāsām un dažādiem modes stiliem.";
        }
        else
        {
            descriptionText.text = "Vīrieša tēls\n\n" +
                "Izveido modernu un individuālu stilu.\n\n" +
                "Kombinē dažādus apģērbus un aksesuārus, lai radītu piemērotu tēlu ikdienai, darbam vai īpašiem pasākumiem.";
        }

        Canvas.ForceUpdateCanvases();
        descriptionScroll.verticalNormalizedPosition = 1f;
    }
}
