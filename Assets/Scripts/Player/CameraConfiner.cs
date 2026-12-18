using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraConfiner : MonoBehaviour
{
    public GameObject virtualCam;
    public bool startingCam;

    private void Awake()
    {
        if(startingCam) virtualCam.SetActive(true);
        else virtualCam.SetActive(false);
        virtualCam.GetComponent<CinemachineCamera>().Follow = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && !other.isTrigger)
        {
            virtualCam.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !other.isTrigger)
        {
            virtualCam.SetActive(false);
        }
    }
}
