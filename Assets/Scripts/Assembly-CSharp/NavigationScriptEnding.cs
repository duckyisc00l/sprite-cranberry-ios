using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class NavigationScriptEnding : MonoBehaviour
{
	public GameObject player;

	[SerializeField]
	private Transform viewModel;

	private GuidePlayer guide;

	[SerializeField]
	private GameObject playerHolder;

	private float dist;

	private float hurt;

	[Header("AI")]
	public bool sneak;

	public List<AudioClip> sounds = new List<AudioClip>();

	private NavMeshAgent agent;

	private AudioSource audioSrc;

	private SkinnedMeshRenderer skinnedMesh;

	private SpriteCranberry[] spriteScripts;

	public float health = -2f;

	[SerializeField]
	private Transform behindPoint;

	[SerializeField]
	private List<Transform> goToPoints = new List<Transform>();

	[SerializeField]
	private GameObject gameMenu;

	public bool updateSpeed = true;

	[Header("ANIMATION")]
	[SerializeField]
	private float smooth;

	private Animator animator;

	private bool moving;

	private float blendTo;

	private int diedAt;

	private bool diedGun;

	private bool delayLoopAttack;

	private bool triggeredAttackExit;

	public int cratesDestroyed;

	private Vector3 startRot;

	private bool triggeredBehind1;

	private bool triggeredBehind2;

	private bool triggeredSprint;

	private bool goBehindStun;

	private bool goBehindStunDeb;

	private bool lookPlayer;

	private float turnSpeed;

	private float newTurnSpeed = 0.1f;

	[SerializeField]
	private ApplicationExtras appExtras;

	[Header("VIEW RENEW")]
	public float radius;

	public float viewAngle;

	public bool inView;

	[SerializeField]
	private LayerMask inWayMask;

	[SerializeField]
	private LayerMask targetMask;

	[SerializeField]
	private LayerMask ignoreRaycastLayer;

	private IEnumerator DoASound(AudioClip audioClip)
	{
		while (audioSrc.isPlaying)
		{
			yield return null;
		}
		audioSrc.clip = audioClip;
		audioSrc.Play();
	}

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		audioSrc = GetComponent<AudioSource>();
		skinnedMesh = base.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>();
		skinnedMesh.enabled = false;
		spriteScripts = GetComponents<SpriteCranberry>();
		animator = GetComponent<Animator>();
		guide = player.GetComponent<GuidePlayer>();
		diedGun = PlayerPrefs.GetInt("diedGun", 0) == 1;
		if (diedGun)
		{
			viewModel.GetChild(0).gameObject.SetActive(value: false);
			viewModel.GetChild(1).gameObject.SetActive(value: true);
		}
		diedAt = PlayerPrefs.GetInt("diedAt", -1);
		if (diedAt < 0)
		{
			StartCoroutine(HealthIntroTask());
			player.GetComponent<Health>().hurt = 1.75f;
		}
		else if (diedAt == 0)
		{
			StartCoroutine(FindLJ(0));
			player.GetComponent<Health>().hurt = 0f;
		}
		else if (diedAt == 1)
		{
			StartCoroutine(FindLJ(1));
			player.GetComponent<Health>().hurt = 0f;
		}
		else if (diedAt == 2)
		{
			StartCoroutine(FindLJ(2));
			player.GetComponent<Health>().hurt = 0f;
		}
		StartCoroutine(GoBehind());
		StartCoroutine(SetBehindPoint());
	}

	private IEnumerator HealthIntroTask()
	{
		sneak = false;
		yield return new WaitForSeconds(3f);
		guide.AssignNew("FILL YOUR HEALTH", 1);
		guide.AssignNew("DESTROYING CRATES REWARDS YOU HEALTH", 0);
		while (!(hurt <= -1.9f))
		{
			yield return null;
		}
		StartCoroutine(FindLJ(0));
	}

	private IEnumerator FindLJ(int part)
	{
		PlayerPrefs.SetInt("diedAt", part);
		sneak = false;
		guide.AssignNew("FIND LEBRON JAMES", 1);
		float elapsedTime = 0f;
		int waitTime = Random.Range(7, 12);
		while (elapsedTime < (float)waitTime)
		{
			yield return null;
			if (player.GetComponent<Freeroam>().moving)
			{
				elapsedTime += Time.deltaTime;
			}
		}
		agent.Warp(goToPoints[Random.Range(0, goToPoints.Count)].position);
		skinnedMesh.enabled = true;
		delayLoopAttack = true;
		switch (part)
		{
		case 0:
			StartCoroutine(AttackPlayer(-0.25f, 0, 0.625f));
			break;
		case 1:
			StartCoroutine(AttackPlayer(0.75f, 1, 0.35f));
			break;
		default:
			StartCoroutine(AttackPlayer(-2f, 2, 0.25f));
			break;
		}
	}

	private IEnumerator LoopAttack(int itemType, float timeout, int mode)
	{
		if (hurt >= 2f)
		{
			yield break;
		}
		if (delayLoopAttack)
		{
			delayLoopAttack = false;
			yield return new WaitForSeconds(1.25f);
		}
		yield return new WaitForSeconds(Random.Range(1, 3) / 4);
		spriteScripts[itemType].ThrowSprite();
		yield return new WaitForSeconds(timeout);
		while (!triggeredAttackExit && updateSpeed)
		{
			sneak = false;
			yield return null;
			yield return new WaitForSeconds(Random.Range(1, 3) / 4);
			if (mode <= 1)
			{
				spriteScripts[itemType].ThrowSprite();
			}
			else if (Random.Range(0, 3) == 0)
			{
				spriteScripts[0].ThrowSprite();
			}
			else
			{
				spriteScripts[1].ThrowSprite();
			}
			yield return new WaitForSeconds(timeout);
		}
	}

	private IEnumerator AttackPlayer(float runAt, int mode, float timeout)
	{
		sneak = false;
		if (mode <= 1)
		{
			health = -1.8f;
		}
		else
		{
			health = -2f;
		}
		ReactEnding.sprint = false;
		triggeredAttackExit = false;
		guide.AssignNew("DEFEAT LEBRON JAMES", 1);
		int itemType = 1;
		StartCoroutine(LoopAttack(itemType, timeout, mode));
		while (true)
		{
			yield return null;
			agent.destination = player.transform.position;
			dist = (base.transform.position - player.transform.position).magnitude;
			if ((dist < 5f && inView) || dist < 1.5f)
			{
				agent.isStopped = true;
				lookPlayer = true;
			}
			else
			{
				agent.isStopped = false;
				lookPlayer = true;
			}
			if (dist < 10f)
			{
				ReactEnding.sprint = false;
			}
			else
			{
				ReactEnding.sprint = true;
			}
			if (mode >= 1)
			{
				newTurnSpeed = ((health > 0f) ? 1f : 0.1f);
				if (mode != 2 && health > runAt - 0.025f)
				{
				}
			}
			if (health >= runAt && mode <= 1)
			{
				agent.isStopped = false;
				ReactEnding.sprint = true;
				if (!triggeredAttackExit)
				{
					lookPlayer = false;
					triggeredAttackExit = true;
					guide.AssignNew("", 1);
					guide.AssignNew("HE RAN AWAY!", 0);
					Vector3 goTo = -base.transform.forward * 75f;
					agent.destination = goTo;
					do
					{
						yield return null;
					}
					while (!((base.transform.position - goTo).magnitude < 5f));
					skinnedMesh.enabled = false;
					break;
				}
			}
			if (health >= 2f)
			{
				StartCoroutine(RunEnding());
				break;
			}
		}
		switch (mode)
		{
		case 0:
			StartCoroutine(DestroyCratesTask(120f, 35));
			break;
		case 1:
			StartCoroutine(DestroyCratesTaskNoTimer(35, dontNext: false));
			break;
		}
	}

	private IEnumerator RunEnding()
	{
		lookPlayer = false;
		updateSpeed = false;
		agent.speed = 0f;
		animator.SetTrigger("Fall");
		guide.AssignNew("", 1);
		guide.AssignNew("YOU DID IT!", 0);
		yield return new WaitForSeconds(7.5f);
		guide.AssignNew("EVEN THOUGH CHRISTMAS IS RUINED FOR YOU, AT LEAST YOU'RE ALIVE", 1);
		yield return new WaitForSeconds(15f);
		SceneManager.LoadScene(0);
	}

	private IEnumerator DestroyCratesTask(float waitTime, int crates)
	{
		sneak = true;
		cratesDestroyed = 0;
		yield return new WaitForSeconds(2.5f);
		guide.AssignNew("DESTROY SPRITE CRANBERRY SUPPLIZE QUICKLY", 1);
		yield return new WaitForSeconds(0.5f);
		float elaspedTime = 0f;
		StartCoroutine(Updates());
		while (elaspedTime < waitTime)
		{
			yield return null;
			elaspedTime++;
			guide.AssignNew("CRATES DESTROYED [" + cratesDestroyed + "/" + crates + "] " + ((float)(int)waitTime - elaspedTime), 0);
			if (cratesDestroyed >= crates)
			{
				break;
			}
			yield return new WaitForSeconds(1f);
		}
		if (cratesDestroyed >= crates)
		{
			viewModel.GetChild(0).gameObject.SetActive(value: false);
			viewModel.GetChild(1).gameObject.SetActive(value: true);
			guide.AssignNew("REWARD!", 0);
			StartCoroutine(DestroyCratesTaskNoTimer(10, dontNext: true));
		}
		else
		{
			guide.AssignNew("FAILED", 0);
			StartCoroutine(FindLJ(1));
		}
		guide.AssignNew("", -1);
		IEnumerator Updates()
		{
			while (elaspedTime < waitTime)
			{
				yield return null;
				if (cratesDestroyed >= crates)
				{
					break;
				}
				guide.AssignNew("CRATES DESTROYED [" + cratesDestroyed + "/" + crates + "] " + ((float)(int)waitTime - elaspedTime), -1);
				if (elaspedTime > waitTime * 0.75f)
				{
					yield return new WaitForSeconds(0.75f - (waitTime * 0.75f - elaspedTime / 10f));
					GameObject gameObject = player.GetComponent<GuidePlayer>().hintLable.gameObject;
					gameObject.GetComponent<TextMeshProUGUI>().enabled = !gameObject.GetComponent<TextMeshProUGUI>().enabled;
				}
			}
			player.GetComponent<GuidePlayer>().hintLable.GetComponent<TextMeshProUGUI>().enabled = true;
		}
	}

	private IEnumerator DestroyCratesTaskNoTimer(int crates, bool dontNext)
	{
		sneak = true;
		cratesDestroyed = 0;
		yield return new WaitForSeconds(2.5f);
		guide.AssignNew("DESTROY SPRITE CRANBERRY SUPPLIZE", 1);
		guide.AssignNew("GREAT JOB", 0);
		yield return new WaitForSeconds(0.5f);
		while (true)
		{
			yield return null;
			if (cratesDestroyed >= crates)
			{
				break;
			}
			guide.AssignNew("CRATES DESTROYED [" + cratesDestroyed + "/" + crates + "]", -1);
		}
		guide.AssignNew("", -1);
		if (dontNext)
		{
			StartCoroutine(FindLJ(1));
		}
		else
		{
			StartCoroutine(FindLJ(2));
		}
	}

	private IEnumerator GoBehind()
	{
		while (!sneak || !player.GetComponent<Freeroam>().moving || goBehindStun)
		{
			yield return null;
		}
		float elapsedTime = 0f;
		ReactEnding.sprint = false;
		triggeredBehind1 = false;
		triggeredBehind2 = false;
		triggeredSprint = false;
		skinnedMesh.enabled = false;
		lookPlayer = false;
		float waitTime = Random.Range(5, 11);
		while (true)
		{
			yield return null;
			if (player.GetComponent<Freeroam>().move.y < 0f)
			{
				ReactEnding.sprint = true;
			}
			elapsedTime += Time.deltaTime;
			behindPoint.parent.rotation = Quaternion.Euler(startRot);
			Vector3 normalized = (player.transform.position - behindPoint.position).normalized;
			bool flag = Vector3.Dot(player.transform.forward, normalized) < 0f;
			if (elapsedTime >= waitTime && !triggeredBehind2)
			{
				if (!triggeredBehind1)
				{
					triggeredBehind1 = true;
					skinnedMesh.enabled = true;
					agent.Warp(behindPoint.position);
				}
				agent.destination = behindPoint.parent.GetChild(1).position;
			}
			if (elapsedTime >= waitTime * 1.25f)
			{
				if (!triggeredBehind2 && Random.Range(0, 3) == 1)
				{
					if (Random.Range(0, 2) == 1)
					{
						StartCoroutine(spriteScripts[Random.Range(0, 2)].ThrowSpriteCombo());
					}
					else
					{
						spriteScripts[Random.Range(0, 2)].ThrowSprite();
					}
				}
				triggeredBehind2 = true;
				agent.destination = behindPoint.position;
			}
			if (flag)
			{
				if (elapsedTime >= waitTime && !triggeredSprint)
				{
					triggeredSprint = true;
					ReactEnding.sprint = true;
					Vector3 goTo = -base.transform.forward * 75f;
					agent.destination = goTo;
					if (Random.Range(0, 2) == 1)
					{
						StartCoroutine(DoASound(sounds[Random.Range(1, 3)]));
					}
					else
					{
						StartCoroutine(DoASound(sounds[4]));
					}
					do
					{
						yield return null;
					}
					while (!((base.transform.position - goTo).magnitude < 5f));
					skinnedMesh.enabled = false;
				}
				break;
			}
			if (flag || !(elapsedTime >= waitTime * 1.55f))
			{
				continue;
			}
			player.GetComponent<Health>().DoTakeDamage(1f);
			StartCoroutine(spriteScripts[0].ThrowSpriteCombo());
			StartCoroutine(DoASound(sounds[Random.Range(3, 5)]));
			if (!triggeredSprint)
			{
				triggeredSprint = true;
				ReactEnding.sprint = false;
				Vector3 goTo = -base.transform.forward * 75f;
				agent.destination = goTo;
				updateSpeed = false;
				agent.speed = 0f;
				yield return new WaitForSeconds(0.5f);
				updateSpeed = true;
				yield return new WaitForSeconds(2f);
				ReactEnding.sprint = true;
				do
				{
					yield return null;
				}
				while (!((base.transform.position - goTo).magnitude < 5f));
				skinnedMesh.enabled = false;
			}
			break;
		}
		StartCoroutine(GoBehind());
	}

	private IEnumerator SetBehindPoint()
	{
		yield return new WaitForSeconds(1.25f);
		behindPoint.parent.localRotation = Quaternion.identity;
		startRot = behindPoint.parent.rotation.eulerAngles;
		StartCoroutine(SetBehindPoint());
	}

	public IEnumerator DoGoBehindStun()
	{
		if (!goBehindStunDeb && !skinnedMesh)
		{
			goBehindStunDeb = true;
			goBehindStun = true;
			yield return new WaitForSeconds(Random.Range(10, 16));
			goBehindStunDeb = false;
			goBehindStun = false;
			StartCoroutine(DoASound(sounds[Random.Range(1, 4)]));
		}
	}

	private void Update()
	{
		if (TInput.GetKeyDown(KeyCode.F) && appExtras.dontMenu)
		{
			skinnedMesh.enabled = true;
			PlayerPrefs.SetInt("diedGun", 0);
			PlayerPrefs.SetInt("diedAt", -1);
		}
		Vector3 vector = base.transform.position - player.transform.position;
		vector.y = 0f;
		turnSpeed = Mathf.Lerp(turnSpeed, newTurnSpeed, 0.1f);
		if (lookPlayer)
		{
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Quaternion.LookRotation(-vector), turnSpeed);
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
		hurt = player.GetComponent<Health>().hurt;
		if (hurt >= 2f)
		{
			if (viewModel.GetChild(1).gameObject.activeSelf)
			{
				PlayerPrefs.SetInt("diedGun", 1);
			}
			else
			{
				PlayerPrefs.SetInt("diedGun", 0);
			}
		}
		animator.SetFloat("Blend", blendTo);
		if (moving)
		{
			if (!ReactEnding.sprint)
			{
				blendTo = Mathf.Lerp(blendTo, 2f / 3f, smooth);
				animator.Play("FootstepSprint", 2);
				if (updateSpeed)
				{
					agent.speed = ReactEnding.runSpeed;
				}
			}
			else
			{
				blendTo = Mathf.Lerp(blendTo, 1f, smooth);
				animator.Play("FootstepSprint", 2);
				if (updateSpeed)
				{
					agent.speed = ReactEnding.sprintSpeed;
				}
			}
		}
		else
		{
			blendTo = Mathf.Lerp(blendTo, 0f, smooth);
			animator.Play("Empty", 2);
			if (updateSpeed)
			{
				agent.speed = 0.1f;
			}
		}
	}

	private void Awake()
	{
		ReactEnding.sprint = false;
	}
}
