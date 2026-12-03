using UnityEngine;
using UnityEngine.EventSystems;
public class MobileJumpButton : MonoBehaviour, IPointerDownHandler
{
    [Tooltip("Oculta el boton si no se esta en mobile. Unity Remote cuenta como mobile")]
    [SerializeField] bool onlyOnMobile = true;
    [Tooltip("Player que salta. Si se deja vacio se busca solo en la escena")]
    [SerializeField] PlayerController player;

    private void Awake()
    {
        // Si no es mobile se apaga. Si despues se conecta Unity Remote, MobileDetector lo vuelve a prender
        if (onlyOnMobile && !MobileDetector.IsMobile)
            MobileDetector.HideUntilMobile(gameObject);
    }

    // Start corre recien cuando el boton esta prendido, asi que tambien funciona si se prendio tarde
    private void Start()
    {
        if (player == null) player = FindFirstObjectByType<PlayerController>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null) player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;
        if (GameManager.instance != null && GameManager.instance.GetCurrentState() != GameManager.GameState.Playing) return;

        player.TryJump();
    }
}
