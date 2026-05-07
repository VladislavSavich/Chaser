using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string Horizontal = "Horizontal";
    private const string Vertical = "Vertical";
    private const string MouseX = "Mouse X";
    private const string MouseY = "Mouse Y";

    public Vector3 Direction { get; private set; }
    public Vector3 CameraView { get; private set; }
    public Vector3 BodyView { get; private set; }

    private void Update()
    {
        Direction = new Vector3(Input.GetAxis(Horizontal), 0f, Input.GetAxis(Vertical));
        CameraView = -Input.GetAxis(MouseY) * Time.deltaTime * Vector3.right;
        BodyView = Input.GetAxis(MouseX) * Time.deltaTime * Vector3.up;
    }
}
