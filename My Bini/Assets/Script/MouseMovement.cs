using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 100f;

    [Header("References")]
    public Transform cameraTransform;        // Drag Main Camera (auto-cari jika kosong)

    [Header("Head Follow (FPS & Mixamo)")]
    public Transform neckBone;               // Opsional: drag mixamorig:Neck agar putaran lebih luwes
    public Transform headBone;               // Drag tulang mixamorig:Head dari Bambang Animated
    [Range(0f, 90f)] public float maxHeadDownAngle = 60f;
    [Range(0f, 90f)] public float maxHeadUpAngle = 45f;
    [Range(0f, 1f)] public float headPitchWeight = 1f;
    public bool invertHeadPitch = false;     // Centang jika arah nunduk/dongak terbalik

    [Header("Head Yaw (Kiri - Kanan)")]
    [Range(0f, 90f)] public float maxHeadYawAngle = 55f;   // Batas nengok sebelum badan ikut muter
    [Range(0f, 1f)] public float neckYawShare = 0.35f;     // 35% dibagi ke leher, 65% ke kepala
    [Range(0f, 1f)] public float headYawWeight = 1f;
    public bool invertHeadYaw = false;                     // Centang jika arah nengok kiri/kanan terbalik
    public bool alignBodyWhenMoving = true;                // Badan menyusul arah kamera saat WASD ditekan
    public float bodyAlignSpeed = 240f;                    // Kecepatan susul badan (derajat/detik)

    [Header("Anti Clipping Kamera")]
    public float cameraForwardOffset = 0.08f;              // Dorong sedikit ke depan (set 0 jika tidak perlu)

    [Header("Camera Lock Settings")]
    public float cameraLockSpeed = 5f;

    private float xRotation = 0f;
    private float YRotation = 0f;
    private float headYaw = 0f;

    private bool isCameraLocked = false;
    private Transform cameraTarget;

    private Vector3 initialCamLocalPos;
    private bool hasInitialCamPos = false;

    private Quaternion lastBaseHeadLocalRot = Quaternion.identity;
    private Quaternion lastWrittenHeadLocalRot = Quaternion.identity;
    private bool hasWrittenHead = false;

    private Quaternion lastBaseNeckLocalRot = Quaternion.identity;
    private Quaternion lastWrittenNeckLocalRot = Quaternion.identity;
    private bool hasWrittenNeck = false;

    private Vector3 juicePosOffset = Vector3.zero;
    private float juicePitchOffset = 0f;
    private float juiceRollOffset = 0f;

    public bool IsCameraLocked => isCameraLocked;

    public void SetJuiceOffsets(Vector3 posOffset, float pitchOffset, float rollOffset)
    {
        juicePosOffset = posOffset;
        juicePitchOffset = pitchOffset;
        juiceRollOffset = rollOffset;
    }

    void Awake()
    {
        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>(true);
            if (cam != null && cam.transform != transform)
                cameraTransform = cam.transform;
        }

        if (cameraTransform != null)
        {
            initialCamLocalPos = cameraTransform.localPosition;
            hasInitialCamPos = true;
        }
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SyncAnglesFromTransforms();
    }

    void Update()
    {
        // Camera lock ke obstacle
        if (isCameraLocked)
        {
            RotateTowardsTarget();
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxis("Mouse X") *
                       mouseSensitivity * Time.deltaTime;

        float mouseY = Input.GetAxis("Mouse Y") *
                       mouseSensitivity * Time.deltaTime;

        // Atas-bawah (Pitch)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Kiri-kanan (Yaw): kepala menengok dulu, sisa sudut memutar badan
        headYaw += mouseX;
        float excessYaw = 0f;

        if (headYaw > maxHeadYawAngle)
        {
            excessYaw = headYaw - maxHeadYawAngle;
            headYaw = maxHeadYawAngle;
        }
        else if (headYaw < -maxHeadYawAngle)
        {
            excessYaw = headYaw + maxHeadYawAngle;
            headYaw = -maxHeadYawAngle;
        }

        if (Mathf.Abs(excessYaw) > 0.0001f)
        {
            YRotation += excessYaw;
        }

        // Saat WASD ditekan, putar badan menyusul arah kamera tanpa menggeser pandangan
        if (alignBodyWhenMoving && Mathf.Abs(headYaw) > 0.01f)
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveZ = Input.GetAxisRaw("Vertical");

            if ((moveX * moveX + moveZ * moveZ) > 0.01f)
            {
                float nextHeadYaw = Mathf.MoveTowards(headYaw, 0f, bodyAlignSpeed * Time.deltaTime);
                float deltaToBody = headYaw - nextHeadYaw;
                headYaw = nextHeadYaw;
                YRotation += deltaToBody;
            }
        }

        // Kiri-kanan (Yaw) di root player agar badan, bayangan & GroundCheck tetap tegak
        transform.localRotation = Quaternion.Euler(0f, YRotation, 0f);

        // Pitch + Head Yaw + Juice di Main Camera
        ApplyCameraLocalTransform();
    }

    void LateUpdate()
    {
        if (!isCameraLocked && Cursor.lockState == CursorLockMode.Locked)
        {
            ApplyCameraLocalTransform();
        }

        ApplyHeadRotation();
    }

    void OnDisable()
    {
        RestoreBoneRotations();
    }

    private void RestoreBoneRotations()
    {
        if (headBone != null && headBone != transform && hasWrittenHead &&
            Quaternion.Angle(headBone.localRotation, lastWrittenHeadLocalRot) < 0.01f)
        {
            headBone.localRotation = lastBaseHeadLocalRot;
        }

        if (neckBone != null && neckBone != transform && neckBone != headBone && hasWrittenNeck &&
            Quaternion.Angle(neckBone.localRotation, lastWrittenNeckLocalRot) < 0.01f)
        {
            neckBone.localRotation = lastBaseNeckLocalRot;
        }
    }

    private void ApplyHeadRotation()
    {
        if (headBone == null || headBone == transform)
            return;

        // Cegah rotasi menumpuk jika tidak ada Animator / clip yang meng-overwrite tulang frame ini
        RestoreBoneRotations();

        bool useNeck = neckBone != null && neckBone != transform && neckBone != headBone;
        if (useNeck)
            lastBaseNeckLocalRot = neckBone.localRotation;
        lastBaseHeadLocalRot = headBone.localRotation;

        float rawPitch = isCameraLocked && cameraTransform != null
            ? NormalizeAngle(cameraTransform.localEulerAngles.x)
            : xRotation;

        float rawYaw = isCameraLocked && cameraTransform != null
            ? NormalizeAngle(cameraTransform.localEulerAngles.y)
            : headYaw;

        float clampedPitch = Mathf.Clamp(rawPitch, -maxHeadUpAngle, maxHeadDownAngle) * headPitchWeight;
        if (invertHeadPitch)
            clampedPitch = -clampedPitch;

        float totalYaw = Mathf.Clamp(rawYaw, -maxHeadYawAngle, maxHeadYawAngle) * headYawWeight;
        if (invertHeadYaw)
            totalYaw = -totalYaw;

        bool headIsChildOfNeck = useNeck && headBone.IsChildOf(neckBone);
        float neckYaw = useNeck ? totalYaw * neckYawShare : 0f;
        float headYawOnly = headIsChildOfNeck ? (totalYaw - neckYaw) : totalYaw;

        // Bagi rotasi yaw ke leher jika diisi
        if (useNeck)
        {
            neckBone.rotation = Quaternion.AngleAxis(neckYaw, transform.up) * neckBone.rotation;
            lastWrittenNeckLocalRot = neckBone.localRotation;
            hasWrittenNeck = true;
        }

        // Terapkan sisa yaw lalu pitch pada sumbu kanan kepala yang sudah menengok
        Quaternion headYawRot = Quaternion.AngleAxis(headYawOnly, transform.up);
        Vector3 pitchAxis = Quaternion.AngleAxis(totalYaw, transform.up) * transform.right;
        Quaternion headPitchRot = Quaternion.AngleAxis(clampedPitch, pitchAxis);

        headBone.rotation = headPitchRot * headYawRot * headBone.rotation;

        lastWrittenHeadLocalRot = headBone.localRotation;
        hasWrittenHead = true;
    }

    private void ApplyCameraLocalTransform()
    {
        if (cameraTransform == null) return;

        cameraTransform.localRotation = Quaternion.Euler(
            xRotation + juicePitchOffset,
            headYaw,
            juiceRollOffset
        );
        UpdateCameraOffset();
    }

    private void UpdateCameraOffset()
    {
        if (cameraTransform == null || !hasInitialCamPos)
            return;

        Quaternion yawRot = Quaternion.Euler(0f, headYaw, 0f);
        Vector3 forwardOffset = (Mathf.Abs(cameraForwardOffset) > 0.0001f)
            ? yawRot * Vector3.forward * cameraForwardOffset
            : Vector3.zero;

        Vector3 activeJuicePos = isCameraLocked ? Vector3.zero : juicePosOffset;
        Vector3 juiceHorizontal = yawRot * new Vector3(activeJuicePos.x, 0f, activeJuicePos.z);

        cameraTransform.localPosition = initialCamLocalPos + forwardOffset + juiceHorizontal + Vector3.up * activeJuicePos.y;
    }

    // Lock kamera ke obstacle
    public void LockCamera(Transform target)
    {
        if (target == null) return;

        cameraTarget = target;
        isCameraLocked = true;
    }

    // Arahkan badan ke kiri-kanan & kamera ke atas-bawah (sambil meluruskan headYaw ke 0)
    private void RotateTowardsTarget()
    {
        if (cameraTarget == null) return;

        Vector3 origin = cameraTransform != null ? cameraTransform.position : transform.position;
        Vector3 direction = cameraTarget.position - origin;

        if (direction.sqrMagnitude < 0.001f) return;

        // 1. Putar root player di sumbu Y saja
        Vector3 flatDir = new Vector3(direction.x, 0f, direction.z);
        if (flatDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetYaw = Quaternion.LookRotation(flatDir.normalized);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetYaw,
                cameraLockSpeed * Time.deltaTime
            );
        }

        // 2. Putar kamera di sumbu X (pitch) dan luruskan Y (headYaw) kembali ke 0
        if (cameraTransform != null)
        {
            float targetPitch = -Mathf.Atan2(direction.y, flatDir.magnitude) * Mathf.Rad2Deg;
            targetPitch = Mathf.Clamp(targetPitch, -90f, 90f);

            Quaternion targetPitchRot = Quaternion.Euler(targetPitch, 0f, 0f);
            cameraTransform.localRotation = Quaternion.Slerp(
                cameraTransform.localRotation,
                targetPitchRot,
                cameraLockSpeed * Time.deltaTime
            );

            headYaw = Mathf.Clamp(NormalizeAngle(cameraTransform.localEulerAngles.y), -maxHeadYawAngle, maxHeadYawAngle);
            UpdateCameraOffset();
        }
    }

    // Kembalikan kontrol kamera
    public void UnlockCamera()
    {
        isCameraLocked = false;
        cameraTarget = null;

        SyncAnglesFromTransforms();
    }

    private void SyncAnglesFromTransforms()
    {
        YRotation = NormalizeAngle(transform.localEulerAngles.y);
        transform.localRotation = Quaternion.Euler(0f, YRotation, 0f);

        if (cameraTransform != null)
        {
            xRotation = Mathf.Clamp(NormalizeAngle(cameraTransform.localEulerAngles.x), -90f, 90f);
            headYaw = Mathf.Clamp(NormalizeAngle(cameraTransform.localEulerAngles.y), -maxHeadYawAngle, maxHeadYawAngle);
            cameraTransform.localRotation = Quaternion.Euler(xRotation, headYaw, 0f);
            UpdateCameraOffset();
        }
        else
        {
            xRotation = 0f;
            headYaw = 0f;
        }
    }

    private float NormalizeAngle(float angle)
    {
        if (angle > 180f)
            angle -= 360f;
        return angle;
    }

    // RESET KAMERA SETELAH RESPAWN
    public void ResetCameraAfterRespawn()
    {
        // Hapus target obstacle
        cameraTarget = null;

        // Matikan camera lock
        isCameraLocked = false;

        // Reset sudut kamera & kepala
        xRotation = 0f;
        YRotation = 0f;
        headYaw = 0f;

        // Reset offset juice
        juicePosOffset = Vector3.zero;
        juicePitchOffset = 0f;
        juiceRollOffset = 0f;

        // Kembali ke arah depan player dalam kondisi tegak
        transform.localRotation = Quaternion.identity;

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.identity;
            UpdateCameraOffset();
        }

        RestoreBoneRotations();

        Debug.Log("CAMERA RESET AFTER RESPAWN!");
    }
}