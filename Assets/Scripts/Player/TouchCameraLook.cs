using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Multitouch para mobile: un dedo mueve al player con el Virtual Joystick y OTRO dedo,
/// apoyado en cualquier parte de la pantalla que no sea UI, gira la camara. Los dos a la vez.
///
/// Cada dedo tiene un fingerId que no cambia mientras esta apoyado. Este script se queda con
/// el primer dedo que toca fuera de la UI ("dedo de camara") y solo usa el movimiento de ese
/// dedo; los demas (joystick, boton de salto) los ignora.
///
/// Usa el Input viejo (Input.touches): necesita Project Settings > Player >
/// Active Input Handling = Both.
/// </summary>
public class TouchCameraLook : MonoBehaviour
{
    [Header("Camara")]
    [SerializeField] CinemachineOrbitalFollow orbitalFollow;
    [Tooltip("Control de la camara por mouse de Cinemachine. En mobile se apaga porque sigue al primer dedo (el del joystick)")]
    [SerializeField] CinemachineInputAxisController mouseLookController;
    [Tooltip("Si la camara esta bloqueada (menus, cartas, pausa) no se gira")]
    [SerializeField] CameraController cameraController;

    [Header("Sensibilidad (grados por recorrer toda la altura de la pantalla)")]
    [SerializeField] float horizontalSensitivity = 180f;
    [SerializeField] float verticalSensitivity = 90f;
    [SerializeField] bool invertVertical = false;

    [Header("Opciones")]
    [Tooltip("Solo funciona en mobile (como el Virtual Joystick). Desmarcar para probar con Unity Remote")]
    [SerializeField] bool onlyOnMobile = true;
    [Tooltip("Si esta marcado, el dedo de camara solo puede empezar en la mitad derecha de la pantalla")]
    [SerializeField] bool onlyRightHalf = false;

    const int NoFinger = -1;
    int lookFingerId = NoFinger;

    private void Start()
    {
        if (onlyOnMobile && !Application.isMobilePlatform)
        {
            enabled = false;   // en PC sigue girando con el mouse como siempre
            return;
        }

        // En mobile el que gira la camara es este script
        if (mouseLookController != null) mouseLookController.enabled = false;
    }

    private void Update()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        if (orbitalFollow == null) return;

        if (IsCameraBlocked())
        {
            lookFingerId = NoFinger;
            return;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    // Toma el dedo si todavia no hay uno girando la camara y no toco UI (joystick, botones)
                    if (lookFingerId == NoFinger && CanStartLook(touch))
                        lookFingerId = touch.fingerId;
                    break;

                case TouchPhase.Moved:
                    if (touch.fingerId == lookFingerId) Rotate(touch.deltaPosition);
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (touch.fingerId == lookFingerId) lookFingerId = NoFinger;
                    break;
            }
        }
#else
        Debug.LogWarning("[TouchCameraLook] Activá Project Settings > Player > Active Input Handling = Both para usar Input.touches");
        enabled = false;
#endif
    }

#if ENABLE_LEGACY_INPUT_MANAGER
    private bool CanStartLook(Touch touch)
    {
        if (onlyRightHalf && touch.position.x < Screen.width * 0.5f) return false;

        // Con el Input viejo, IsPointerOverGameObject recibe el fingerId del dedo
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return false;

        return true;
    }
#endif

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
