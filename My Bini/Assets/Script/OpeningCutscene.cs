using System.Collections;
using UnityEngine;

public class OpeningCutscene : MonoBehaviour
{
    public static bool IsPlaying { get; private set; }

    [Header("Player & Camera")]
    public MonoBehaviour playerMovement;     // Drag Player Movement dari objek player
    public MouseMovement mouseMovement;      // Drag Mouse Movement dari objek player
    public FPSCameraJuice fpsCameraJuice;    // Opsional: auto-cari jika kosong
    public Camera mainCamera;                // Drag objek Main Camera (child dari player)

    [Header("My Bini (Actor)")]
    public Transform myBini;                 // Drag objek my bini Animation
    public Animator myBiniAnimator;          // Drag Animator dari my bini Animation
    public string walkBoolParameter = "isWalking";
    public Vector3 lookOffset = new Vector3(0f, 1.0f, 0f); // Tinggi titik bidik kamera (badan/kepala)
    public bool hideMyBiniAfterCutscene = false; // Centang hanya jika terpisah dari karakter garis Win

    [Header("Jalan ke Balik Gedung")]
    public Transform[] walkWaypoints;        // Urutan titik Point_1, Point_2, dst.
    public float walkSpeed = 2.5f;
    public float turnSpeed = 8f;
    public float modelYawOffset = 0f;        // Ubah ke 180 / 90 / -90 jika arah hadap terbalik
    public float reachDistance = 0.15f;
    public bool keepStartingY = true;

    [Header("Timing & Zoom")]
    public float initialDelay = 0.5f;        // Jeda sebelum mulai zoom
    public float zoomFOV = 20f;              // Makin kecil = makin dekat (derajat vertikal)
    public float zoomInDuration = 1.2f;
    public float holdBeforeWalk = 0.8f;      // Tahan sebentar di My bini sebelum jalan
    public float cameraTrackSpeed = 5f;
    public float afterHideDelay = 0.4f;      // Jeda singkat setelah hilang di balik gedung
    public float zoomOutDuration = 1.0f;

    [Header("UI Opsional (Sembunyikan Selama Cutscene)")]
    public GameObject[] uiToHide;            // Drag panel HUD / progress bar / tombol pause jika mau

    private float originalFOV;
    private Quaternion originalLocalRotation;

    private void Awake()
    {
        IsPlaying = false;
        FindFpsCameraJuice();
    }

    private void OnDestroy()
    {
        IsPlaying = false;
    }

    private void Start()
    {
        if (mainCamera == null || myBini == null)
        {
            Debug.LogWarning("[OpeningCutscene] Main Camera atau My Bini belum diisi!");
            return;
        }

        FindFpsCameraJuice();
        StartCoroutine(PlayOpeningSequence());
    }

    private void FindFpsCameraJuice()
    {
        if (fpsCameraJuice != null) return;

        if (playerMovement != null)
            fpsCameraJuice = playerMovement.GetComponent<FPSCameraJuice>();

        if (fpsCameraJuice == null && mouseMovement != null)
            fpsCameraJuice = mouseMovement.GetComponent<FPSCameraJuice>();

        if (fpsCameraJuice == null)
            fpsCameraJuice = FindAnyObjectByType<FPSCameraJuice>();
    }

    private IEnumerator PlayOpeningSequence()
    {
        IsPlaying = true;

        // Simpan kondisi awal kamera
        originalFOV = mainCamera.fieldOfView;
        originalLocalRotation = mainCamera.transform.localRotation;

        // Matikan kontrol pemain, bersihkan offset juice (tanpa ganggu FOV) & sembunyikan HUD opsional
        if (playerMovement != null) playerMovement.enabled = false;
        if (mouseMovement != null) mouseMovement.enabled = false;
        if (fpsCameraJuice != null) fpsCameraJuice.ResetJuice(false);
        SetUiActive(false);

        // Pastikan mulai dalam pose Idle
        SetWalking(false);

        // 1. Jeda awal
        if (initialDelay > 0f)
            yield return new WaitForSeconds(initialDelay);

        // 2. Zoom kamera dan arahkan ke My bini
        Quaternion startWorldRot = mainCamera.transform.rotation;
        float elapsed = 0f;
        while (elapsed < zoomInDuration)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            elapsed += dt;
            float t = zoomInDuration > 0f ? Mathf.Clamp01(elapsed / zoomInDuration) : 1f;
            float smooth = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.fieldOfView = Mathf.Lerp(originalFOV, zoomFOV, smooth);

            Vector3 dir = GetLookTarget() - mainCamera.transform.position;
            if (dir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
                mainCamera.transform.rotation = Quaternion.Slerp(startWorldRot, targetRot, smooth);
            }

            yield return null;
        }
        mainCamera.fieldOfView = zoomFOV;

