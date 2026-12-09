using UnityEngine;

public class RayCaster : MonoBehaviour
{
    [SerializeField]
    private int maxDistance = 100;

    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Ray ray=Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit,maxDistance))
        {
            if (hit.collider.GetComponent<Cube>() is not null)
            {
                hit.collider.GetComponent<Cube>().GetPressed();
            }
        }
    }
}