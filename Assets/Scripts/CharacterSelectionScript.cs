
using UnityEngine;

public class CharacterSelectionScript : MonoBehaviour
{
    public GameObject femaleCharacter;
    public GameObject maleCharacter;

    public void ChangeCharacter(int index)
    {
        femaleCharacter.SetActive(index == 0);
        maleCharacter.SetActive(index == 1);
    }
}
