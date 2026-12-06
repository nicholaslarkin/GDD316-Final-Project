using Edgegap;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game
{
    public class SteamLobby : MonoBehaviour
    {
        private Steam steamManager;

        [Header("Data")]
        [SerializeField] private GameObject lobbyList;
        [SerializeField] private GameObject lobbyNamePrefab;

        [Header("Ready")]
        private bool isReady;
        [SerializeField] private Button readyButton;
        [SerializeField] private Button startButton;

        private Callback<LobbyChatUpdate_t> m_LobbyStatusUpdate; // Lobby status update (join/leave/kick/etc.)

        private void Awake()
        {
            steamManager = FindAnyObjectByType<Steam>();
            if (steamManager == null) this.enabled = false;
            Steam.OnLobbyJoin += HandleLobbyJoin;
        }

        private void Start()
        {
            m_LobbyStatusUpdate = Callback<LobbyChatUpdate_t>.Create(OnLobbyStatusUpdate);
        }

        private void OnDestroy()
        {
            Steam.OnLobbyJoin -= HandleLobbyJoin;
        }

        private void OnLobbyStatusUpdate(LobbyChatUpdate_t callback)
        {
            // Make sure that the callback is meant for this lobby
            if (callback.m_ulSteamIDLobby != steamManager.ActiveLobbyId.m_SteamID) return;

            // User who's state changed
            CSteamID changedUser = new CSteamID(callback.m_ulSteamIDUserChanged);

            // User who changed their state (if you want owners to be able to kick users, for example)
            CSteamID makingChangeUser = new CSteamID(callback.m_ulSteamIDMakingChange);

            string userName = SteamFriends.GetFriendPersonaName(changedUser);
            uint stateChangeFlags = callback.m_rgfChatMemberStateChange;

            if ((stateChangeFlags & (uint)EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
            {
                Debug.Log($"{userName} joined!");
            }

            if ((stateChangeFlags & (uint)EChatMemberStateChange.k_EChatMemberStateChangeLeft) != 0)
            {
                Debug.Log($"{userName} left!");
            }
        }

        public void ToggleReady()
        {
            isReady = !isReady;
            SteamMatchmaking.SetLobbyMemberData(steamManager.ActiveLobbyId, "ready", isReady ? "Yes" : "No");
            UpdateMemberStatus();
        }

        private void HandleLobbyJoin()
        {
            GameObject lobbyPlayerName = Instantiate(lobbyNamePrefab, transform.position, Quaternion.identity);
            lobbyPlayerName.GetComponent<TextMeshProUGUI>().text = "lol";
            lobbyPlayerName.transform.SetParent(lobbyList.transform, true);
            UpdateMemberStatus();
        }

        private void UpdateMemberStatus()
        {
            int memberCount = SteamMatchmaking.GetNumLobbyMembers(steamManager.ActiveLobbyId);
            bool allReady = true;
            for (int i = 0; i < memberCount; i++)
            {
                CSteamID memberID = SteamMatchmaking.GetLobbyMemberByIndex(steamManager.ActiveLobbyId, i);
                string memberName = SteamFriends.GetFriendPersonaName(memberID);
                string ready = SteamMatchmaking.GetLobbyMemberData(steamManager.ActiveLobbyId, memberID, "ready");
                string readyStr = (ready == "Yes") ? "Ready" : " Not Ready";
                Debug.Log($"  {i + 1}. {memberName}  {readyStr}");
                if (ready != "Yes") allReady = false;
            }

            // Enable start button
            if (allReady)
            {
                // Check if player owns lobby
                if (SteamMatchmaking.GetLobbyOwner(steamManager.ActiveLobbyId) == SteamUser.GetSteamID())
                {
                    startButton.interactable = true;
                }
            }
            else
            {
                startButton.interactable = false;
            }
        }

        public void StartGame()
        {
            SteamMatchmaking.SetLobbyJoinable(steamManager.ActiveLobbyId, false);
            NetManager.singleton.ServerChangeScene("Game");
        }

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                StartGame(); //test
            }
        }
    }
}
