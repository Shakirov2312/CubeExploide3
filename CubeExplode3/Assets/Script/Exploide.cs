using UnityEngine;

public class Exploide : MonoBehaviour
{
    [SerializeField]
    private float _radius = 5f;
    [SerializeField]
    private float _power = 400f;

    private Collider[] _targetForExploide;

    private void OnDestroy()
    {
        _targetForExploide = Physics.OverlapSphere(transform.position, _radius);

        foreach (Collider target in _targetForExploide)
        {
            if(target.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.AddExplosionForce(_power,transform.position,_radius);
            }
        }

    }
}