using UnityEngine;

public class ColorRandom : MonoBehaviour
{
    void Start()
    {
        GetComponent<MeshRenderer>().material.color = Random.ColorHSV();
    }
}