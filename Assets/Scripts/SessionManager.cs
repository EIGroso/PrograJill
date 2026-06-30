using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class SessionManager : MonoBehaviour
{
    [System.Serializable]
    public class SessionData
    {
        public string serverName;
        public string gameMode;
        public string mapName;
        public int actualPlayers;
        public int maxPlayers;
    }

    public Transform viewportContent;
    public GameObject sessionPrefab;
    public PhotonManager photonManager;

    public void UpdateSessionListOnCanvas(List<SessionData> sessions)
    {
        ClearContent();
        foreach (SessionData session in sessions)
        {
            GameObject entry = Instantiate(sessionPrefab, viewportContent);
            entry.GetComponent<SessionEntry>().SetInfo(
                session.serverName,
                session.gameMode,
                session.mapName,
                session.actualPlayers,
                session.maxPlayers,
                photonManager
            );
        }
        ForceLayoutRefresh();
    }

    public void UpdateSessionListOnCanvas(List<SessionInfo> sessions)
    {
        ClearContent();
        foreach (SessionInfo session in sessions)
        {
            string gameMode = "N/A";
            string mapName  = "N/A";

            if (session.Properties != null)
            {
                if (session.Properties.TryGetValue("gm", out SessionProperty gmProp))
                    gameMode = (string)gmProp;

                if (session.Properties.TryGetValue("map", out SessionProperty mapProp))
                    mapName = (string)mapProp;
            }

            GameObject entry = Instantiate(sessionPrefab, viewportContent);
            entry.GetComponent<SessionEntry>().SetInfo(
                session.Name,
                gameMode,
                mapName,
                session.PlayerCount,
                session.MaxPlayers,
                photonManager
            );
        }
        ForceLayoutRefresh();
    }

    void ClearContent()
    {
        for (int i = viewportContent.childCount - 1; i >= 0; i--)
            DestroyImmediate(viewportContent.GetChild(i).gameObject);
    }

    void ForceLayoutRefresh()
    {
        Canvas.ForceUpdateCanvases();
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(viewportContent.GetComponent<RectTransform>());
    }
}
