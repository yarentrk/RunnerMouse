using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class NearMissDetector : MonoBehaviour
{
    [Header("Ayarlar")]
    [SerializeField] private string carTag = "car";
    [SerializeField] private int bonusScore = 15;
    [SerializeField] private float cooldownPerCar = 1.0f;

    [Header("Skor Baðlantýsý")]
    [SerializeField] private CharacterController playerController;

    [Header("Opsiyonel UI & Ses")]
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private float popupDuration = 0.8f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip nearMissClip;

    private readonly HashSet<int> trackedCars = new HashSet<int>();
    private readonly Dictionary<int, float> lastTriggerTime = new Dictionary<int, float>();
    private int nearMissCount;

    public int NearMissCount => nearMissCount;

    private void Awake()
    {
        if (playerController == null)
            playerController = GetComponentInParent<CharacterController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playerController == null || !playerController.isAlive) return;
        if (!other.CompareTag(carTag)) return;

        int id = other.transform.root.GetInstanceID();
        if (lastTriggerTime.TryGetValue(id, out float prevTime) && Time.time - prevTime < cooldownPerCar)
            return;

        trackedCars.Add(id);
    }

    private void OnTriggerExit(Collider other)
    {
        if (playerController == null || !playerController.isAlive) return;
        if (!other.CompareTag(carTag)) return;

        int id = other.transform.root.GetInstanceID();
        if (!trackedCars.Remove(id)) return;

        // Araba oyuncunun gerisine geçtiyse temiz yakýn geçiþ say
        if (other.transform.position.z < transform.position.z)
        {
            nearMissCount++;
            lastTriggerTime[id] = Time.time;
            OnNearMissTriggered();
        }
    }

    public void ClearTrackedCars()
    {
        trackedCars.Clear();
    }

    private void OnNearMissTriggered()
    {
        Debug.Log($"Near Miss! Toplam: {nearMissCount}, +{bonusScore}");

        if (playerController != null)
            playerController.AddScore(bonusScore);

        if (audioSource != null && nearMissClip != null)
            audioSource.PlayOneShot(nearMissClip);

        if (popupText != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowPopup($"CLOSE CALL +{bonusScore}"));
        }
    }

    private IEnumerator ShowPopup(string message)
    {
        popupText.text = message;
        popupText.gameObject.SetActive(true);
        yield return new WaitForSeconds(popupDuration);
        popupText.gameObject.SetActive(false);
    }
}