using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Climber : MonoBehaviour
{
    [SerializeField] private float _stepForce = 1f;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Climb()
    {
        _rigidbody.AddForce(Vector3.up * _stepForce, ForceMode.Force);
    }
}
