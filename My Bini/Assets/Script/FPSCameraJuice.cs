using UnityEngine;
using UnityEngine.Events;

public class FPSCameraJuice : MonoBehaviour
{
    [Header("References (Auto-isi jika kosong)")]
    public PlayerMovement playerMovement;
    public MouseMovement mouseMovement;
    public Camera targetCamera;

    [Header("1. Head-Bob (Jalan & Lari)")]
    public bool enableHeadBob = true;
    public float walkBobFrequency = 6.5f;
    public float walkBobAmountX = 0.055f;
    public float walkBobAmountY = 0.075f;
    public float walkBobPitch = 0.65f;
    public float walkBobRoll = 0.85f;
    public float sprintBobFrequency = 9.5f;
    public float sprintBobAmountX = 0.095f;
    public float sprintBobAmountY = 0.13f;
    public float sprintBobPitch = 1.4f;
    public float sprintBobRoll = 1.8f;
    public float sprintForwardPush = 0.04f; // Positif saja agar tidak mundur ke wajah/kacamata
    public float sprintForwardLean = 0.6f;  // Condong halus saat lari
    public float bobSmoothSpeed = 12f;
    public float minMoveSpeedForBob = 0.35f;
    public float bobGroundedGrace = 0.12f;

    [Header("2. Idle Breathing Sway")]
    public bool enableIdleSway = true;
    public float idleSwayFrequency = 1.4f;
    public float idleSwayAmountX = 0.008f;
    public float idleSwayAmountY = 0.012f;

    [Header("3. Dynamic FOV Kick")]
    public bool enableFovKick = true;
    public bool useCameraStartFOV = true;
    public float baseFOV = 60f;
    public float walkFovBoost = 3f;
    public float sprintFovBoost = 13f;
    public float fovSmoothSpeed = 8f;

    [Header("4. Strafe Tilt (Camera Roll)")]
    public bool enableStrafeTilt = true;
    public float strafeTiltAngle = 3.2f;
    public float sprintStrafeTiltMultiplier = 1.4f;
    public float tiltSmoothSpeed = 9f;

    [Header("5. Jump & Landing Impact (Spring)")]
    public bool enableJumpAndLanding = true;
    public float minAirTimeForLand = 0.12f;
    public float minFallSpeedForDip = 2.5f;
    public float maxFallSpeedForDip = 18f;
    public float landingDipImpulse = 4.5f;
    public float maxLandingDip = 0.22f;
    public float dipStiffness = 180f;
    public float dipDamping = 14f;
    public float landingPitchImpulse = 65f;
    public float jumpPitchImpulse = 45f;
    public float landingRollImpulse = 25f;
    public float pitchSpringStiffness = 160f;
    public float pitchSpringDamping = 14f;

    [Header("Hook Audio (Siap disambung ke SFX nanti)")]
    public UnityEvent onFootstep;
    public UnityEvent<float> onLand;

    private float bobTimer = 0f;
    private float idleTimer = 0f;
    private Vector3 currentBobOffset = Vector3.zero;
    private float currentBobPitch = 0f;
    private float currentBobRoll = 0f;
    private float currentRoll = 0f;
    private float currentFov = 60f;

    private float dipPos = 0f;
    private float dipVel = 0f;
    private float pitchPos = 0f;
    private float pitchVel = 0f;
    private float rollPos = 0f;
    private float rollVel = 0f;

    private float lastAirborneSpeed = 0f;
    private float airborneTimer = 0f;
    private float lastGroundedTime = -10f;
    private float lastVerticalVelocity = 0f;
    private bool wasGrounded = true;
    private bool wasDead = false;
    private bool initialized = false;

    void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>() ?? GetComponentInParent<PlayerMovement>();

        if (mouseMovement == null)
            mouseMovement = GetComponent<MouseMovement>() ?? GetComponentInParent<MouseMovement>();

        if (targetCamera == null)
            targetCamera = GetComponentInChildren<Camera>(true);

