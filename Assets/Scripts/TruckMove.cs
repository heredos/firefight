//using System.Numerics;
using TMP_Ruby;
using UnityEngine;

public class TruckMove : MonoBehaviour{
	public float Speed;
	public float speedMult = 1;
	public ScoreCounter score;

    // Update is called once per frame
    void FixedUpdate(){
		speedMult -= Time.fixedDeltaTime;
		speedMult = speedMult<=1.0f?1.0f:speedMult;
		if (transform.localPosition.z >= 22.0f){
			score.End();
		}
		else {
			transform.localPosition += new Vector3(0,0,Speed*Time.fixedDeltaTime*speedMult);
		}
    }
}