        // 3. Tahan sebentar di My bini sebelum ia mulai berjalan
        float holdElapsed = 0f;
        while (holdElapsed < holdBeforeWalk)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            holdElapsed += dt;
            mainCamera.fieldOfView = zoomFOV;
            RotateCameraTowards(GetLookTarget(), dt);
            yield return null;
        }

        // 4. Jalankan animasi Walk & gerakkan sepanjang waypoint sampai hilang di balik gedung
        SetWalking(true);
        yield return StartCoroutine(WalkAlongWaypoints());
        SetWalking(false);

        if (afterHideDelay > 0f)
            yield return new WaitForSeconds(afterHideDelay);

        if (hideMyBiniAfterCutscene && myBini != null)
            myBini.gameObject.SetActive(false);

        // 5. Kembalikan zoom & arah kamera ke normal
        float endFOV = mainCamera.fieldOfView;
        Quaternion endLocalRot = mainCamera.transform.localRotation;
        elapsed = 0f;
        while (elapsed < zoomOutDuration)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            elapsed += dt;
            float t = zoomOutDuration > 0f ? Mathf.Clamp01(elapsed / zoomOutDuration) : 1f;
            float smooth = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.fieldOfView = Mathf.Lerp(endFOV, originalFOV, smooth);
            mainCamera.transform.localRotation = Quaternion.Slerp(endLocalRot, originalLocalRotation, smooth);
            yield return null;
        }

        mainCamera.fieldOfView = originalFOV;
        mainCamera.transform.localRotation = originalLocalRotation;

        if (fpsCameraJuice != null)
            fpsCameraJuice.ResetJuice(true);

        // 6. Tampilkan UI & mulai permainan normal
        SetUiActive(true);

        if (mouseMovement != null)
        {
            mouseMovement.UnlockCamera();
            mouseMovement.enabled = true;
        }

        if (playerMovement != null)
            playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        IsPlaying = false;
    }

    private IEnumerator WalkAlongWaypoints()
    {
        if (walkWaypoints == null || walkWaypoints.Length == 0)
            yield break;

        foreach (Transform wp in walkWaypoints)
        {
            if (wp == null) continue;

            Vector3 targetPos = keepStartingY
                ? new Vector3(wp.position.x, myBini.position.y, wp.position.z)
                : wp.position;

            while (Vector3.Distance(myBini.position, targetPos) > reachDistance)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                mainCamera.fieldOfView = zoomFOV;

                Vector3 moveDir = targetPos - myBini.position;
                moveDir.y = 0f;
                if (moveDir.sqrMagnitude > 0.0001f)
                {
                    Quaternion lookRot = Quaternion.LookRotation(moveDir.normalized)
                                         * Quaternion.Euler(0f, modelYawOffset, 0f);
                    myBini.rotation = Quaternion.Slerp(myBini.rotation, lookRot, turnSpeed * dt);
                }

                myBini.position = Vector3.MoveTowards(myBini.position, targetPos, walkSpeed * dt);
                RotateCameraTowards(GetLookTarget(), dt);

                yield return null;
            }
        }
    }

    private Vector3 GetLookTarget()
    {
        return myBini.position + lookOffset;
    }

    private void RotateCameraTowards(Vector3 worldTarget, float dt)
    {
        Vector3 dir = worldTarget - mainCamera.transform.position;
        if (dir.sqrMagnitude <= 0.0001f) return;

        Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
        mainCamera.transform.rotation = Quaternion.Slerp(
            mainCamera.transform.rotation,
            targetRot,
            cameraTrackSpeed * dt
        );
    }

    private void SetWalking(bool walking)
    {
        if (myBiniAnimator != null && !string.IsNullOrEmpty(walkBoolParameter))
            myBiniAnimator.SetBool(walkBoolParameter, walking);
    }

    private void SetUiActive(bool active)
    {
        if (uiToHide == null) return;
        foreach (GameObject obj in uiToHide)
        {
            if (obj != null) obj.SetActive(active);
        }
    }
}