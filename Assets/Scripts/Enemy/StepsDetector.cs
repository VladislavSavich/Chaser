using System;
using UnityEngine;

public class StepsDetector : MonoBehaviour
{
    [SerializeField] private Transform _lowerPoint;
    [SerializeField] private Transform _upperPoint;
    [SerializeField] private float _lowerRayDistance;
    [SerializeField] private float _upperRayDistance;

    public event Action StepDetected;

    private void Update()
    {
        CheckStepInFront();
    }

    private void CheckStepInFront()
    {
        if (Physics.Raycast(_lowerPoint.position, transform.forward, out RaycastHit loverHitInfo, _lowerRayDistance))
        {
            if (!Physics.Raycast(_upperPoint.position, transform.forward, out RaycastHit upperHitInfo, _upperRayDistance))
            {
                StepDetected?.Invoke();
            }
        }
    }
}
