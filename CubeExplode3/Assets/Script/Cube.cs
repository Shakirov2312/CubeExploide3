using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField]
    private int _divider = 2;
    [SerializeField]
    private GameObject _cube;
    [SerializeField]
    private float _chance = 0.5f;
    [SerializeField]
    private int _minChance = 0;
    [SerializeField]
    private int _maxChance = 100;
    [SerializeField]
    private int _maxNumber = 7;
    [SerializeField]
    private int _minNumber = 2;

    private void Start()
    {
        _cube = gameObject;
        _cube.transform.localScale = _cube.transform.localScale/_divider;
        _chance = _chance * _divider;
    }

    public void GetPressed()
    {
        if (GetShance())
        {
            for (int i = 0; i <= Random.Range(_minNumber, _maxNumber); i++)
            {
                Instantiate(_cube, transform.position, Quaternion.identity);
            }
        }

        Destroy(gameObject);
    }

    private bool GetShance()
    {
        float chance =  _maxChance / _chance;

        if (Random.Range(_minChance, _maxChance) < chance)
        {
            return true;
        }

        return false;
    }
}