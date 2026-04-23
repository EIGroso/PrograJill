using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkStarter : MonoBehaviour
{
    public NetworkRunner runnerPrefab;

    async void Start()
    {
        var runner = Instantiate(runnerPrefab);

        runner.ProvideInput = true;

        runner.AddCallbacks(runner.GetComponent<RunnerCallbacks>());
        runner.AddCallbacks(runner.GetComponent<InputHandler>());

        var sceneManager = runner.GetComponent<NetworkSceneManagerDefault>();
        if (sceneManager == null)
            sceneManager = runner.gameObject.AddComponent<NetworkSceneManagerDefault>();

        var result = await runner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.AutoHostOrClient,
            SessionName = "Deathmatch",
            Scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex),
            SceneManager = sceneManager
        });

        if (!result.Ok)
        {
            Debug.LogError("Error al iniciar: " + result.ShutdownReason);
        }
        else
        {
            Debug.Log("Juego iniciado correctamente");
        }
    }
}