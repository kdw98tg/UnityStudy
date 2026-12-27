using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;

namespace FusionTest
{
    public class NetworkManager : Singleton<NetworkManager>, INetworkRunnerCallbacks
    {
        private NetworkRunner networkRunner = null;

        public NetworkRunner Runner => networkRunner;

        public bool IsHost => networkRunner.IsServer;

        #region External Callbacks (Actions)
        // 외부에서 필요한 것만 구독해서 쓸 수 있도록 Action으로 노출합니다.
        public Action<NetworkRunner, PlayerRef> OnPlayerJoinedEvent;
        public Action<NetworkRunner, PlayerRef> OnPlayerLeftEvent;
        public Action<NetworkRunner, SimulationMessagePtr> OnUserSimulationMessageEvent;
        public Action<NetworkRunner, ShutdownReason> OnShutdownEvent;
        public Action<NetworkRunner, List<SessionInfo>> OnSessionListUpdatedEvent;
        public Action<NetworkRunner> OnSceneLoadStartEvent;
        public Action<NetworkRunner> OnSceneLoadDoneEvent;
        public Action<NetworkRunner, PlayerRef, ReliableKey, ArraySegment<byte>> OnReliableDataReceivedEvent;
        public Action<NetworkRunner, PlayerRef, ReliableKey, float> OnReliableDataProgressEvent;
        public Action<NetworkRunner, HostMigrationToken> OnHostMigrationEvent;
        public Action<NetworkRunner, NetDisconnectReason> OnDisconnectedFromServerEvent;
        public Action<NetworkRunner, Dictionary<string, object>> OnCustomAuthenticationResponseEvent;
        public Action<NetworkRunner, NetworkRunnerCallbackArgs.ConnectRequest, byte[]> OnConnectRequestEvent;
        public Action<NetworkRunner, NetAddress, NetConnectFailedReason> OnConnectFailedEvent;
        public Action<NetworkRunner> OnConnectedToServerEvent;
        public Action<NetworkRunner, NetworkInput> OnInputEvent;
        public Action<NetworkRunner, PlayerRef, NetworkInput> OnInputMissingEvent;
        #endregion

        public async void StartGame(Action _onMatchCompleted, Action _onMatchFailed, StartGameArgs _args)
        {
            //컴포넌트 없으면 생성
            if (networkRunner == null)
            {
                networkRunner = gameObject.AddComponent<NetworkRunner>();
            }

            //플레이어가 직접 입력을 할 수 있도록 설정함
            //관전모드라면 비활성화인데, 아직 고려할 필요 없을듯
            networkRunner.ProvideInput = true;

            _args.SceneManager = gameObject.GetComponent<NetworkSceneManagerDefault>();

            // 설정한 규칙대로 게임 접속 실행
            StartGameResult result = await networkRunner.StartGame(_args);

            if (result.Ok)
            {
                _onMatchCompleted?.Invoke();
            }
            else
            {
                _onMatchFailed?.Invoke();
            }
        }

        public void LoadNetworkScene(int _sceneId)
        {
            if (networkRunner == null || !networkRunner.IsServer)
            {
                Debug.LogWarning("씬 전환 실패: NetworkRunner 없음 또는 Host가 아님");
                return;
            }

            SceneRef sceneRef = SceneRef.FromIndex(_sceneId);

            Debug.Log($"네트워크 씬 전환: {_sceneId} (Index: {sceneRef.AsIndex})");

            networkRunner.LoadScene(sceneRef);
        }

        //참가한 플레이어들을 가져오는 메서드 (아직 씬 상에 소환 안된 녀석들)
        public IEnumerable<PlayerRef> GetActivePlayers()
        {
            return networkRunner.ActivePlayers;
        }

        #region INetworkRunnerCallbacks Implementation

        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            // 외부 구독자에게 알림
            OnPlayerJoinedEvent?.Invoke(runner, player);
        }

        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            OnPlayerLeftEvent?.Invoke(runner, player);
        }

        public void OnInput(NetworkRunner runner, NetworkInput input)
        {
            OnInputEvent?.Invoke(runner, input);
        }

        public void OnConnectedToServer(NetworkRunner runner)
        {
            OnConnectedToServerEvent?.Invoke(runner);
        }

        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
        {
            OnConnectFailedEvent?.Invoke(runner, remoteAddress, reason);
        }

        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
        {
            OnConnectRequestEvent?.Invoke(runner, request, token);
        }

        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
        {
            OnCustomAuthenticationResponseEvent?.Invoke(runner, data);
        }

        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
        {
            OnDisconnectedFromServerEvent?.Invoke(runner, reason);
        }

        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
        {
            OnHostMigrationEvent?.Invoke(runner, hostMigrationToken);
        }

        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
        {
            OnInputMissingEvent?.Invoke(runner, player, input);
        }

        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
        {
            OnReliableDataProgressEvent?.Invoke(runner, player, key, progress);
        }

        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
        {
            OnReliableDataReceivedEvent?.Invoke(runner, player, key, data);
        }

        public void OnSceneLoadDone(NetworkRunner runner)
        {
            OnSceneLoadDoneEvent?.Invoke(runner);
        }

        public void OnSceneLoadStart(NetworkRunner runner)
        {
            OnSceneLoadStartEvent?.Invoke(runner);
        }

        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
        {
            OnSessionListUpdatedEvent?.Invoke(runner, sessionList);
        }

        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
            OnShutdownEvent?.Invoke(runner, shutdownReason);
        }

        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
        {
            OnUserSimulationMessageEvent?.Invoke(runner, message);
        }

        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
        {
            // AOI 진입 시 로직 필요할 경우 여기에 작성
        }

        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
        {
            // AOI 퇴거 시 로직 필요할 경우 여기에 작성
        }

        #endregion
    }
}