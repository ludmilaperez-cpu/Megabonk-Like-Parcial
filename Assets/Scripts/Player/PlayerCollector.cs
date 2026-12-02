using UnityEngine;

/// <summary>
/// Acumula las monedas de la partida y las suma al guardado cuando la partida termina
/// (GameOver o Victory) o cuando el player se destruye.
/// </summary>
public class PlayerCollector : MonoBehaviour
{
    public float RunCoins { get; private set; }

    // Guarda cuántas monedas consiguió el jugador en la última partida
    public float LastRunCoins { get; private set; }

    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameManager.instance;

        if (gameManager != null)
            gameManager.OnStateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.OnStateChanged -= OnStateChanged;

        BankCoins();
    }

    private void OnStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.GameOver ||
            state == GameManager.GameState.Victory)
        {
            BankCoins();
        }
    }

    public void AddCoins(float amount)
    {
        RunCoins += amount;

        Debug.Log(
            $"[PlayerCollector] +{amount} (total de la partida: {RunCoins})");
    }

    public void BankCoins()
    {
        if (RunCoins <= 0f)
            return;

        // Guardamos el resultado de la partida para el Rewarded Ad
        LastRunCoins = RunCoins;

        float banked = RunCoins;

        // Se resetea para evitar duplicados
        RunCoins = 0f;

        EventManager.RaiseCoinsChanged(
            SaveManager.LastLoadedGameData.coins + banked
        );

        Debug.Log(
            $"[PlayerCollector] {banked} monedas sumadas al guardado");
    }
}