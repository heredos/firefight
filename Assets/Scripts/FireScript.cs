using System;
using NUnit.Framework.Internal;
using TMPro;
using Unity.Mathematics;
using Unity.XR.CoreUtils;
using UnityEngine;

public class FireScript : MonoBehaviour{
	public float power = 1.0f;
	public GameObject counter;

	private float currentPower;
	private float randomCoef;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
		randomCoef = UnityEngine.Random.Range(0, 100);
		counter.GetComponent<ScoreCounter>().registerFire((int)(power*10));
    }

	// Update is called once per frame
	void FixedUpdate(){
		currentPower -= (currentPower - power) * 0.1f;
		transform.localScale = new Vector3(1, (math.sin(Time.fixedTime * 10 + randomCoef) * 0.5f + 1.5f), 1) * currentPower;
		if (power <= .1){
			Destroy(gameObject);
		}
		gameObject.GetNamedChild("Triangle").GetComponent<AudioSource>().volume = power / 3.0f;
	}

	public void Hit() {
		power -= 0.1f;
		GetComponent<AudioSource>().Play();
		GetComponentInChildren<AudioSource>().volume = power/6.0f;
		counter.GetComponent<ScoreCounter>().registerHit();
	}
}
