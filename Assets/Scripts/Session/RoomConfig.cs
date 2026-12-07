using System;
using UnityEngine;

namespace GrannyArrival.Multiplayer
{
    public enum RoomVisibility
    {
        Public = 0,
        Private = 1
    }

    /// <summary>
    /// Dados locais de configuração. Isto ainda não cria uma sala real
    /// nem conecta jogadores; será ligado ao serviço de rede numa etapa futura.
    /// </summary>
    [Serializable]
    public sealed class RoomConfig
    {
        [SerializeField] private string roomName = "Nova partida";
        [SerializeField] private GameMode gameMode = GameMode.Cooperative;
        [SerializeField] private RoomVisibility visibility = RoomVisibility.Private;
        [SerializeField, Range(2, 8)] private int maxPlayers = 4;

        public string RoomName => roomName;
        public GameMode Mode => gameMode;
        public RoomVisibility Visibility => visibility;
        public int MaxPlayers => Mathf.Clamp(maxPlayers, 2, 8);
    }
}