        if (targetCamera != null)
        {
            if (useCameraStartFOV)
                baseFOV = targetCamera.fieldOfView;
            currentFov = baseFOV;
        }
    }

    void OnDisable()
    {
        if (!OpeningCutscene.IsPlaying)
            ResetJuice(true);
    }

    void Update()
    {
        // Jangan ganggu FOV / rotasi kamera selama cutscene pembuka berjalan
        if (OpeningCutscene.IsPlaying)
            return;

        if (Time.timeScale <= 0f || playerMovement == null || mouseMovement == null)
            return;

        float dt = Mathf.Min(Time.deltaTime, 0.05f);

        bool isDead = playerMovement.IsDead;
        if (wasDead && !isDead)
        {
            ResetJuice(true);
        }
        wasDead = isDead;

        bool lockedOrPaused = mouseMovement.IsCameraLocked ||
                              Cursor.lockState != CursorLockMode.Locked ||
                              isDead;

        if (lockedOrPaused)
        {
            lastAirborneSpeed = 0f;
            airborneTimer = 0f;
            bobTimer = 0f;
            float decay = 1f - Mathf.Exp(-bobSmoothSpeed * dt);
            currentBobOffset = Vector3.Lerp(currentBobOffset, Vector3.zero, decay);
            currentBobPitch = Mathf.Lerp(currentBobPitch, 0f, decay);
            currentBobRoll = Mathf.Lerp(currentBobRoll, 0f, decay);
            currentRoll = Mathf.Lerp(currentRoll, 0f, decay);
            currentFov = Mathf.Lerp(currentFov, baseFOV, decay);

            UpdateSpring(ref dipPos, ref dipVel, dipStiffness, dipDamping, dt);
            UpdateSpring(ref pitchPos, ref pitchVel, pitchSpringStiffness, pitchSpringDamping, dt);
            UpdateSpring(ref rollPos, ref rollVel, pitchSpringStiffness, pitchSpringDamping, dt);

            if (targetCamera != null)
                targetCamera.fieldOfView = currentFov;

            mouseMovement.SetJuiceOffsets(
                currentBobOffset + Vector3.up * dipPos,
                pitchPos + currentBobPitch,
                currentRoll + currentBobRoll + rollPos
            );

            wasGrounded = playerMovement.IsGrounded;
            if (wasGrounded) lastGroundedTime = Time.time;
            lastVerticalVelocity = playerMovement.VerticalVelocity;
            initialized = true;
            return;
        }

        bool grounded = playerMovement.IsGrounded;
        if (grounded)
            lastGroundedTime = Time.time;

        bool groundedForBob = grounded || (initialized && (Time.time - lastGroundedTime) <= bobGroundedGrace);
        float horizSpeed = playerMovement.HorizontalSpeed;
        float vertVel = playerMovement.VerticalVelocity;
        bool moving = groundedForBob && horizSpeed > minMoveSpeedForBob;
        bool sprinting = moving && playerMovement.IsSprinting;

        // 1. Deteksi Lompat (kecepatan vertikal mendadak positif)
        if (enableJumpAndLanding && initialized && lastVerticalVelocity <= 1f && vertVel > 2f)
        {
            pitchVel -= jumpPitchImpulse; // negatif = dongak sedikit ke atas
        }

        // 2. Deteksi Mendarat (simpan kecepatan jatuh puncak sebelum di-reset ke -2 di PlayerMovement)
        if (!grounded)
        {
            airborneTimer += dt;
            lastAirborneSpeed = Mathf.Max(lastAirborneSpeed, -vertVel);
        }
        else if (initialized && !wasGrounded)
        {
            if (enableJumpAndLanding && airborneTimer >= minAirTimeForLand && lastAirborneSpeed >= minFallSpeedForDip)
            {
                float impact01 = Mathf.InverseLerp(minFallSpeedForDip, maxFallSpeedForDip, lastAirborneSpeed);
                dipVel -= landingDipImpulse * impact01;
                pitchVel += landingPitchImpulse * impact01; // positif = nunduk sedikit ke bawah
                rollVel += (Random.value < 0.5f ? -1f : 1f) * landingRollImpulse * impact01;

                if (impact01 > 0.05f)
                    onLand?.Invoke(impact01);
            }
            airborneTimer = 0f;
            lastAirborneSpeed = 0f;
        }

        // 3. Hitung pegas Landing Dip, Pitch Kick & Roll Kick
        UpdateSpring(ref dipPos, ref dipVel, dipStiffness, dipDamping, dt);
        dipPos = Mathf.Clamp(dipPos, -maxLandingDip, maxLandingDip * 0.4f);

        UpdateSpring(ref pitchPos, ref pitchVel, pitchSpringStiffness, pitchSpringDamping, dt);
        pitchPos = Mathf.Clamp(pitchPos, -6f, 8f);

        UpdateSpring(ref rollPos, ref rollVel, pitchSpringStiffness, pitchSpringDamping, dt);
        rollPos = Mathf.Clamp(rollPos, -4f, 4f);

        // 4. Head-Bob Figur-8 (translasi + pitch nod + roll sway) & Idle Sway
        Vector3 targetBob = Vector3.zero;
        float targetBobPitch = 0f;
        float targetBobRoll = 0f;

        if (moving && enableHeadBob)
        {
            float freq = sprinting ? sprintBobFrequency : walkBobFrequency;
            float ampX = sprinting ? sprintBobAmountX : walkBobAmountX;
            float ampY = sprinting ? sprintBobAmountY : walkBobAmountY;
            float ampPitch = sprinting ? sprintBobPitch : walkBobPitch;
            float ampRoll = sprinting ? sprintBobRoll : walkBobRoll;

            float prevCos2 = Mathf.Cos(bobTimer * 2f);
            bobTimer += dt * freq;
            float currCos2 = Mathf.Cos(bobTimer * 2f);

            float sin2 = Mathf.Sin(bobTimer * 2f);
            float cos1 = Mathf.Cos(bobTimer);

            targetBob.x = cos1 * ampX;
            targetBob.y = sin2 * ampY;
            targetBob.z = sprinting ? Mathf.Max(0f, sprintForwardPush) : 0f;

            // Angguk sedikit saat kaki menapak (sin2 = -1 -> pitch positif)
            targetBobPitch = (-sin2 * ampPitch) + (sprinting ? sprintForwardLean : 0f);
            // Oleng seirama geseran kiri-kanan langkah
            targetBobRoll = -cos1 * ampRoll;

            // Picu tepat di titik terbawah langkah (sin(2t) = -1)
            if (prevCos2 < 0f && currCos2 >= 0f)
            {
                onFootstep?.Invoke();
            }
        }
        else if (groundedForBob && enableIdleSway)
        {
            idleTimer += dt * idleSwayFrequency;
            targetBob.x = Mathf.Cos(idleTimer) * idleSwayAmountX;
            targetBob.y = Mathf.Sin(idleTimer * 2f) * idleSwayAmountY;
            bobTimer = 0f;
        }
        else
        {
            bobTimer = 0f;
        }

        float bobBlend = 1f - Mathf.Exp(-bobSmoothSpeed * dt);
        currentBobOffset = Vector3.Lerp(currentBobOffset, targetBob, bobBlend);
        currentBobPitch = Mathf.Lerp(currentBobPitch, targetBobPitch, bobBlend);
        currentBobRoll = Mathf.Lerp(currentBobRoll, targetBobRoll, bobBlend);

        // 5. Strafe Tilt (A/D banking)
        float targetRoll = 0f;
        if (enableStrafeTilt)
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float tiltMult = sprinting ? sprintStrafeTiltMultiplier : 1f;
            float speedFactor = Mathf.Clamp01(horizSpeed / 1.5f);
            targetRoll = -moveX * strafeTiltAngle * tiltMult * speedFactor;
        }

        currentRoll = Mathf.Lerp(
            currentRoll,
            targetRoll,
            1f - Mathf.Exp(-tiltSmoothSpeed * dt)
        );

        // 6. Dynamic FOV Kick
        float targetFov = baseFOV;
        if (enableFovKick)
        {
            if (sprinting)
                targetFov = baseFOV + sprintFovBoost;
            else if (moving)
                targetFov = baseFOV + walkFovBoost;
        }

        currentFov = Mathf.Lerp(
            currentFov,
            targetFov,
            1f - Mathf.Exp(-fovSmoothSpeed * dt)
        );

        if (targetCamera != null)
            targetCamera.fieldOfView = currentFov;

        // 7. Kirim offset final ke MouseMovement
        mouseMovement.SetJuiceOffsets(
            currentBobOffset + Vector3.up * dipPos,
            pitchPos + currentBobPitch,
            currentRoll + currentBobRoll + rollPos
        );

        wasGrounded = grounded;
        lastVerticalVelocity = vertVel;
        initialized = true;
    }

    private void UpdateSpring(ref float pos, ref float vel, float stiffness, float damping, float dt)
    {
        if (Mathf.Abs(pos) < 0.0001f && Mathf.Abs(vel) < 0.0001f)
        {
            pos = 0f;
            vel = 0f;
            return;
        }

        int steps = dt > 0.02f ? 2 : 1;
        float stepDt = dt / steps;
        for (int i = 0; i < steps; i++)
        {
            vel += (-pos * stiffness) * stepDt;
            vel *= Mathf.Exp(-damping * stepDt);
            pos += vel * stepDt;
        }
    }

    public void ResetJuice()
    {
        ResetJuice(true);
    }

    public void ResetJuice(bool resetFov)
    {
        bobTimer = 0f;
        idleTimer = 0f;
        currentBobOffset = Vector3.zero;
        currentBobPitch = 0f;
        currentBobRoll = 0f;
        currentRoll = 0f;

        dipPos = 0f;
        dipVel = 0f;
        pitchPos = 0f;
        pitchVel = 0f;
        rollPos = 0f;
        rollVel = 0f;
        lastAirborneSpeed = 0f;
        airborneTimer = 0f;

        if (resetFov)
        {
            currentFov = baseFOV;
            if (targetCamera != null)
                targetCamera.fieldOfView = baseFOV;
        }

        if (mouseMovement != null)
            mouseMovement.SetJuiceOffsets(Vector3.zero, 0f, 0f);
    }
}