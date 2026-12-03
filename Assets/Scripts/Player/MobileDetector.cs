using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Dice si el juego se esta jugando en un celular. Lo usan los controles "Only On Mobile"
/// (Virtual Joystick y boton de salto).
///
/// Ademas de Application.isMobilePlatform (build instalada en el celular o Device Simulator),
/// en el Editor cuenta Unity Remote como mobile: con Unity Remote el juego corre en la PC y el
/// celular solo muestra la imagen y manda los toques, asi que isMobilePlatform da false.
///
/// Unity Remote se conecta unos segundos DESPUES de darle Play, cuando los controles ya se
/// apagaron. Por eso se apagan con HideUntilMobile: si despues se conecta, se vuelven a prender.
/// </summary>
public static class MobileDetector
{
    public static bool IsMobile
    {
        get
        {
            if (Application.isMobilePlatform) return true;
#if UNITY_EDITOR
            if (UnityEditor.EditorApplication.isRemoteConnected) return true;
#endif
            return false;
        }
    }

    /// <summary>
    /// Apaga un control que es solo para mobile. En una build de PC queda apagado;
    /// en el Editor se vuelve a prender si se conecta Unity Remote.
    /// </summary>
    public static void HideUntilMobile(GameObject control)
    {
        control.SetActive(false);

#if UNITY_EDITOR
        waiting.RemoveAll(c => c == null); // los de una escena anterior ya no existen
        if (!waiting.Contains(control)) waiting.Add(control);

        if (!listening)
        {
            UnityEditor.EditorApplication.update += CheckRemote;
            listening = true;
        }
#endif
    }

#if UNITY_EDITOR
    static readonly List<GameObject> waiting = new List<GameObject>();
    static bool listening;

    // Corre cada frame del Editor (tambien en Play) hasta que se conecte Unity Remote o se salga de Play
    static void CheckRemote()
    {
        if (!Application.isPlaying)
        {
            StopListening();
            return;
        }

        if (!UnityEditor.EditorApplication.isRemoteConnected) return;

        // Se copia la lista: al prenderse, cada control vuelve a chequear IsMobile (ahora true)
        var controls = waiting.ToArray();
        StopListening();

        foreach (var control in controls)
        {
            if (control != null) control.SetActive(true);
        }
    }

    static void StopListening()
    {
        waiting.Clear();
        if (listening)
        {
            UnityEditor.EditorApplication.update -= CheckRemote;
            listening = false;
        }
    }

    // Por si el proyecto entra a Play sin recargar el dominio: cada Play arranca con la lista vacia
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => StopListening();
#endif
}
