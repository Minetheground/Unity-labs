using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class CubeControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.SendMessage("Hello World");
        Receiver recieve = new Receiver();
        recieve.ToString();
    }
}
