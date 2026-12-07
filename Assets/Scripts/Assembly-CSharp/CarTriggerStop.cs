using UnityEngine;

public class CarTriggerStop : MonoBehaviour
{
	private GameObject car;

	private Animator animator;

	[SerializeField]
	private float smooth;

	private bool triggered;

	private void Start()
	{
		car = base.transform.parent.gameObject;
		animator = car.GetComponent<Animator>();
	}

	private void OnTriggerEnter(Collider hit)
	{
		if (hit.name == "Player" || hit.name == "LJ")
		{
			triggered = true;
		}
	}

	private void Update()
	{
		if (triggered)
		{
			animator.speed = Mathf.Lerp(animator.speed, 0f, smooth);
		}
	}
}
