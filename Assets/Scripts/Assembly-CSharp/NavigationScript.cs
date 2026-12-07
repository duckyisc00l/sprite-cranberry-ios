using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class NavigationScript : MonoBehaviour
{
	private bool soundAtDoorDeb;

	private bool labelTriggeredDoor;

	public bool timerBreakIn;

	private bool timerPlayerStarted;

	public bool openedDoor;

	private bool deathDoRoamDeb;

	public bool beganRoaming;

	private Transform roamPoint;

	private Transform lastRoamPoint;

	private float roamPointDist;

	private bool ignoreChase;

	public bool chaseForever;

	private float hurt;

	private bool attackDeb;

	private float distHouse;

	private bool fallDeb;

	public bool fallPlaying;

	public GameObject player;

	[SerializeField]
	private GameObject playerHolder;

	private float dist;

	[Header("AI")]
	public List<AudioClip> sounds = new List<AudioClip>();

	private bool waitFirstTrigger;

	private NavMeshAgent agent;

	private AudioSource audioSrc;

	[SerializeField]
	private GameObject doorAITrigger;

	[SerializeField]
	private GameObject houseMain;

	[SerializeField]
	private GameObject items;

	[SerializeField]
	private GameObject keepFloor1;

	[SerializeField]
	private GameObject keepFloor2;

	private bool playerTopFloor;

	private bool removeLJ;

	[SerializeField]
	private GameObject wall;

	[SerializeField]
	private GameObject storeMain;

	private bool triggeredEnd;

	[SerializeField]
	private GameObject endTrigger;

	[SerializeField]
	private GameObject gameMenu;

	[Header("ALARM CLOCK")]
	public GameObject alarmClock;

	public bool getAlarm;

	[SerializeField]
	private GameObject handAlarm;

	[SerializeField]
	private GameObject handSprite;

	[Header("MODE")]
	[SerializeField]
	private GameObject modeLable;

	private int modeIndex;

	private bool forestUnlocked;

	private float distClock;

	private bool alarmDeb;

	private GameObject trigger;

	private AudioSource triggerAudioSrc;

	[SerializeField]
	private AudioClip ambience;

	[SerializeField]
	private List<Transform> roamingPoints = new List<Transform>();

	public bool updateSpeed = true;

	[SerializeField]
	private GameObject doorPoint;

	public bool chase;

	[Header("ANIMATION")]
	[SerializeField]
	private float smooth;

	private Animator animator;

	public bool moving;

	private float blendTo;

	private bool usingGamepad;

	[SerializeField]
	private ApplicationExtras appExtras;

	public bool scissorsDeath;

	[Header("VIEW RENEW")]
	public float radius;

	public float viewAngle;

	[Range(0f, 360f)]
	public bool inView;

	[SerializeField]
	private LayerMask inWayMask;

	[SerializeField]
	private LayerMask targetMask;

	[SerializeField]
	private LayerMask ignoreRaycastLayer;

	private void DoASound(AudioSource audioSrc, List<AudioClip> sounds, int i, float volume)
	{
		audioSrc.volume = volume;
		audioSrc.clip = sounds[i];
		audioSrc.Play();
	}

	private IEnumerator DoASoundAtDoor()
	{
		if (soundAtDoorDeb)
		{
			yield break;
		}
		soundAtDoorDeb = true;
		yield return new WaitForSeconds(2.5f);
		if (beganRoaming)
		{
			yield break;
		}
		DoASound(audioSrc, sounds, 0, 1f);
		yield return new WaitForSeconds(2.5f);
		if (!beganRoaming)
		{
			DoASound(audioSrc, sounds, Random.Range(1, 3), 5f);
			soundAtDoorDeb = false;
			if (!labelTriggeredDoor)
			{
				labelTriggeredDoor = true;
				player.GetComponent<GuidePlayer>().AssignNew("IT'S LATE, SOMEONES AT THE DOOR", 1);
			}
		}
	}

	private IEnumerator TimerPlayer()
	{
		if (waitFirstTrigger)
		{
			yield break;
		}
		yield return new WaitForSeconds(2.5f);
		if (!timerPlayerStarted)
		{
			timerPlayerStarted = true;
			while (playerTopFloor)
			{
				yield return null;
			}
			yield return new WaitForSeconds(Random.Range(15, 20));
			if (!beganRoaming)
			{
				timerBreakIn = true;
			}
		}
	}

	private IEnumerator DoKnockDoor(Vector3 point)
	{
		agent.destination = point;
		while (true)
		{
			if (openedDoor)
			{
				yield break;
			}
			if (!moving)
			{
				if ((trigger.GetComponent<PublicTrigger>().hit != null && trigger.GetComponent<PublicTrigger>().hit.name == "Player") || timerBreakIn)
				{
					break;
				}
				StartCoroutine(DoASoundAtDoor());
				StartCoroutine(TimerPlayer());
			}
			yield return null;
		}
		PlayerPrefs.SetInt("waitFirst", 0);
		DoASound(audioSrc, sounds, 4, 5f);
		triggerAudioSrc.Play();
		yield return new WaitForSeconds(1.45f);
		doorAITrigger.GetComponent<DoorAITrigger>().DestroyDoor();
		player.GetComponent<GuidePlayer>().lableTriggered1 = true;
		if (dist < 10f)
		{
			playerHolder.GetComponent<ShakeAbove>().DoShakeCamera();
		}
		StartCoroutine(DoRoamAround());
		items.GetComponent<ShowSoda>().ShowAll(enable: true);
		while (triggerAudioSrc.isPlaying)
		{
			yield return null;
		}
		triggerAudioSrc.clip = ambience;
		triggerAudioSrc.loop = true;
		triggerAudioSrc.Play();
	}

	public IEnumerator DoRoamAround()
	{
		React.nextPoint = true;
		int count = roamingPoints.Count;
		if (!beganRoaming)
		{
			beganRoaming = true;
			player.GetComponent<GuidePlayer>().AssignNew("OH NO, SEARCH FOR SOME FANTAS", 1);
			player.GetComponent<GuidePlayer>().AssignNew("AVOID BEING SEEN", 0);
		}
		while ((!inView && !chase && !chaseForever) || ignoreChase)
		{
			if (getAlarm)
			{
				StartCoroutine(GetAlarm());
				break;
			}
			if (React.nextPoint && updateSpeed)
			{
				roamPoint = roamingPoints[Random.Range(0, count)];
				if (lastRoamPoint != roamPoint)
				{
					agent.destination = roamPoint.position;
				}
				React.nextPoint = false;
			}
			lastRoamPoint = roamPoint;
			if (roamPoint == null)
			{
				React.nextPoint = true;
			}
			else
			{
				roamPointDist = (roamPoint.position - base.transform.position).magnitude;
				if (!moving && roamPointDist < 2.25f && !React.nextPoint)
				{
					React.nextPoint = true;
				}
			}
			yield return null;
		}
		if (!getAlarm)
		{
			StartCoroutine(DoChase());
		}
	}

	private IEnumerator DoChase()
	{
		chase = true;
		DoASound(audioSrc, sounds, 3, 5f);
		while ((inView || chase || chaseForever) && !ignoreChase && !deathDoRoamDeb)
		{
			React.sprint = true;
			agent.destination = player.transform.position;
			yield return null;
		}
	}

	private IEnumerator DoAttack()
	{
		float lastSpeed = agent.speed;
		if (attackDeb || !chase || !updateSpeed || deathDoRoamDeb || fallDeb)
		{
			yield break;
		}
		if (!(hurt >= 1f))
		{
			DoASound(audioSrc, sounds, 3, 5f);
		}
		attackDeb = true;
		updateSpeed = false;
		agent.speed = 0f;
		animator.SetTrigger("Attack");
		yield return new WaitForSeconds(0.45f);
		if (!fallDeb)
		{
			player.GetComponent<Health>().DoTakeDamage(1f);
			yield return new WaitForSeconds(0.75f);
			if (!fallDeb)
			{
				updateSpeed = true;
				agent.speed = lastSpeed;
				attackDeb = false;
			}
		}
	}

	public IEnumerator DoFall()
	{
		if (!fallDeb)
		{
			attackDeb = false;
			if (!chase)
			{
				chase = true;
			}
			else if (!(distHouse > 25f))
			{
				StopChase();
			}
			DoASound(audioSrc, sounds, 5, 5f);
			fallDeb = true;
			fallPlaying = true;
			animator.SetTrigger("Fall");
			updateSpeed = false;
			agent.speed = 0f;
			while (fallPlaying)
			{
				yield return null;
			}
			updateSpeed = true;
			ignoreChase = false;
			fallDeb = false;
		}
	}

	public IEnumerator DoSlow()
	{
		if (updateSpeed)
		{
			if (!chase)
			{
				chase = true;
			}
			player.GetComponent<GuidePlayer>().AssignNew((!usingGamepad) ? "<i>[ RMB ]</i> SHAKE THE SODA!!" : "<i>[ LT ]</i> SHAKE THE SODA!!", 0);
			updateSpeed = false;
			agent.speed = React.walkSpeed / 2f;
			yield return new WaitForSeconds(0.75f);
			updateSpeed = true;
		}
	}

	private void StopChase()
	{
		ignoreChase = true;
		chase = false;
		StartCoroutine(DoRoamAround());
		if (modeIndex < 2)
		{
			React.sprint = false;
		}
	}

	public void SetFallBool()
	{
		fallPlaying = false;
		if (React.sprint)
		{
			agent.speed = React.runSpeed;
		}
		else
		{
			agent.speed = React.walkSpeed;
		}
	}

	private IEnumerator GetAlarm()
	{
		if (alarmDeb || chaseForever || inView || chase)
		{
			yield break;
		}
		alarmDeb = true;
		alarmClock.SetActive(value: true);
		agent.destination = alarmClock.transform.position;
		while (moving || !(distClock < 2.25f))
		{
			if ((inView || chase || chaseForever) && !ignoreChase)
			{
				StartCoroutine(DoChase());
				alarmClock.SetActive(value: true);
				getAlarm = false;
				yield return new WaitForSeconds(5f);
				handAlarm.SetActive(value: false);
				handSprite.SetActive(value: true);
				alarmDeb = false;
				break;
			}
			yield return null;
		}
		float elapsedTime = 0f;
		float waitTime = Random.Range(8, 13);
		if (modeIndex == 2)
		{
			waitTime *= 1.7f;
		}
		while (elapsedTime < waitTime)
		{
			elapsedTime += Time.deltaTime;
			if ((inView || chase || chaseForever) && !ignoreChase)
			{
				StartCoroutine(DoChase());
				alarmClock.SetActive(value: true);
				getAlarm = false;
				yield return new WaitForSeconds(5f);
				handAlarm.SetActive(value: false);
				handSprite.SetActive(value: true);
				alarmDeb = false;
				break;
			}
			yield return null;
		}
		if (!chase && !chaseForever)
		{
			alarmClock.GetComponent<Alarm>().Move();
			alarmClock.GetComponent<Alarm>().Stop();
			alarmClock.SetActive(value: false);
			handAlarm.SetActive(value: true);
			handSprite.SetActive(value: false);
			agent.destination = alarmClock.transform.position;
		}
		yield return new WaitForSeconds(0.15f);
		while (moving || !(distClock < 2.25f))
		{
			if ((inView || chase || chaseForever) && !ignoreChase)
			{
				StartCoroutine(DoChase());
				alarmClock.SetActive(value: true);
				getAlarm = false;
				yield return new WaitForSeconds(5f);
				handAlarm.SetActive(value: false);
				handSprite.SetActive(value: true);
				getAlarm = false;
				alarmDeb = false;
				break;
			}
			yield return null;
		}
		getAlarm = false;
		alarmClock.SetActive(value: true);
		handAlarm.SetActive(value: false);
		handSprite.SetActive(value: true);
		if (!chase && !chaseForever)
		{
			StopChase();
			ignoreChase = false;
		}
		alarmDeb = false;
	}

	private IEnumerator DoRemoveLJ()
	{
		wall.SetActive(value: true);
		player.GetComponent<GuidePlayer>().AssignNew("YOU GOT AWAY?", 1);
		yield return new WaitForSeconds(10f);
		ignoreChase = true;
		updateSpeed = false;
		agent.speed = 0f;
		base.transform.Find("Body").GetComponent<SkinnedMeshRenderer>().enabled = false;
	}

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		audioSrc = GetComponent<AudioSource>();
		trigger = base.transform.parent.Find("Trigger").gameObject;
		triggerAudioSrc = trigger.GetComponent<AudioSource>();
		waitFirstTrigger = PlayerPrefs.GetInt("waitFirst", 1) == 1;
		usingGamepad = PlayerPrefs.GetInt("usingGamepad", 0) == 1;
		StartCoroutine(DoKnockDoor(doorPoint.transform.position));
		items.GetComponent<ShowSoda>().ShowAll(enable: false);
		animator = GetComponent<Animator>();
		forestUnlocked = PlayerPrefs.GetInt("forestUnlocked", 0) == 1;
		modeIndex = PlayerPrefs.GetInt("modeIndex", 1);
		if (modeIndex == 0)
		{
			modeLable.GetComponent<TextMeshProUGUI>().text = "EASY";
			player.GetComponent<Health>().hurt--;
			animator.SetFloat("Movement Speed", 0.75f);
			React.walkSpeed = 1.6f;
			React.runSpeed = 6.375f;
			React.sprintSpeed = 7.21875f;
			animator.SetFloat("Fall Speed", 1f);
		}
		else if (modeIndex == 1)
		{
			modeLable.GetComponent<TextMeshProUGUI>().text = "MEDIUM";
			animator.SetFloat("Movement Speed", 1f);
			React.walkSpeed = 2.125f;
			React.runSpeed = 8.5f;
			animator.SetFloat("Fall Speed", 1.225f);
		}
		else if (modeIndex == 2)
		{
			modeLable.GetComponent<TextMeshProUGUI>().text = "HARD";
			animator.SetFloat("Fall Speed", 1.5f);
			React.sprint = true;
		}
	}

	private void Update()
	{
		if (TInput.GetKeyDown(KeyCode.F) && appExtras.dontMenu)
		{
			PlayerPrefs.SetInt("waitFor", 1);
		}
		Collider[] array = Physics.OverlapSphere(agent.transform.position, radius, targetMask);
		if (array.Length != 0)
		{
			Transform transform = array[0].transform;
			Vector3 normalized = (transform.position - agent.transform.position).normalized;
			if (Vector3.Angle(base.transform.forward, normalized) < viewAngle / 2f)
			{
				float magnitude = (transform.position - agent.transform.position).magnitude;
				if (!Physics.Raycast(agent.transform.position, normalized, magnitude, inWayMask))
				{
					inView = true;
				}
				else
				{
					inView = false;
				}
			}
			else
			{
				inView = false;
			}
		}
		else if (inView)
		{
			inView = false;
		}
		moving = agent.velocity.magnitude > 0f;
		dist = (player.transform.position - agent.transform.position).magnitude;
		distClock = (alarmClock.transform.position - agent.transform.position).magnitude;
		playerTopFloor = keepFloor1.GetComponent<PublicTriggerPlayer>().player || keepFloor2.GetComponent<PublicTriggerPlayer>().player;
		hurt = player.GetComponent<Health>().hurt;
		if (dist < 2.5f)
		{
			StartCoroutine(DoAttack());
		}
		if (hurt >= 2f && !deathDoRoamDeb && !scissorsDeath)
		{
			deathDoRoamDeb = true;
			player.layer = ignoreRaycastLayer;
			ignoreChase = true;
			getAlarm = false;
			chase = false;
			StartCoroutine(DoRoamAround());
		}
		if ((player.transform.position - storeMain.transform.position).magnitude < 30f && !removeLJ)
		{
			removeLJ = true;
			deathDoRoamDeb = true;
			ignoreChase = true;
			chase = false;
			agent.destination = doorPoint.transform.position;
			StartCoroutine(DoRemoveLJ());
		}
		if (!triggeredEnd && endTrigger.GetComponent<PublicTriggerPlayer>().player)
		{
			triggeredEnd = true;
			StartCoroutine(gameMenu.GetComponent<Menu>().DoEnd());
			if (modeIndex > 1)
			{
				PlayerPrefs.SetInt("forestUnlocked", 1);
			}
		}
		animator.SetFloat("Blend", blendTo);
		if (moving)
		{
			if (React.sprint)
			{
				distHouse = (agent.transform.position - houseMain.transform.position).magnitude;
				if (distHouse > 25f)
				{
					chaseForever = true;
					blendTo = Mathf.Lerp(blendTo, 1f, smooth);
					animator.Play("FootstepSprint", 2);
					if (updateSpeed)
					{
						agent.speed = React.sprintSpeed;
					}
				}
				else
				{
					blendTo = Mathf.Lerp(blendTo, 2f / 3f, smooth);
					animator.Play("FootstepSprint", 2);
					if (updateSpeed)
					{
						agent.speed = React.runSpeed;
					}
				}
			}
			else
			{
				blendTo = Mathf.Lerp(blendTo, 0.3333333f, smooth);
				animator.Play("FootstepWalk", 2);
				if (updateSpeed)
				{
					agent.speed = React.walkSpeed;
				}
			}
		}
		else
		{
			blendTo = Mathf.Lerp(blendTo, 0f, smooth);
			animator.Play("Empty", 2);
		}
	}

	private void Awake()
	{
		React.sprint = false;
	}
}
