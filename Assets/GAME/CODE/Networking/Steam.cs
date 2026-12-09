using Edgegap;
using Mirror;
using Steamworks;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game
{
    public class Steam : SteamManager
    {
        public static Action OnLobbyJoin;
        public static Action OnLobbyLeave;

        private CallResult<LobbyMatchList_t> m_LobbyMatchList;
        private CallResult<LobbyCreated_t> m_LobbyCreated;
        private CallResult<LobbyEnter_t> m_LobbyEntered;

        public CSteamID ActiveLobbyId => activeLobbyId;
        private CSteamID activeLobbyId;

        [Header("Menus")]
        [SerializeField] private GameObject startMenu;
        [SerializeField] private GameObject createLobbyMenu;
        [SerializeField] private GameObject joinLobbyMenu;

        [Header("Lobbies")]
        [SerializeField] private Button buttonPrefab;
        [SerializeField] private Transform buttonContainer;

        [Header("PlayerList")]
        [SerializeField] private Button playerButtonPrefab;
        [SerializeField] private Transform playerButtonContainer;

        private void Start()
        {
            Debug.Log(SteamManager.Initialized ?
                "Steam init success. Hello " + SteamFriends.GetPersonaName() + " - Friends: " + SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagAll) :
                "Steam init failed. Log into Steam and try again.");
            // Create hook for callresult
            m_LobbyMatchList = CallResult<LobbyMatchList_t>.Create(OnLobbyMatchList);
            m_LobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
            m_LobbyEntered = CallResult<LobbyEnter_t>.Create(OnLobbyEntered);
        }

        protected override void Update()
        {
            base.Update();
            /*if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                FindLobbies();
            }*/
        }

        public void FindLobbies()
        {
            Debug.Log("Requesting lobby list from Steam...");

            SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);
            //SteamMatchmaking.AddRequestLobbyListStringFilter("gameVersion", "1.0", ELobbyComparison.k_ELobbyComparisonEqual);
            //SteamMatchmaking.AddRequestLobbyListNumericalFilter("slotsAvailable", 1, ELobbyComparison.k_ELobbyComparisonEqualToOrGreaterThan);

            // Clear list
            foreach (Transform t in buttonContainer.transform)
            {
                    Destroy(t.gameObject);
            }

            // Make API call
            SteamAPICall_t requestLobbyAPICall = SteamMatchmaking.RequestLobbyList();

            // Register call to CallResult
            m_LobbyMatchList.Set(requestLobbyAPICall);

            startMenu.SetActive(false);
            joinLobbyMenu.SetActive(true);
        }

        // Called when lobby list received
        private void OnLobbyMatchList(LobbyMatchList_t callback, bool bIOFailure)
        {
            if (bIOFailure)
            {
                Debug.LogError("Failed to receive lobby list due to IO failure.");
                return;
            }

            // Print out lobby info
            for (int i = 0; i < callback.m_nLobbiesMatching; i++)
            {
                // csteamid is used to ID lobbies and players on Steam
                CSteamID lobbyId = SteamMatchmaking.GetLobbyByIndex(i);

                // These functions get common data which all lobbies have
                int memberCount = SteamMatchmaking.GetNumLobbyMembers(lobbyId);
                int maxMembers = SteamMatchmaking.GetLobbyMemberLimit(lobbyId);

                // GetLobbyData allows you to fetch custom lobby data, often used for version numbers, etc.
                string lobbyName = SteamMatchmaking.GetLobbyData(lobbyId, "name");
                string bobcat = SteamMatchmaking.GetLobbyData(lobbyId, "bobcat");
                bobcat = string.IsNullOrEmpty(bobcat) ? "No" : "Yes";

                Debug.Log($"Lobby [{i}]\n   ID: {lobbyId.m_SteamID} | Name: {lobbyName} | Players: {memberCount}/{maxMembers} | Bobcat: {bobcat}\n");

                Button button = Instantiate(buttonPrefab, buttonContainer);
                button.onClick.AddListener(() => JoinLobby(lobbyId));
                button.GetComponentInChildren<TMP_Text>().text = $"<size=+10><b>{lobbyName}</b></size>\nPlayers: {memberCount}/{maxMembers}\nBobcat: {bobcat}";

                if (bobcat == "No")
                {
                    //button.image.color = new Color(button.image.color.r, button.image.color.g, button.image.color.b, 0.1f);
                    //button.GetComponentInChildren<TMP_Text>().color = Color.white;

                    Destroy(button.gameObject);
                    continue;
                }

                // prevent joining own lobby
                if (SteamUser.GetSteamID() == SteamMatchmaking.GetLobbyOwner(lobbyId))
                {
                    button.interactable = false;
                    button.GetComponentInChildren<TMP_Text>().color = Color.limeGreen;
                }
            }
        }

        private void JoinLobby(CSteamID lobbyid)
        {
            Debug.Log("Joining " + lobbyid.m_SteamID);
            SteamAPICall_t handle = SteamMatchmaking.JoinLobby(lobbyid);
            m_LobbyEntered.Set(handle);
            buttonContainer.gameObject.SetActive(false);
        }

        private void OnLobbyEntered(LobbyEnter_t callback, bool bIOFailure)
        {
            if (bIOFailure)
            {
                Debug.LogError("Join lobby fail");
                buttonContainer.gameObject.SetActive(true);
                return;
            }
            activeLobbyId = new CSteamID(callback.m_ulSteamIDLobby);
            Debug.Log($"Entered lobby: {activeLobbyId}");

            // get host address to join game
            string hostAddress = SteamMatchmaking.GetLobbyData(activeLobbyId, "HostAddress");

            if (string.IsNullOrEmpty(hostAddress))
            {
                Debug.LogError("Host has not set custom HostAddress data");
                buttonContainer.gameObject.SetActive(true);
                return;
            }

            OnLobbyJoin?.Invoke();

            NetManager.singleton.networkAddress = hostAddress;
            NetManager.singleton.StartClient();
        }

        public void CreateLobby()
        {
            Debug.Log("Creating lobby...");
            SteamAPICall_t handle = SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, 10);
            m_LobbyCreated.Set(handle);
            NetManager.singleton.StartHost();
            startMenu.SetActive(false);
            createLobbyMenu.SetActive(true);
        }

        private void OnLobbyCreated(LobbyCreated_t callback, bool bIOFailure)
        {
            if (bIOFailure || callback.m_eResult != EResult.k_EResultOK)
            {
                Debug.LogError($"Failed to create lobby. Result: {callback.m_eResult}");
                return;
            }

            CSteamID lobbyID = new CSteamID(callback.m_ulSteamIDLobby);
            Debug.Log($"Lobby created successfully! Lobby ID: {lobbyID}");

            // Set the custom display name
            SteamMatchmaking.SetLobbyData(lobbyID, "name", SteamFriends.GetPersonaName() + "'s Lobby");

            // Required for Mirror + FizzySteamworks: Store host's Steam 64-bit ID so joiners can connect
            string hostSteamID = SteamUser.GetSteamID().ToString();
            SteamMatchmaking.SetLobbyData(lobbyID, "HostAddress", hostSteamID);

            // Add custom "bobcat" data to find Bobcat servers
            SteamMatchmaking.SetLobbyData(lobbyID, "bobcat", "Yes");
        }

        public void StartMenuReset()
        {
            startMenu.SetActive(true);
            createLobbyMenu.SetActive(false);
            joinLobbyMenu.SetActive(false);

            if (NetworkServer.active && NetworkClient.isConnected)
            {
                Debug.Log("Hosting Stopped; Server Shut Down");
                NetworkManager.singleton.StopHost();
            }
        }
    }
}
