using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GravityAplicator : MonoBehaviour
{
    [SerializeField] private SlopeDeterminant _slopeDeterminant;
    [SerializeField] private float _gravityValueOnSlope = 15f;
    [SerializeField] private float _gravityValueOnPlane = 3f;

    private float _forceValue;
    private Vector3 _stickForce;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        PressDown();
    }

    private void PressDown()
    {
        _forceValue = _slopeDeterminant.CurrentSlopeAngle > 0f ? _gravityValueOnSlope : _gravityValueOnPlane;

        _stickForce = -_slopeDeterminant.GroundNormal * _forceValue;
        _rigidbody.AddForce(_stickForce, ForceMode.Force);
    }
}
