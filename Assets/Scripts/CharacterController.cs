using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lateralSmoothSpeed = 10f;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private TMP_Text scoreText;

    [Header("Magnet Settings")]
    [SerializeField] private float maxPullForwardDistance = 1.5f;
    [SerializeField] private float maxLateralOffset = 0.22f;
    [SerializeField] private float magnetPullSpeed = 4f;
    [SerializeField] private float minMagnetDuration = 15f;
    [SerializeField] private int magnetCheeseLimit = 6;

    [Header("Audio")]
    [SerializeField] private AudioSource effectSource, musicSource;
    [SerializeField] private AudioClip cheeseClip, deathClip, magnetClip;

    private float[] xPosition = { -0.722f, -0.364f, 0f };
    private int currentXpositionIndex = 0;
    private Vector3 targetPosition;

    public bool isAlive = true;
    private float score;
    private float magnetTimer = 0f;
    private int remainingMagnetCheese = 0;
    private readonly HashSet<GameObject> countedCheeseRoots = new HashSet<GameObject>();

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        float minDistance = Mathf.Abs(transform.position.x - xPosition[0]);
        currentXpositionIndex = 0;

        for (int i = 1; i < xPosition.Length; i++)
        {
            float dist = Mathf.Abs(transform.position.x - xPosition[i]);
            if (dist < minDistance)
            {
                minDistance = dist;
                currentXpositionIndex = i;
            }
        }

        targetPosition = new Vector3(xPosition[currentXpositionIndex], transform.position.y, transform.position.z);
        UpdateScoreUI();
    }

    void Update()
    {
        if (!isAlive) return;

        score += Time.deltaTime;
        UpdateScoreUI();

        if (Input.GetKeyDown(KeyCode.A) && currentXpositionIndex > 0)
        {
            currentXpositionIndex--;
            UpdateLateralPosition();
        }
        else if (Input.GetKeyDown(KeyCode.D) && currentXpositionIndex < 2)
        {
            currentXpositionIndex++;
            UpdateLateralPosition();
        }

        if (magnetTimer > 0f && remainingMagnetCheese > 0)
        {
            magnetTimer -= Time.deltaTime;
            PullNearbyCheese();

            if (magnetTimer <= 0f)
                ResetMagnet();
        }
        else if (magnetTimer > 0f || remainingMagnetCheese > 0)
        {
            ResetMagnet();
        }
    }

    public void ActivateMagnet(float duration)
    {
        float effectiveDuration = Mathf.Max(duration, minMagnetDuration);
        magnetTimer = Mathf.Max(magnetTimer, effectiveDuration);
        remainingMagnetCheese = magnetCheeseLimit;
        countedCheeseRoots.Clear();

        if (effectSource != null && magnetClip != null)
            effectSource.PlayOneShot(magnetClip);
    }

    private void ResetMagnet()
    {
        magnetTimer = 0f;
        remainingMagnetCheese = 0;
        countedCheeseRoots.Clear();
    }

    private void PullNearbyCheese()
    {
        if (magnetTimer <= 0f || remainingMagnetCheese <= 0) return;

        GameObject[] cheeses = GameObject.FindGameObjectsWithTag("Chees");
        Vector3 pullTarget = new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z);

        foreach (GameObject cheese in cheeses)
        {
            if (cheese == null) continue;

            Transform root = FindCheeseRoot(cheese.transform);
            float forwardDelta = root.position.z - transform.position.z;
            if (forwardDelta < -0.2f || forwardDelta > maxPullForwardDistance) continue;

            float lateralDelta = Mathf.Abs(root.position.x - transform.position.x);
            if (lateralDelta > maxLateralOffset) continue;

            Vector3 desiredPos = Vector3.MoveTowards(
                root.position,
                pullTarget,
                magnetPullSpeed * Time.deltaTime
            );
            root.position = new Vector3(desiredPos.x, root.position.y, desiredPos.z);
        }
    }

    private Transform FindCheeseRoot(Transform start)
    {
        Transform current = start;
        while (current != null && !current.name.StartsWith("Cheese Wedge"))
            current = current.parent;

        return current != null ? current : start;
    }

    public void AddScore(float amount)
    {
        if (!isAlive) return;
        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString("f1");
    }

    private void FixedUpdate()
    {
        if (isAlive && rb != null && !rb.isKinematic)
        {
            Vector3 forwardMove = Vector3.forward * speed * Time.fixedDeltaTime;
            Vector3 currentPosition = rb.position;
            Vector3 lateralMove = Vector3.Lerp(currentPosition, targetPosition, Time.fixedDeltaTime * lateralSmoothSpeed);
            Vector3 combineMove = new Vector3(lateralMove.x, rb.position.y, rb.position.z) + forwardMove;
            rb.MovePosition(combineMove);
        }
    }

    void UpdateLateralPosition()
    {
        targetPosition = new Vector3(xPosition[currentXpositionIndex], transform.position.y, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isAlive) return;

        if (other.gameObject.CompareTag("Chees"))
        {
            Transform root = FindCheeseRoot(other.transform);
            GameObject rootObj = root.gameObject;

            score += 5;
            speed += 0.05f;
            UpdateScoreUI();

            if (magnetTimer > 0f && remainingMagnetCheese > 0 && !countedCheeseRoots.Contains(rootObj))
            {
                countedCheeseRoots.Add(rootObj);
                remainingMagnetCheese--;

                if (remainingMagnetCheese <= 0)
                    ResetMagnet();
            }

            if (effectSource != null && cheeseClip != null)
                effectSource.PlayOneShot(cheeseClip);

            countedCheeseRoots.Remove(rootObj);
            Destroy(rootObj);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isAlive) return;

        if (other.gameObject.CompareTag("car"))
        {
            if (rb != null) rb.isKinematic = true;
            isAlive = false;

            if (animator != null) animator.SetBool("Die", true);
            if (musicSource != null) musicSource.Stop();
            if (effectSource != null && deathClip != null)
                effectSource.PlayOneShot(deathClip);
            if (menuCanvas != null) menuCanvas.SetActive(true);
        }
    }
}