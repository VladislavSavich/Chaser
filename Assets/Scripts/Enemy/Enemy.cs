using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyMover _chaser;
    [SerializeField] private Player _target;
    [SerializeField] private StepsDetector _stepsDeterminator;
    [SerializeField] private Climber _climber;
    [SerializeField] private EnemyRotator _rotator;

    private void OnEnable()
    {
        _stepsDeterminator.StepDetected += _climber.Climb;
    }

    private void OnDisable()
    {
        _stepsDeterminator.StepDetected -= _climber.Climb;
    }

    private void Start()
    {
        if (_target != null)
            _chaser.StartChasing(_target);
    }

    private void Update()
    {
        _rotator.Rotate(_target);
    }
}
