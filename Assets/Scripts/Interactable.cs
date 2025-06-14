using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Interactable : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] InteractableText text;

    void Update()
    {
        if (image.enabled == true) { DisableImage(); }
    }

    public void EnableImage()
    {
        image.enabled = true;
    }

    void DisableImage()
    {
        image.enabled = false;
    }

    public virtual void OnInteract()
    {
        text.EnableText();
    }
}
