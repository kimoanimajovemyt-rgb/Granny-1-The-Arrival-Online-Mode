using UnityEngine;

namespace GrannyArrival.Multiplayer
{
    /// <summary>
    /// Configurações básicas de inicialização. Adicione este componente
    /// a um GameObject da primeira cena quando o projeto Unity for criado.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField, Range(30, 120)]
        private int targetFrameRate = 60;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRate;
            Application.runInBackground = false;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
        }
    }
}
