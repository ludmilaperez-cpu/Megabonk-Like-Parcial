using System.Collections.Generic;
using Terresquall;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Multitouch para mobile: un dedo mueve al player con el Virtual Joystick y OTRO dedo
/// gira la camara, los dos a la vez.
///
/// Como elige el dedo de camara:
/// - Cuando un dedo apoya (Began) se anota si cayo arriba de UI (boton de salto, pausa...).
///   Esos dedos nunca giran la camara.
/// - Recien cuando el dedo se mueve, si no es el dedo que agarro la palanca
///   (VirtualJoystick.currentPointerId) y no habia ya otro dedo de camara, pasa a serlo.
///   Se espera al movimiento porque la palanca agarra su dedo en el Began.
///
/// Ademas, mientras haya dedos en pantalla se apaga el control de camara de Cinemachine
/// (sigue a "Pointer", que en touch es el primer dedo: el de la palanca). Con el mouse
/// en la PC se vuelve a prender y todo funciona como siempre.
///
/// Usa el Input viejo (Input.touches): Project Settings > Player > Active Input Handling = Both.
/// </summary>
// Corre antes que Cinemachine: asi el mismo frame en que apoya un dedo ya se apaga el control
// del mouse y Cinemachine no llega a mover la camara con el dedo de la palanca
[DefaultExecutionOrder(-200)]
public class TouchCameraLook : MonoBehaviour
{
    [Header("Camara")]
    [SerializeField] CinemachineOrbitalFollow orbitalFollow;
    [Tooltip("Control de la camara por mouse de Cinemachine. Se apaga mientras hay dedos en pantalla")]
    [SerializeField] CinemachineInputAxisController mouseLookController;
    [Tooltip("Si la camara esta bloqueada (menus, cartas, pausa) no se gira")]
    [SerializeField] CameraController cameraController;

    [Header("Sensibilidad (grados por recorrer toda la altura de la pantalla)")]
    [SerializeField] float horizontalSensitivity = 180f;
    [SerializeField] float verticalSensitivity = 90f;
    [SerializeField] bool invertVertical = false;

    [Header("Opciones")]
    [Tooltip("Si esta marcado, el dedo de camara solo puede empezar en la mitad derecha de la pantalla")]
    [SerializeField] bool onlyRightHalf = false;

    const int NoFinger = -1;
    int lookFingerId = NoFinger;

    // Dedos que no pueden girar la camara (empezaron arriba de UI o fuera de la zona permitida)
    readonly HashSet<int> blockedFingers = new HashSet<int>();
    readonly List<RaycastResult> uiHits = new List<RaycastResult>();
    VirtualJoystick[] joysticks;

    private void Start()
    {
        joysticks = FindObjectsByType<VirtualJoystick>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    private void Update()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        int touchCount = Input.touchCount;

        // Mientras haya dedos en pantalla la camara la maneja este script, no Cinemachine.
        // Sin dedos (mouse en la PC) Cinemachine queda prendido como siempre.
        // No se usa Application.isMobilePlatform: en el Editor con el Simulator da true y apagaba el mouse.
        if (mouseLookController != null)
            mouseLookController.enabled = touchCount == 0;

        if (orbitalFollow == null) return;

        bool blocked = IsCameraBlocked();
        if (blocked) lookFingerId = NoFinger;

        for (int i = 0; i < touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            int id = touch.fingerId;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (StartedOnUI(touch.position) || (onlyRightHalf && touch.position.x < Screen.width * 0.5f))
                        blockedFingers.Add(id);
                    break;

                case TouchPhase.Moved:
                    if (blocked) break;

                    if (lookFingerId == NoFinger && !blockedFingers.Contains(id) && !IsJoystickFinger(id))
                        lookFingerId = id;

                    if (id == lookFingerId) Rotate(touch.deltaPosition);
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    blockedFingers.Remove(id);
                    if (id == lookFingerId) lookFingerId = NoFinger;
                    break;
            }
        }

        if (touchCount == 0)
        {
            blockedFingers.Clear();
            lookFingerId = NoFinger;
        }
#else
        Debug.LogWarning("[TouchCameraLook] Activa Project Settings > Player > Active Input Handling = Both para usar Input.touches");
        enabled = false;
#endif
    }

    // Raycast contra la UI en esa posicion (funciona con cualquier modulo de input del EventSystem)
    private bool StartedOnUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = screenPosition };
        uiHits.Clear();
        EventSystem.current.RaycastAll(data, uiHits);
        return uiHits.Count > 0;
    }

    // El Virtual Joystick guarda en currentPointerId el fingerId del dedo que lo esta usando
    private bool IsJoystickFinger(int fingerId)
    {
        if (joysticks == null) return false;
        foreach (var joystick in joysticks)
        {
            if (joystick != null && joystick.isActiveAndEnabled && joystick.currentPointerId == fingerId) return true;
        }
        return false;
    }

    private void Rotate(Vector2 delta)
    {
        // Se divide por la altura de la pantalla para que gire igual en cualquier resolucion
        float dx = delta.x / Screen.height * horizontalSensitivity;
        float dy = delta.y / Screen.height * verticalSensitivity * (invertVertical ? 1f : -1f);

        var horizontal = orbitalFollow.HorizontalAxis;
        horizontal.Value = horizontal.ClampValue(horizontal.Value + dx);
        orbitalFollow.HorizontalAxis = horizontal;

        var vertical = orbitalFollow.VerticalAxis;
        vertical.Value = vertical.ClampValue(vertical.Value + dy);
        orbitalFollow.VerticalAxis = vertical;
    }

    private bool IsCameraBlocked()
    {
        if (cameraController != null && cameraController.isCameraLocked) return true;
        if (GameManager.instance != null && GameManager.instance.GetCurrentState() != GameManager.GameState.Playing) return true;
        return false;
    }
}
