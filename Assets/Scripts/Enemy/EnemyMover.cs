using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private SlopeDeterminant _slopeDeterminant;
    [SerializeField] private float _minimumDistance = 20f;
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _speedLimit = 5f;

    private float _distance;
    private Vector3 _direction;
    private Vector3 _horiaontalDirection;
    private Vector3 _horizontalVelocity;
    private Vector3 _limitedVelocity;
    private Coroutine _movingCoroutine;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void StartChasing(Player target)
    {
        if (_movingCoroutine != null)
            StopCoroutine(_movingCoroutine);

        _movingCoroutine = StartCoroutine(MoveToTarget(target));
    }

    private void LimitMaxSpeed(float maxSpeed)
    {
        _horizontalVelocity = new Vector3(_rigidbody.velocity.x, _rigidbody.velocity.y, _rigidbody.velocity.z);

        if (_horizontalVelocity.magnitude > maxSpeed)
        {
            _limitedVelocity = _horizontalVelocity.normalized * maxSpeed;
            _rigidbody.velocity = new Vector3(_limitedVelocity.x, _limitedVelocity.y, _limitedVelocity.z);
        }
    }

    private IEnumerator MoveToTarget(Player target)
    {
        while (enabled)
        {
            yield return null;

            _distance = (transform.position - target.transform.position).sqrMagnitude;
            _direction = (target.transform.position - transform.position).normalized;
            _horiaontalDirection = new Vector3(_direction.x, 0, _direction.z);

            if (_distance > _minimumDistance)
            {
                _rigidbody.AddForce(_horiaontalDirection * (_speed + _slopeDeterminant.CurrentSlopeAngle), ForceMode.Force);
            }
            else
            {
                _rigidbody.velocity = Vector3.zero;
            }

            LimitMaxSpeed(_speedLimit);
        }
    }
}
