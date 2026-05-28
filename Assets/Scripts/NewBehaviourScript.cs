using UnityEngine;
using UnityEngine.UI;

public class NewBehaviourScript : MonoBehaviour
{
    WebCamTexture webcam;
    public RawImage img;
    //public GameObject panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        webcam = new WebCamTexture();
        img.texture = webcam;
        webcam.Play();        
    }

    // Update is called once per frame
    void Update()
    {
        if (webcam.didUpdateThisFrame)
        {
            Texture2D tex = new Texture2D(webcam.width, webcam.height);
            tex.SetPixels(webcam.GetPixels());
            tex.Apply();
            FindObjectOfType<FaceDetection>().imageTexture = tex;
        }
    }
}
