using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyRotator : MonoBehaviour
{
    private Vector3 _direction;
    private Quaternion _targetRotation;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Rotate(Player target)
    {
        _direction = (target.transform.position - transform.position).normalized;
        _targetRotation = Quaternion.LookRotation(_direction);
        _targetRotation = Quaternion.Euler(0, _targetRotation.eulerAngles.y, 0);
        _rigidbody.MoveRotation(_targetRotation);
    }
}
