using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bar : MonoBehaviour
{
    GameObject _background;
    GameObject _foreground;
    GameObject gameCamera;

    void Awake()
    {
        _background = transform.GetChild(0).gameObject;
        _foreground = transform.GetChild(1).gameObject;
    }

    void Start()
    {
        gameCamera = GameObject.Find("PlayerFollowCamera");
    }

    void Update()
    {
        transform.LookAt(transform.position + gameCamera.transform.rotation * Vector3.forward, gameCamera.transform.rotation * Vector3.up);
    }

    public GameObject GetBackground()
    {
        return _background;
    }

    public GameObject GetForeground()
    {
        return _foreground;
    }
}
