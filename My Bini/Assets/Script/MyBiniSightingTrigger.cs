using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyBiniSightingTrigger : MonoBehaviour
{
    [Header("My Bini (Actor)")]
    public Transform myBini;                 // Drag my bini Animation (atau duplikatnya)
    public Animator myBiniAnimator;          // Drag Animator milik objek yang sama
    public string walkBoolParameter = "isWalking";

    [Header("Opsi Reuse 1 Model (Opsional)")]
    public bool moveToSpawnOnTrigger = false; // Centang kalau 1 model dipakai ulang di 3 titik
    public Transform spawnPoint;              // Titik muncul awal sebelum mulai berjalan

    [Header("Jalur Jalan ke Balik Gedung")]
    public Transform[] walkWaypoints;        // Point_1, Point_2, dst.
    public float walkSpeed = 2.5f;
    public float turnSpeed = 8f;
    public float modelYawOffset = 0f;        // Ubah ke 180 / 90 / -90 kalau arah hadap kebalik
    public float reachDistance = 0.15f;
    public bool keepStartingY = true;

    [Header("Timing & Perilaku")]
    public float holdBeforeWalk = 0.35f;     // Jeda singkat pose Idle sebelum melangkah
    public float afterHideDelay = 0.2f;      // Jeda singkat setelah sampai waypoint terakhir
    public bool hideAfterFinish = true;      // Sembunyikan setelah masuk ke balik gedung
    public bool playOnce = true;

    private bool hasTriggered = false;
    private Coroutine sightingRoutine;
    private Vector3 initialPos;
    private Quaternion initialRot;
    private bool initialActive;
    private bool cachedInitialState = false;

    // Cegah 2 trigger berebut kalau sama-sama memakai 1 objek my bini Animation
    private static readonly Dictionary<Transform, MyBiniSightingTrigger> activeRunners
        = new Dictionary<Transform, MyBiniSightingTrigger>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearStaticState()
    {
        activeRunners.Clear();
    }

    private void Awake()
    {
        if (myBini != null && !moveToSpawnOnTrigger)
        {
            initialPos = myBini.position;
            initialRot = myBini.rotation;
            initialActive = myBini.gameObject.activeSelf;
            cachedInitialState = true;
        }
    }

    private void OnDisable()
    {
        if (sightingRoutine != null)
            CancelSequence();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && playOnce) return;
        if (myBini == null) return;
        if (!IsPlayer(other)) return;

        hasTriggered = true;

        // Batalkan trigger lain jika sedang menggerakkan model my bini yang sama
        if (activeRunners.TryGetValue(myBini, out MyBiniSightingTrigger previous) &&
            previous != null && previous != this)
        {
            previous.CancelSequence();
        }

        activeRunners[myBini] = this;
        sightingRoutine = StartCoroutine(SightingSequence());
    }

    private bool IsPlayer(Collider other)
    {
        if (other.CompareTag("Player")) return true;
        return other.GetComponentInParent<PlayerDeath>() != null;
    }

    private IEnumerator SightingSequence()
    {
        if (moveToSpawnOnTrigger && spawnPoint != null)
        {
            myBini.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        }

        if (!myBini.gameObject.activeSelf)
            myBini.gameObject.SetActive(true);

        SetWalking(false);

        if (holdBeforeWalk > 0f)
            yield return new WaitForSeconds(holdBeforeWalk);

        SetWalking(true);

        if (walkWaypoints != null)
        {
            foreach (Transform wp in walkWaypoints)
            {
                if (wp == null) continue;

                Vector3 targetPos = keepStartingY
                    ? new Vector3(wp.position.x, myBini.position.y, wp.position.z)
                    : wp.position;

                while (Vector3.Distance(myBini.position, targetPos) > reachDistance)
                {
                    float dt = Mathf.Min(Time.deltaTime, 0.05f);

                    Vector3 moveDir = targetPos - myBini.position;
                    moveDir.y = 0f;
                    if (moveDir.sqrMagnitude > 0.0001f)
                    {
                        Quaternion lookRot = Quaternion.LookRotation(moveDir.normalized)
                                             * Quaternion.Euler(0f, modelYawOffset, 0f);
                        myBini.rotation = Quaternion.Slerp(myBini.rotation, lookRot, turnSpeed * dt);
                    }

                    myBini.position = Vector3.MoveTowards(myBini.position, targetPos, walkSpeed * dt);
                    yield return null;
                }
            }
        }

        SetWalking(false);

        if (afterHideDelay > 0f)
            yield return new WaitForSeconds(afterHideDelay);

        if (hideAfterFinish && myBini != null)
            myBini.gameObject.SetActive(false);

        sightingRoutine = null;
        if (myBini != null &&
            activeRunners.TryGetValue(myBini, out MyBiniSightingTrigger current) &&
            current == this)
        {
            activeRunners.Remove(myBini);
        }
    }

    public void CancelSequence()
    {
        if (sightingRoutine != null)
        {
            StopCoroutine(sightingRoutine);
            sightingRoutine = null;
        }

        SetWalking(false);

        if (myBini != null &&
            activeRunners.TryGetValue(myBini, out MyBiniSightingTrigger current) &&
            current == this)
        {
            activeRunners.Remove(myBini);
        }
    }

    // Opsional: panggil saat Respawn kalau ingin kemunculan bisa terulang lagi
    public void ResetSighting()
    {
        CancelSequence();
        hasTriggered = false;

        if (!moveToSpawnOnTrigger && cachedInitialState && myBini != null)
        {
            myBini.SetPositionAndRotation(initialPos, initialRot);
            myBini.gameObject.SetActive(initialActive);
        }
    }

    private void SetWalking(bool walking)
    {
        if (myBiniAnimator != null && !string.IsNullOrEmpty(walkBoolParameter))
            myBiniAnimator.SetBool(walkBoolParameter, walking);
    }
}