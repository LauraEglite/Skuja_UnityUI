
using UnityEngine;

public class CharacterSizeScript : MonoBehaviour
{
    public RectTransform characterContainer;

    public void ChangeHeight(float value)
    {
        Vector3 scale = characterContainer.localScale;
        scale.y = value;
        characterContainer.localScale = scale;
    }

    public void ChangeWidth(float value)
    {
        Vector3 scale = characterContainer.localScale;
        scale.x = value;
        characterContainer.localScale = scale;
    }
}
