using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.InputSystem;

public class NetworkPlayerSpawner : MonoBehaviour, INetworkRunnerCallbacks
{
    [Header("Network Player Prefab")]
    [SerializeField] private NetworkPrefabRef playerPrefab;

    [Header("Player Input")]
    [SerializeField] private InputActionReference moveAction;

    private readonly Dictionary<PlayerRef, NetworkObject> spawnedPlayers =
        new Dictionary<PlayerRef, NetworkObject>();

    private readonly Dictionary<PlayerRef, int> assignedSlots =
        new Dictionary<PlayerRef, int>();

    private readonly Vector3[] spawnPositions =
    {
        new Vector3(-2f, 1.07f, 0f),
        new Vector3(2f, 1.07f, 0f),
        new Vector3(-2f, 1.07f, 3f),
        new Vector3(2f, 1.07f, 3f)
    };

    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.action.Disable();
    }

    public void OnPlayerJoined(
        NetworkRunner runner,
        PlayerRef player)
    {
        if (!runner.IsServer)
            return;

        if (spawnedPlayers.ContainsKey(player))
            return;

        int spawnIndex = -1;

        for (int i = 0; i < spawnPositions.Length; i++)
        {
            if (!assignedSlots.ContainsValue(i))
            {
                spawnIndex = i;
                break;
            }
        }

        if (spawnIndex == -1)
        {
            Debug.LogError(
                "[Spawner] No available spawn slots."
            );
            return;
        }

        NetworkObject networkPlayer = runner.Spawn(
            playerPrefab,
            spawnPositions[spawnIndex],
            Quaternion.identity,
            player
        );

        if (networkPlayer == null)
        {
            Debug.LogError(
                $"[Spawner] Failed to spawn player: {player}"
            );
            return;
        }

        spawnedPlayers.Add(player, networkPlayer);
        assignedSlots.Add(player, spawnIndex);

        runner.SetPlayerObject(player, networkPlayer);

        Debug.Log(
            $"[Spawner] Spawned {player} at " +
            $"{spawnPositions[spawnIndex]}"
        );
    }

    public void OnPlayerLeft(
        NetworkRunner runner,
        PlayerRef player)
    {
        if (!runner.IsServer)
            return;

        if (spawnedPlayers.TryGetValue(
            player, out NetworkObject networkPlayer))
        {
            if (networkPlayer != null)
                runner.Despawn(networkPlayer);

            spawnedPlayers.Remove(player);
            assignedSlots.Remove(player);

            Debug.Log(
                $"[Spawner] Despawned {player}"
            );
        }
    }

    public void OnInput(
        NetworkRunner runner,
        NetworkInput input)
    {
        NetworkPlayerInput data = new NetworkPlayerInput();

        if (moveAction != null)
        {
            data.Move =
                moveAction.action.ReadValue<Vector2>();
        }

        input.Set(data);
    }

    public void OnInputMissing(
        NetworkRunner runner,
        PlayerRef player,
        NetworkInput input) { }

    public void OnShutdown(
        NetworkRunner runner,
        ShutdownReason shutdownReason)
    {
        spawnedPlayers.Clear();
        assignedSlots.Clear();
    }

    void INetworkRunnerCallbacks.OnConnectedToServer(
        NetworkRunner runner) { }

    void INetworkRunnerCallbacks.OnDisconnectedFromServer(
        NetworkRunner runner,
        NetDisconnectReason reason) { }

    public void OnConnectRequest(
        NetworkRunner runner,
        NetworkRunnerCallbackArgs.ConnectRequest request,
        byte[] token) { }

    public void OnConnectFailed(
        NetworkRunner runner,
        NetAddress remoteAddress,
        NetConnectFailedReason reason) { }

#pragma warning disable CS0618
    public void OnUserSimulationMessage(
        NetworkRunner runner,
        SimulationMessagePtr message) { }
#pragma warning restore CS0618

    public void OnSessionListUpdated(
        NetworkRunner runner,
        List<SessionInfo> sessionList) { }

    public void OnCustomAuthenticationResponse(
        NetworkRunner runner,
        Dictionary<string, object> data) { }

    public void OnHostMigration(
        NetworkRunner runner,
        HostMigrationToken hostMigrationToken) { }

    public void OnReliableDataReceived(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        ReadOnlySpan<byte> data) { }

    public void OnReliableDataProgress(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        float progress) { }

    public void OnSceneLoadDone(
        NetworkRunner runner) { }

    public void OnSceneLoadStart(
        NetworkRunner runner) { }

    public void OnObjectEnterAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player) { }

    public void OnObjectExitAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player) { }
}