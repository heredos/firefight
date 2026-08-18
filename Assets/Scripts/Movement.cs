using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;

public class Movement : MonoBehaviour{
	//public InputActionAsset inputActions;
	public float speed;
	public float speedClamp;

	private Rigidbody rb;
	private InputAction input;

	void Start(){
		rb = GetComponent<Rigidbody>();
		input = InputSystem.actions.FindActionMap("Player").FindAction("Move");
	}

    // Update is called once per frame
    void Update(){
		Vector2 mv = input.ReadValue<Vector2>();
		rb.AddForce(math.rotate(transform.rotation, new Vector3(mv.x, 0, mv.y) * speed));
    }
}
