using UnityEngine;

public class SlopeDeterminant : MonoBehaviour
{
    [SerializeField] private float _rayDistance = 1f;
    public float Angle;

    public float CurrentSlopeAngle { get; private set; }
    public Vector3 GroundNormal { get; private set; }

    private void Update()
    {
        CheckSlopeAngle();
    }

    private void CheckSlopeAngle()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, _rayDistance))
        {
            GroundNormal = hit.normal;
            CurrentSlopeAngle = Vector3.Angle(GroundNormal, Vector3.up);
            Angle = CurrentSlopeAngle;
        }
        else
        {
            CurrentSlopeAngle = 0;
        }
    }
}
