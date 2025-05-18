using PsychoticLab;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapExitController : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(Random.Range(1,5));
        }
    }
}
