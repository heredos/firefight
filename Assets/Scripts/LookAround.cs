using UnityEngine;
using UnityEngine.InputSystem;

public class LookAround : MonoBehaviour
{
	private InputAction input;
	private float roty=0;
	public Transform cam;
	public float speed;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start(){
		input = InputSystem.actions.FindActionMap("Player").FindAction("Look");
	}

	// Update is called once per frame
	void Update(){
		Vector3 rot = input.ReadValue<Vector2>()*speed;
		transform.Rotate(new Vector3(0, rot.x, 0));

		roty -= rot.y;
		roty = Mathf.Clamp(roty, -70f, 70f);
		cam.localRotation = Quaternion.Euler(roty, 0, 0);

	}
}
