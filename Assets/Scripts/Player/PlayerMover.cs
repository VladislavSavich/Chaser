using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    private CharacterController _characterController;
    private Vector3 _moveDirection = Vector3.zero;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void Move(Vector3 direction)
    {
        direction *= Time.deltaTime;
        _moveDirection = transform.TransformDirection(direction) * _speed;
        _characterController.Move(_moveDirection + Vector3.down);
    }
}
