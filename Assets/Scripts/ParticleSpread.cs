using Unity.VisualScripting;
using UnityEngine;
using Unity.Mathematics;

public class ParticleSpread : MonoBehaviour {
	public float InitialVelocity;
	public GameObject nextParticle;//{ get; set; }
	public GameObject previousParticle;// { get; set; }
	public GameObject splashEffect;

	private Rigidbody rb;
	private float startTime;
	private Vector3 lastPos;
	private LineRenderer lr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
		rb = GetComponent<Rigidbody>();
		lr = GetComponent<LineRenderer>();
		rb.AddForce(math.rotate(transform.rotation, new Vector3(0,0,InitialVelocity)));
		startTime = Time.fixedTime;
		lastPos = transform.position;
	}

	void FixedUpdate() {
		// go for a splash?
		{
			Vector3 p1, p2;
			p1 = transform.position;
			p2 = nextParticle != null ? nextParticle.transform.position : lastPos;

			RaycastHit hit;
			if ( BidiRaycast(p1, p2, out hit) ){
				if (nextParticle != null){
					// diminish the fire if it is one
					FireScript fs = hit.collider.gameObject.GetComponent<FireScript>();
					if (fs != null){
						fs.Hit();
					}

					// if we hit the firetruck, speed it up a little
					TruckMove tm = hit.collider.gameObject.GetComponentInParent<TruckMove>();
					if (tm != null){
						tm.speedMult = 5;
					}

					//spawn a splash effect before dying
					GameObject splash = Instantiate(splashEffect, hit.point, Quaternion.Euler(new Vector3(-90, 0, 0)));
					float w = Time.fixedTime - startTime;
					splash.transform.localScale = new Vector3(w, w, .3f);

					// delete the particles
					print("particle " + nextParticle.name + " deleted by " + gameObject.name + ".");
					ParticleSpread np = nextParticle.GetComponent<ParticleSpread>();
					//sometimes the previous particle is actually the gun, so account for that too.
					if (np != null)
						np.splash();
				}
				print("particle " + gameObject.name + " deleted itself");
				splash();
			}
			lastPos = transform.position;
		}

		//update the line renderer to be in the right place
		//old rendering
		/*
		if (nextParticle != null){
			lr.SetPosition(0, transform.position);
			lr.SetPosition(1, nextParticle.transform.position);
		}*/
		//now we draw a clean line by taking all the particles that are following us if we are leading a pack
		{
			if (previousParticle == null){
				GameObject cp = gameObject;
				int iterator = 0;
				lr.startWidth =   (Time.fixedTime - startTime);
				while (cp != null) {
					lr.positionCount = iterator+1;
					lr.SetPosition(iterator++, cp.transform.position);
					ParticleSpread ps = cp.GetComponent<ParticleSpread>();
					if (ps != null){
						lr.endWidth =  (Time.fixedTime - ps.startTime);
						cp = ps.nextParticle;
					} else {
						cp = null;
					}

				}
			}
		}

		// don't keep particles forever, as they might glitch in the ground
		if (Time.fixedTime - startTime > 10) {
			splash();
		}
	}

	void splash() {
		if (nextParticle != null) {
			ParticleSpread ps = nextParticle.GetComponent<ParticleSpread>();
			if (ps != null) {
				ps.previousParticle = null;
			}
		}
		if (previousParticle != null){
			previousParticle.GetComponent<ParticleSpread>().nextParticle = null;
		}

		/*
		//spawn a splash effect before dying
		GameObject splash = Instantiate(splashEffect, transform.position, Quaternion.Euler(new Vector3(-90, 0, 0)));
		float w = Time.fixedTime - startTime;
		splash.transform.localScale = new Vector3(w, w, .3f);*/

		gameObject.SetActive(false);
		Destroy(gameObject);
	}

	bool BidiRaycast(Vector3 p1, Vector3 p2, out RaycastHit h){
		RaycastHit h1, h2;
		bool t1, t2;
		t1 = Physics.Linecast(p1, p2, out h1);
		t2 = Physics.Linecast(p2, p1, out h2);
		if (t1){
			h = h1;
			return true;
		}else if (t2){
			h = h2;
			return true;
		}
		h = h1;
		return false;
	}
}
