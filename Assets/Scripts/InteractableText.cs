using UnityEngine;
using TMPro;

public class InteractableText : UIElement
{
    TMP_Text text;
    [SerializeField] float textLife = 5f;
    float currentTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();

        text = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
        }
        else if (currentTime <= 0)
        {
            text.enabled = false;
        }
    }

    public void EnableText()
    {
        text.enabled = true;
        currentTime = textLife;
    }
}
