using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;
using Unity.Hierarchy;

public class WaterParticleManager : MonoBehaviour{
	public Transform spawnOrigin;
	public float spawnRate;
	public GameObject particle;
	public OVRInput.Controller m_controller;


	private float lastSpawn;
	private float timeBetweenSpawns;
	private InputAction input;
	private GameObject lastParticle;
	private int iterator = 0;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start(){
		timeBetweenSpawns = 1.0f / spawnRate;
		input = InputSystem.actions.FindActionMap("Player").FindAction("Attack");
    }

    // Update is called once per frame
    void Update(){
    	float pressure = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, m_controller);
		// would it be time to throw a new particle?
		if (Time.fixedTime - lastSpawn > timeBetweenSpawns){
			// check wether we are trying to throw water
			if (input.inProgress||pressure>=0.01f){
				pressure = pressure < 0.01f ? 1.0f:pressure;
				// if we are not stopping the flow, ad and register the next particle
				GameObject p = Instantiate(particle, spawnOrigin.position, spawnOrigin.rotation);
				p.name = (++iterator).ToString();
				ParticleSpread wp = p.GetComponent<ParticleSpread>();
				wp.previousParticle = lastParticle;
				if (lastParticle != null){
					lastParticle.GetComponent<ParticleSpread>().nextParticle = p;
				}
				wp.InitialVelocity *= pressure;
				lastParticle = p;
				//wp.nextParticle = this.gameObject;
				lastSpawn = Time.fixedTime;
			}
			else{
				// if the flow stopped unregister the particle
				if (lastParticle != null){
					lastParticle.GetComponent<ParticleSpread>().nextParticle = null;
					lastParticle = null;
				}
			}
		}

		// render splashes around the fire lance if we are throwing water
		spawnOrigin.gameObject.GetComponent<MeshRenderer>().enabled = input.inProgress || OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, m_controller)>0.01;
		spawnOrigin.gameObject.GetComponent<ParticleSystem>().enableEmission = input.inProgress || OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, m_controller)>0.01;
		spawnOrigin.gameObject.GetComponent<AudioSource>().volume = pressure;
    }
}
