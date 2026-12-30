using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour {
	
	[HideInInspector]
	public bool IsPuckHit=false;
	public float smooth=3f;
	//private Ray ray;
	//private RaycastHit rayHit;
	//private float depth=6;
	public Vector3 InitialPosition;
	private RaycastHit hit;
	public GameObject plane;
	public Vector3 AiPlayerHitPoint;
	public Vector3 Last_Position=Vector3.zero;
	public float speed=0;
	public SpringJoint springJoint;
	public float spring=1500;
	public float damper=3;
	public float distance=0.2f;
	Vector3 desiredPaddle;
	bool hasDesiredPaddle;
	// Use this for initialization.
	void Start()
	{
		this.InitialPosition = new Vector3 (0f, 0f, -4f);
		this.transform.position = InitialPosition;
		this.Last_Position = InitialPosition;
		// new spring joint
		if (springJoint != null)
		{
			springJoint.spring = spring;
			springJoint.damper = damper;
			springJoint.maxDistance = distance;
			if (hit.rigidbody != null)
				springJoint.connectedBody = hit.rigidbody;
		}
        // ignoring collision with Walls and Players else it bounces while we touch the wall
        Physics.IgnoreLayerCollision(8, 9);
	}
	// Update is called once per frame
	void Update () {
		if (AuthoritativeMatch.BottomSlotIsRemote || PlayShell.IsMenuOpen)
			return;
		if (Camera.main == null)
			return;
		Vector2 screen;
		bool held;
		if (!PointerInput.TryGet(out screen, out held) || !held)
			return;
		Ray ray = Camera.main.ScreenPointToRay(screen);
        if (Physics.Raycast(ray,out hit))
        {
            Vector3 pointerWorld = new Vector3(hit.point.x, 0f, hit.point.z);
			float x = pointerWorld.x;
			float z = pointerWorld.z;
			TableRules.ClampPaddle(0, ref x, ref z);
			desiredPaddle = new Vector3(x, 0f, z);
			hasDesiredPaddle = true;
        }
	}
	
	// for physics update!

	void FixedUpdate()
	{
		if (AuthoritativeMatch.BottomSlotIsRemote)
			return;
		Rigidbody body = GetComponent<Rigidbody>();
		if (body != null && (IsPuckHit == true || body.linearVelocity != Vector3.zero)) 
		{
			body.linearVelocity = Vector3.zero;
			IsPuckHit=false;
		}
		if (hasDesiredPaddle)
		{
			Transform driven = springJoint != null ? springJoint.transform : transform;
			float nextX;
			float nextZ;
			TableRules.StepTowards(driven.position.x, driven.position.z, desiredPaddle.x, desiredPaddle.z, Time.fixedDeltaTime, out nextX, out nextZ);
			Vector3 position = driven.position;
			position.x = nextX;
			position.z = nextZ;
			if (driven == transform && body != null)
			{
				body.MovePosition(position);
				SampleMotionAt(position);
			}
			else
			{
				driven.position = position;
				SampleMotion();
			}
			if (AuthoritativeMatch.Instance != null)
				AuthoritativeMatch.Instance.SubmitLocalPaddle(nextX, nextZ);
			return;
		}
		SampleMotion();
	}
	
	// to Add force to puck and giving more momentum for the puddle to simulate close to real life situation..
	void OnCollisionEnter(Collision col)
	{
		if (col.collider.tag == "Puck") {
			if(IsPuckHit==false)
			{
				IsPuckHit=true;
			}
			//if (col.collider.tag == "Plane"||col.collider.tag=="Board")
				
			//col.collider.GetComponent<Rigidbody>().velocity = col.relativeVelocity / 1.1f;
		}
	}
	public void Reset()
	{
		// have to change this form of code to reflect AIplayer too
		this.transform.position = InitialPosition;
		this.Last_Position = InitialPosition;
		PlanarVelocity = Vector3.zero;
		speed = 0f;
		Rigidbody body = GetComponent<Rigidbody>();
		if (body != null)
			body.linearVelocity = Vector3.zero;
	}
	public Vector3 HumanPlayer
	{
		get
		{
			return GameObject.FindGameObjectWithTag("Player").transform.position;
		}
	}

	public Vector3 PlanarVelocity { get; private set; }

	public float Speed
	{
		get
		{
			return speed;
		}
		set
		{
			speed =value;
		}
	}

	protected void SampleMotion()
	{
		SampleMotionAt(transform.position);
	}

	public void SampleMotionAt(Vector3 currentPosition)
	{
		float step = Time.fixedDeltaTime > 0f ? Time.fixedDeltaTime : Time.deltaTime;
		if (step <= 0f)
		{
			PlanarVelocity = Vector3.zero;
			speed = 0f;
			Last_Position = currentPosition;
			return;
		}
		PlanarVelocity = (currentPosition - Last_Position) / step;
		PlanarVelocity.y = 0f;
		speed = PlanarVelocity.magnitude;
		Last_Position = currentPosition;
	}
}




