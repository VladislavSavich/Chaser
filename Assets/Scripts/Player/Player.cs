using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private PlayerMover _mover;
    [SerializeField] private PlayerRotator _rotater;

    private void Update()
    {
        _mover.Move(_inputReader.Direction);
        _rotater.Rotate(_inputReader.CameraView, _inputReader.BodyView);
    }
}
