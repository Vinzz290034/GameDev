
using System;
using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FusionSessionManager : MonoBehaviour
{
    [Header("Session Settings")]
    [SerializeField] private string sessionName = "HorrorPrototype";
    [SerializeField] private int maxPlayers = 4;

    private NetworkRunner runner;
    private NetworkSceneManagerDefault networkSceneManager;
    private bool isStarting;

    public void StartHost()
    {
        StartSession(GameMode.Host);
    }

    public void JoinSession()
    {
        StartSession(GameMode.Client);
    }

    private async void StartSession(GameMode gameMode)
    {
        if (isStarting || runner != null)
        {
            Debug.LogWarning(
                "[Fusion] Session already starting or running."
            );
            return;
        }

        isStarting = true;

        try
        {
            runner = gameObject.AddComponent<NetworkRunner>();
            runner.ProvideInput = true;

            runner.AddCallbacks(GetComponent<NetworkPlayerSpawner>());

            networkSceneManager =
                gameObject.AddComponent<NetworkSceneManagerDefault>();

            Debug.Log(
                $"[Fusion] Starting {gameMode} Mode session..."
            );

            var args = new StartGameArgs
            {
                GameMode = gameMode,
                SessionName = sessionName,
                PlayerCount = maxPlayers,
                SceneManager = networkSceneManager
            };

            if (gameMode == GameMode.Host)
            {
                args.Scene = SceneRef.FromIndex(
                    SceneManager.GetActiveScene().buildIndex
                );
            }

            if (gameMode == GameMode.Client)
            {
                args.EnableClientSessionCreation = false;
            }

            var result = await runner.StartGame(args);

            if (result.Ok)
            {
                Debug.Log(
                    $"[Fusion] {gameMode} session started successfully!"
                );

                Debug.Log(
                    $"[Fusion] Session Name: {sessionName}"
                );
            }
            else
            {
                Debug.LogError(
                    $"[Fusion] {gameMode} failed: {result.ShutdownReason}"
                );

                CleanupRunner();
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Fusion] Exception: {ex}");
            CleanupRunner();
        }
        finally
        {
            isStarting = false;
        }
    }

    private void CleanupRunner()
    {
        if (runner != null)
        {
            Destroy(runner);
            runner = null;
        }

        if (networkSceneManager != null)
        {
            Destroy(networkSceneManager);
            networkSceneManager = null;
        }
    }
}
