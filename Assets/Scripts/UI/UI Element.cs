using UnityEngine;

public class UIElement : MonoBehaviour
{
    GameObject gameCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    virtual protected void Start()
    {
        gameCamera = GameObject.Find("PlayerFollowCamera");
    }

    // Update is called once per frame
    virtual protected void Update()
    {
        transform.LookAt(transform.position + gameCamera.transform.rotation * Vector3.forward, gameCamera.transform.rotation * Vector3.up);
    }
}
