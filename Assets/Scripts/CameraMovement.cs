using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    // objects
    public MainSettings settings;
    public PrecomputedData precomputedData; 

    // variables
    private Vector2 rotation; // Hält den Zustand für Classic (x = Pitch, y = Yaw)
    private float targetPitch = 0f;
    private Quaternion surfaceBaseRotation;

    private MovementMode lastMovementType;

    private void Start()
    {
        // 1. ZUERST Position setzen (wichtig für Schwerkraftvektor)
        transform.position = settings.initialPosition;

        // 2. Cursor initialisieren
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 3. Modus-Tracker initialisieren
        lastMovementType = settings.movementMode;

        // 4. Echte Initialzustände aus settings.initialRotation aufbauen
        InitializeRotationsFromSettings();

        // 5. Rotation anwenden
        ApplyRotation();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            settings.initialPosition = transform.position;
            settings.initialRotation = new Vector3(
                NormalizeAngle(transform.eulerAngles.x),
                NormalizeAngle(transform.eulerAngles.y),
                NormalizeAngle(transform.eulerAngles.z)
            );
        }

        // Modus-Wechsel erkennen und Werte synchronisieren, um Ruckler zu verhindern
        if (settings.movementMode != lastMovementType)
        {
            SyncStatesFromCurrentRotation();
            lastMovementType = settings.movementMode;
        }

        Matrix4x4 earthLocalToWorldMatrix = precomputedData.earthLocalToWorldMatrix;
        Matrix4x4 earthWorldToLocalMatrix = earthLocalToWorldMatrix.inverse;
        Vector3 localPosition = earthWorldToLocalMatrix.MultiplyPoint3x4(transform.position);
        Vector3 localSphereNormal = localPosition.normalized;

        Vector3 squaredDir = new Vector3(localSphereNormal.x * localSphereNormal.x, localSphereNormal.y * localSphereNormal.y, localSphereNormal.z * localSphereNormal.z);
        Vector3 semiMajorAxii = new Vector3(settings.equatorialRadii.x, settings.polarRadius, settings.equatorialRadii.y);
        Vector3 dividor = new Vector3(semiMajorAxii.x * semiMajorAxii.x, semiMajorAxii.y * semiMajorAxii.y, semiMajorAxii.z * semiMajorAxii.z);
        Vector3 dotTerm = new Vector3(squaredDir.x / dividor.x, squaredDir.y / dividor.y, squaredDir.z / dividor.z);
        float ellipsoidRadius = 1.0f / Mathf.Sqrt(dotTerm.x + dotTerm.y + dotTerm.z);

        Vector3 localEllispoidNormal = new Vector3(localPosition.x / semiMajorAxii.x, localPosition.y / semiMajorAxii.y, localPosition.z / semiMajorAxii.z).normalized;
        Vector3 ellipsoidNormal = earthLocalToWorldMatrix.MultiplyPoint3x4(localEllispoidNormal);
        // Haupt-Update
        if (settings.movementMode == MovementMode.Free)
        {
            HandleClassicMouseLook();
            HandleClassicMovement();
        }
        else
        {
            HandleOrbitMouseLook(ellipsoidNormal);
            HandleOrbitMovement(ellipsoidNormal, ellipsoidRadius);
        }
    }

    private void InitializeRotationsFromSettings()
    {
        // Für Classic
        rotation.x = NormalizeAngle(settings.initialRotation.x);
        rotation.y = NormalizeAngle(settings.initialRotation.y);
        rotation.x = Mathf.Clamp(rotation.x, -settings.maxPitch, settings.maxPitch);

        // Für Surface
        Vector3 gravityUp = transform.position.normalized;
        Vector3 initialForward = Quaternion.Euler(settings.initialRotation) * Vector3.forward;
        Vector3 initialRight = Quaternion.Euler(settings.initialRotation) * Vector3.right;

        // Horizontalen Vorwärtsvektor berechnen
        Vector3 forwardProjected = Vector3.ProjectOnPlane(initialForward, gravityUp).normalized;

        // Fallback (Gimbal Lock Schutz), falls man direkt nach unten/oben schaut
        if (forwardProjected.sqrMagnitude < 0.001f)
        {
            forwardProjected = Vector3.ProjectOnPlane(Quaternion.Euler(settings.initialRotation) * Vector3.up, gravityUp).normalized;
        }

        surfaceBaseRotation = Quaternion.LookRotation(forwardProjected, gravityUp);

        // Den exakten Pitch-Winkel anhand des projizierten vs echten Forwards ermitteln
        targetPitch = Mathf.Clamp(Vector3.SignedAngle(forwardProjected, initialForward, initialRight), -85f, 85f);
    }
    private void SyncStatesFromCurrentRotation()
    {
        if (settings.movementMode == MovementMode.Free)
        {
            rotation.x = NormalizeAngle(transform.eulerAngles.x);
            rotation.y = NormalizeAngle(transform.eulerAngles.y);
            rotation.x = Mathf.Clamp(rotation.x, -settings.maxPitch, settings.maxPitch);
        }
        else
        {
            Vector3 gravityUp = transform.position.normalized;
            Vector3 forwardProjected = Vector3.ProjectOnPlane(transform.forward, gravityUp).normalized;

            if (forwardProjected.sqrMagnitude < 0.001f)
                forwardProjected = Vector3.ProjectOnPlane(transform.up, gravityUp).normalized;

            surfaceBaseRotation = Quaternion.LookRotation(forwardProjected, gravityUp);
            targetPitch = Mathf.Clamp(Vector3.SignedAngle(forwardProjected, transform.forward, transform.right), -85f, 85f);
        }
    }

    private void ApplyRotation()
    {
        if (settings.movementMode == MovementMode.Free)
        {
            transform.localRotation = Quaternion.Euler(rotation.x, rotation.y, 0.0f);
        }
        else
        {
            transform.rotation = surfaceBaseRotation * Quaternion.Euler(targetPitch, 0, 0);
        }
    }

    private void HandleClassicMouseLook()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Vector2 mouseDelta = Mouse.current.delta.ReadValue() * settings.mouseSensitivity;

            rotation.y += mouseDelta.x;
            rotation.x -= mouseDelta.y;

            rotation.x = Mathf.Clamp(rotation.x, -settings.maxPitch, settings.maxPitch);
            ApplyRotation(); // Statt direkter Quaternion Zuweisung nutzen wir unsere Funktion
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void HandleClassicMovement()
    {
        if (Keyboard.current == null) return;

        float minSemiMajorAxis = Mathf.Min(Mathf.Min(settings.equatorialRadii.x, settings.polarRadius), settings.equatorialRadii.y);
        float currentSpeed = settings.relativeMovementSpeed * (transform.position.magnitude - minSemiMajorAxis);

        if (Keyboard.current.leftShiftKey.isPressed)
        {
            currentSpeed *= settings.sprintMultiplier;
        }

        float moveForwardBack = 0.0f;
        float moveLeftRight = 0.0f;
        float moveUpDown = 0.0f;

        if (Keyboard.current.wKey.isPressed) moveForwardBack += 1.0f;
        if (Keyboard.current.sKey.isPressed) moveForwardBack -= 1.0f;
        if (Keyboard.current.dKey.isPressed) moveLeftRight += 1.0f;
        if (Keyboard.current.aKey.isPressed) moveLeftRight -= 1.0f;
        if (Keyboard.current.eKey.isPressed) moveUpDown += 1.0f;
        if (Keyboard.current.qKey.isPressed) moveUpDown -= 1.0f;

        Vector3 movementDirection = (transform.forward * moveForwardBack) + (transform.right * moveLeftRight) + (Vector3.up * moveUpDown);
        if (movementDirection.sqrMagnitude > 0)
        {
            movementDirection = movementDirection.normalized;
            transform.position += movementDirection * currentSpeed * Time.deltaTime;
        }
    }

    private void HandleOrbitMouseLook(Vector3 ellipsoidNormal)
    {
        Vector3 currentHorizontalForward = surfaceBaseRotation * Vector3.forward;
        Vector3 newHorizontalForward = Vector3.ProjectOnPlane(currentHorizontalForward, ellipsoidNormal).normalized;

        surfaceBaseRotation = Quaternion.LookRotation(newHorizontalForward, ellipsoidNormal);

        // 2. Maus Input
        if (Pointer.current != null && Mouse.current != null)
        {
            if (Mouse.current.rightButton.isPressed)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                Vector2 mouseDelta = Mouse.current.delta.ReadValue();

                float yaw = mouseDelta.x * settings.mouseSensitivity;
                surfaceBaseRotation *= Quaternion.Euler(0, yaw, 0); // Yaw rotieren

                if (settings.viewMode == ViewMode.Perspective)
                {
                    //perspective view mode
                    targetPitch -= mouseDelta.y * settings.mouseSensitivity;
                    targetPitch = Mathf.Clamp(targetPitch, -settings.maxPitch, settings.maxPitch); // Pitch limitieren
                }
                else
                {
                    //isotropic view mode
                    targetPitch = 89.99f;
                }
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        // 3. Auf Kamera anwenden
        ApplyRotation();
    }

    private void HandleOrbitMovement(Vector3 ellipsoidNormal, float ellipsoidRadius)
    {
        float currentSpeedFactor = 1f;

        if (Keyboard.current != null && Keyboard.current.shiftKey.isPressed)
        {
            currentSpeedFactor = settings.sprintMultiplier;
        }

        float moveForward = 0f;
        float moveStrafe = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveForward = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveForward = -1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveStrafe = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveStrafe = 1f;
        }

        Vector3 localForward = Vector3.ProjectOnPlane(transform.forward, ellipsoidNormal).normalized;
        Vector3 localRight = Vector3.ProjectOnPlane(transform.right, ellipsoidNormal).normalized;

        Vector3 moveDir = (localForward * moveForward) + (localRight * moveStrafe);

        if (moveDir.sqrMagnitude > 0)
        {
            moveDir = moveDir.normalized; // Diagonal-Boost verhindern
            transform.position += moveDir * (settings.relativeMovementSpeed * currentSpeedFactor * (transform.position.magnitude - ellipsoidRadius)) * Time.deltaTime;
        }

        // Auf/Abwärts Bewegung
        if (Keyboard.current != null)
        {
            if (settings.viewMode == ViewMode.Perspective)
            {
                //perspective view mode
                if (Keyboard.current.eKey.isPressed)
                {
                    transform.position += ellipsoidNormal * (settings.relativeMovementSpeed * (transform.position.magnitude - ellipsoidRadius) * currentSpeedFactor) * Time.deltaTime * settings.relativeVerticalMovementSpeed;
                }
                if (Keyboard.current.qKey.isPressed)
                {
                    transform.position -= ellipsoidNormal * (settings.relativeMovementSpeed * (transform.position.magnitude - ellipsoidRadius) * currentSpeedFactor) * Time.deltaTime * settings.relativeVerticalMovementSpeed;
                }
            }
            else
            {
                //isotropic view mode
                if (Keyboard.current.eKey.isPressed)
                {
                    settings.angularFOV += settings.relativeAngularFOVSpeed * Time.deltaTime * settings.relativeVerticalMovementSpeed;
                }
                if (Keyboard.current.qKey.isPressed)
                {
                    settings.angularFOV -= settings.relativeAngularFOVSpeed * Time.deltaTime * settings.relativeVerticalMovementSpeed;
                }
            }
        }
    }

    private float NormalizeAngle(float angle)
    {
        while (angle > 180f) angle -= 360f;
        while (angle < -180f) angle += 360f;
        return angle;
    }
}