using UnityEngine;

public class CameraFeed : MonoBehaviour
{
    WebCamTexture camTexture;

    void Start()
    {
        camTexture = new WebCamTexture();
        GetComponent<Renderer>().material.mainTexture = camTexture;
        camTexture.Play();
    }
}