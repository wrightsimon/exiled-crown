using UnityEngine;
using Cinemachine;

public class PlayerFollowCameraSetup : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var cam = GetComponent<CinemachineVirtualCamera>();

        if (cam != null)
        {
            cam.Follow = GameObject.FindWithTag("Player").transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
