using UnityEngine;

public class EndSplash : MonoBehaviour{
	float startTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
		startTime = Time.fixedTime;
    }

    // Update is called once per frame
    void Update(){
		if (Time.fixedTime - startTime > 1){
			Destroy(gameObject);
		}
		transform.localScale /= 1.05f;

    }
}
