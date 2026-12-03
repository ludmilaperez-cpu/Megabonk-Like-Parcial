using UnityEngine;
using UnityEngine.EventSystems;
public class MobileJumpButton : MonoBehaviour, IPointerDownHandler
{
    [Tooltip("Oculta el boton si no se esta en una plataforma mobile")]
    [SerializeField] bool onlyOnMobile = true;
    [Tooltip("Player que salta. Si se deja vacio se busca solo en la escena")]
    [SerializeField] PlayerController player;

    private void Awake()
    {
        if (onlyOnMobile && !Application.isMobilePlatform)
        {
            gameObject.SetActive(false);
            return;
        }

        if (player == null) player = FindFirstObjectByType<PlayerController>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null) return;
        if (GameManager.instance != null && GameManager.instance.GetCurrentState() != GameManager.GameState.Playing) return;

        player.TryJump();
    }
}
