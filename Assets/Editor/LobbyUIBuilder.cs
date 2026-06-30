using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using UnityEditor.Events;
using UnityEngine.Events;

public static class LobbyUIBuilder
{
    static Color bg        = new Color(0.05f, 0.06f, 0.07f, 1f);
    static Color panel     = new Color(0.08f, 0.09f, 0.11f, 0.97f);
    static Color accent    = new Color(0.83f, 0.69f, 0.22f, 1f);
    static Color accentDim = new Color(0.83f, 0.69f, 0.22f, 0.15f);
    static Color white     = Color.white;
    static Color grey      = new Color(0.55f, 0.57f, 0.60f, 1f);
    static Color red       = new Color(0.90f, 0.20f, 0.15f, 1f);
    static Color dark      = new Color(0.03f, 0.04f, 0.05f, 1f);
    static Color btnDark   = new Color(0.10f, 0.12f, 0.14f, 1f);
    static Color btnRed    = new Color(0.12f, 0.06f, 0.06f, 1f);
    static Color redText   = new Color(0.90f, 0.40f, 0.35f, 1f);
    static Color inputBg   = new Color(0.06f, 0.07f, 0.09f, 1f);

public static void Build()
    {
        GameObject existing = GameObject.Find("ServerLobbyCanvas");
        if (existing != null) Object.DestroyImmediate(existing);

        GameObject mgrExisting = GameObject.Find("ServerLobbyManager");
        if (mgrExisting != null) Object.DestroyImmediate(mgrExisting);

        EnsureEventSystem();

        GameObject canvasGo = BuildCanvas();
        Transform canvasT = canvasGo.transform;

        BuildBackground(canvasT);

        GameObject mgrGo = new GameObject("ServerLobbyManager");
        ServerMenuManager mgr = mgrGo.AddComponent<ServerMenuManager>();

        GameObject titlePanel  = BuildTitlePanel(canvasT, mgr);
        GameObject listPanel   = BuildServerListPanel(canvasT, out Transform content, out TextMeshProUGUI emptyTxt,
                                                      out Button createBtn, out Button joinBtn, out Button backBtn);
        GameObject createPanel = BuildCreatePanel(canvasT, out TMP_InputField createInput, out Slider slider,
                                                  out TextMeshProUGUI sliderLabel, out Toggle privToggle,
                                                  out TextMeshProUGUI createError, out Button confirmCreateBtn, out Button createBackBtn,
                                                  out Button randomNameBtn);
        GameObject joinPanel   = BuildJoinPanel(canvasT, out TMP_InputField joinInput,
                                                out TextMeshProUGUI joinError, out Button joinConfirmBtn, out Button joinBackBtn);

        GameObject rowPrefab          = BuildAndSaveRowPrefab();
        GameObject sessionEntryPrefab = BuildAndSaveSessionEntryPrefab();

        PhotonManager photonMgr = mgrGo.AddComponent<PhotonManager>();

        SessionManager sessMgr = mgrGo.AddComponent<SessionManager>();
        sessMgr.viewportContent = content;
        sessMgr.sessionPrefab   = sessionEntryPrefab;
        sessMgr.photonManager   = photonMgr;
        photonMgr.sessionManager = sessMgr;

        mgr.titlePanel        = titlePanel;
        mgr.serverListPanel   = listPanel;
        mgr.createGamePanel   = createPanel;
        mgr.joinGamePanel     = joinPanel;
        mgr.serverListContent = content;
        mgr.serverRowPrefab   = rowPrefab;
        mgr.emptyListText     = emptyTxt;
        mgr.createNameInput   = createInput;
        mgr.playerCountSlider = slider;
        mgr.playerCountLabel  = sliderLabel;
        mgr.privateToggle     = privToggle;
        mgr.createErrorText   = createError;
        mgr.joinNameInput     = joinInput;
        mgr.joinErrorText     = joinError;
        mgr.sessionManager    = sessMgr;

        UnityEventTools.AddVoidPersistentListener(createBtn.onClick,        mgr.OpenCreateGamePanel);
        UnityEventTools.AddVoidPersistentListener(joinBtn.onClick,          mgr.OpenJoinGamePanel);
        UnityEventTools.AddVoidPersistentListener(backBtn.onClick,          mgr.BackToMainMenu);
        UnityEventTools.AddVoidPersistentListener(randomNameBtn.onClick,    mgr.StartRandomGame);
        UnityEventTools.AddVoidPersistentListener(confirmCreateBtn.onClick, mgr.ConfirmCreateGame);
        UnityEventTools.AddVoidPersistentListener(createBackBtn.onClick,    mgr.ShowServerList);
        UnityEventTools.AddVoidPersistentListener(joinConfirmBtn.onClick,   mgr.ConfirmJoinGame);
        UnityEventTools.AddVoidPersistentListener(joinBackBtn.onClick,      mgr.ShowServerList);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("[LobbyUIBuilder] Lobby UI construido y conectado.");
    }

    static void EnsureEventSystem()
    {
        if (GameObject.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null) return;
        GameObject esGo = new GameObject("EventSystem");
        esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
        esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    static GameObject BuildCanvas()
    {
        GameObject go = new GameObject("ServerLobbyCanvas");
        Canvas c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 10;
        CanvasScaler cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static void BuildBackground(Transform parent)
    {
        GameObject bgGo = CreateImage("Background", parent, bg, false);
        SetFill(bgGo);
        GameObject stripes = CreateImage("BgAccentStripes", bgGo.transform, new Color(0.83f, 0.69f, 0.22f, 0.04f), false);
        SetFill(stripes);
        GameObject warningBar = CreateImage("WarningBar", parent, new Color(0.83f, 0.69f, 0.22f, 0.08f), false);
        RectTransform wbR = warningBar.GetComponent<RectTransform>();
        wbR.anchorMin = new Vector2(0, 1); wbR.anchorMax = new Vector2(1, 1);
        wbR.pivot = new Vector2(0.5f, 1); wbR.sizeDelta = new Vector2(0, 36);
        TextMeshProUGUI wbTxt = CreateText("WBText", warningBar.transform, "// SISTEMA SEGURO  —  ACCESO AUTORIZADO  //  RED TACTICA v2.4.1", 11, accent, FontStyles.Bold, TextAlignmentOptions.Center);
        SetFill(wbTxt.gameObject);
    }

static GameObject BuildServerListPanel(Transform parent,
        out Transform content, out TextMeshProUGUI emptyTxt,
        out Button createBtn, out Button joinBtn, out Button backBtn)
    {
        GameObject panelGo = CreatePanel("ServerListPanel", parent, 960, 680);

        GameObject header = CreateImage("Header", panelGo.transform, dark, false);
        RectTransform hR = header.GetComponent<RectTransform>();
        hR.anchorMin = new Vector2(0, 1); hR.anchorMax = new Vector2(1, 1);
        hR.pivot = new Vector2(0.5f, 1); hR.sizeDelta = new Vector2(-4, 70); hR.anchoredPosition = new Vector2(0, -2);

        TextMeshProUGUI tacLabel = CreateText("TacLabel", header.transform, "// CLASIFICADO //", 10, accent, FontStyles.Bold, TextAlignmentOptions.Left);
        RectTransform tlR = tacLabel.GetComponent<RectTransform>();
        tlR.anchorMin = new Vector2(0, 0.5f); tlR.anchorMax = new Vector2(0, 0.5f);
        tlR.pivot = new Vector2(0, 0.5f); tlR.sizeDelta = new Vector2(160, 20); tlR.anchoredPosition = new Vector2(16, 10);

        TextMeshProUGUI title = CreateText("TitleText", header.transform, "LISTA DE SERVIDORES", 26, white, FontStyles.Bold, TextAlignmentOptions.Center);
        SetFill(title.gameObject);

        TextMeshProUGUI regionLabel = CreateText("RegionLabel", header.transform, "REGION: GLOBAL", 10, grey, FontStyles.Normal, TextAlignmentOptions.Right);
        RectTransform rlR = regionLabel.GetComponent<RectTransform>();
        rlR.anchorMin = new Vector2(1, 0.5f); rlR.anchorMax = new Vector2(1, 0.5f);
        rlR.pivot = new Vector2(1, 0.5f); rlR.sizeDelta = new Vector2(160, 20); rlR.anchoredPosition = new Vector2(-16, 10);

        CreateHDivider(panelGo.transform, -70);

        GameObject colHeader = CreateImage("ColumnHeader", panelGo.transform, new Color(0.10f, 0.12f, 0.14f, 1f), false);
        RectTransform chR = colHeader.GetComponent<RectTransform>();
        chR.anchorMin = new Vector2(0, 1); chR.anchorMax = new Vector2(1, 1);
        chR.pivot = new Vector2(0.5f, 1); chR.sizeDelta = new Vector2(-4, 30); chR.anchoredPosition = new Vector2(0, -71);
        CreateColumnLabel("COL_Name",    colHeader.transform, "NOMBRE DE PARTIDA", 0f,    0.35f, 16f, 0f);
        CreateColumnLabel("COL_Map",     colHeader.transform, "MAPA",              0.35f, 0.55f, 0f,  0f);
        CreateColumnLabel("COL_Mode",    colHeader.transform, "MODO DE JUEGO",     0.55f, 0.70f, 0f,  0f);
        CreateColumnLabel("COL_Players", colHeader.transform, "JUGADORES",         0.70f, 0.82f, 0f,  0f);
        CreateColumnLabel("COL_Action",  colHeader.transform, "ACCION",            0.82f, 1f,    0f,  -8f);

        GameObject scrollGo = new GameObject("ServerScrollView", typeof(RectTransform));
        scrollGo.transform.SetParent(panelGo.transform, false);
        RectTransform scrollR = scrollGo.GetComponent<RectTransform>();
        scrollR.anchorMin = Vector2.zero; scrollR.anchorMax = Vector2.one;
        scrollR.offsetMin = new Vector2(2, 70); scrollR.offsetMax = new Vector2(-2, -102);

        ScrollRect scrollRect = scrollGo.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.scrollSensitivity = 30;

        GameObject viewportGo = new GameObject("Viewport", typeof(RectTransform));
        viewportGo.transform.SetParent(scrollGo.transform, false);
        SetFill(viewportGo);
        viewportGo.AddComponent<RectMask2D>();
        scrollRect.viewport = viewportGo.GetComponent<RectTransform>();

        GameObject contentGo = new GameObject("Content", typeof(RectTransform));
        contentGo.transform.SetParent(viewportGo.transform, false);
        RectTransform contentR = contentGo.GetComponent<RectTransform>();
        contentR.anchorMin = new Vector2(0, 1); contentR.anchorMax = new Vector2(1, 1);
        contentR.pivot = new Vector2(0.5f, 1); contentR.offsetMin = Vector2.zero; contentR.offsetMax = Vector2.zero;
        VerticalLayoutGroup vlg = contentGo.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 2;
        vlg.childControlWidth = true; vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
        ContentSizeFitter csf = contentGo.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scrollRect.content = contentR;
        content = contentGo.transform;

        GameObject emptyGo = new GameObject("EmptyListText", typeof(RectTransform));
        emptyGo.transform.SetParent(scrollGo.transform, false);
        SetFill(emptyGo);
        emptyTxt = emptyGo.AddComponent<TextMeshProUGUI>();
        emptyTxt.text = "NO HAY SERVIDORES DISPONIBLES";
        emptyTxt.fontSize = 18;
        emptyTxt.color = grey;
        emptyTxt.fontStyle = FontStyles.Bold;
        emptyTxt.alignment = TextAlignmentOptions.Center;
        emptyTxt.raycastTarget = false;

        GameObject btnBar = CreateImage("ButtonBar", panelGo.transform, dark, false);
        RectTransform bbR = btnBar.GetComponent<RectTransform>();
        bbR.anchorMin = new Vector2(0, 0); bbR.anchorMax = new Vector2(1, 0);
        bbR.pivot = new Vector2(0.5f, 0);
        bbR.offsetMin = new Vector2(2, 2); bbR.offsetMax = new Vector2(-2, 70);
        HorizontalLayoutGroup hlg = btnBar.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8; hlg.padding = new RectOffset(12, 12, 10, 10);
        hlg.childControlWidth = true; hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

        GameObject createBtnGo = CreateButton("CreateButton", btnBar.transform, "[ CREAR PARTIDA ]",    btnDark, accent, 15);
        GameObject joinBtnGo   = CreateButton("JoinButton",   btnBar.transform, "[ UNIRSE A PARTIDA ]", btnDark, accent, 15);
        GameObject backBtnGo   = CreateButton("BackButton",   btnBar.transform, "[ REGRESAR ]",         btnRed,  redText, 15);
        createBtn = createBtnGo.GetComponent<Button>();
        joinBtn   = joinBtnGo.GetComponent<Button>();
        backBtn   = backBtnGo.GetComponent<Button>();

        return panelGo;
    }

    static GameObject BuildCreatePanel(Transform parent,
        out TMP_InputField nameInput, out Slider playerSlider, out TextMeshProUGUI sliderLabel,
        out Toggle privToggle, out TextMeshProUGUI errorText,
        out Button confirmBtn, out Button backBtn, out Button randomNameBtn)
    {
        GameObject panelGo = CreatePanel("CreateGamePanel", parent, 600, 520);

        GameObject header = CreateImage("Header", panelGo.transform, dark, false);
        RectTransform hR = header.GetComponent<RectTransform>();
        hR.anchorMin = new Vector2(0, 1); hR.anchorMax = new Vector2(1, 1);
        hR.pivot = new Vector2(0.5f, 1); hR.sizeDelta = new Vector2(-4, 60); hR.anchoredPosition = new Vector2(0, -2);
        TextMeshProUGUI titleTxt = CreateText("TitleText", header.transform, "CREAR PARTIDA", 22, white, FontStyles.Bold, TextAlignmentOptions.Center);
        SetFill(titleTxt.gameObject);

        GameObject body = new GameObject("Body", typeof(RectTransform));
        body.transform.SetParent(panelGo.transform, false);
        RectTransform bodyR = body.GetComponent<RectTransform>();
        bodyR.anchorMin = new Vector2(0, 0); bodyR.anchorMax = new Vector2(1, 1);
        bodyR.offsetMin = new Vector2(28, 78); bodyR.offsetMax = new Vector2(-28, -70);
        VerticalLayoutGroup vlg = body.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 14; vlg.childControlWidth = true; vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

        AddFieldLabel(body.transform, "NOMBRE DE LA PARTIDA");

        GameObject nameRow = new GameObject("NameRow", typeof(RectTransform));
        nameRow.transform.SetParent(body.transform, false);
        LayoutElement nameRowLE = nameRow.AddComponent<LayoutElement>();
        nameRowLE.preferredHeight = 42;
        HorizontalLayoutGroup nameRowHLG = nameRow.AddComponent<HorizontalLayoutGroup>();
        nameRowHLG.spacing = 6; nameRowHLG.childControlWidth = true; nameRowHLG.childControlHeight = true;
        nameRowHLG.childForceExpandWidth = true; nameRowHLG.childForceExpandHeight = true;

        nameInput = BuildInputField("GameNameInput", nameRow.transform, "Ingresa el nombre de la partida...", 42);
        LayoutElement inputLE = nameInput.gameObject.AddComponent<LayoutElement>();
        inputLE.flexibleWidth = 1f;

        GameObject randBtnGo = CreateButton("RandomNameBtn", nameRow.transform, "[ ? ]", btnDark, accent, 14);
        LayoutElement randLE = randBtnGo.AddComponent<LayoutElement>();
        randLE.preferredWidth = 48; randLE.flexibleWidth = 0;
        randomNameBtn = randBtnGo.GetComponent<Button>();

        AddFieldLabel(body.transform, "NUMERO DE JUGADORES");
        BuildSliderRow(body.transform, out playerSlider, out sliderLabel);

        BuildPrivacyRow(body.transform, out privToggle);

        TextMeshProUGUI errTxt = CreateText("CreateErrorText", panelGo.transform, "DATOS FALTANTES O INCOMPLETOS", 13, red, FontStyles.Bold, TextAlignmentOptions.Center);
        RectTransform errR = errTxt.GetComponent<RectTransform>();
        errR.anchorMin = new Vector2(0, 0); errR.anchorMax = new Vector2(1, 0);
        errR.pivot = new Vector2(0.5f, 0); errR.sizeDelta = new Vector2(-28, 24); errR.anchoredPosition = new Vector2(0, 74);
        errTxt.gameObject.SetActive(false);
        errorText = errTxt;

        GameObject btnBar = CreateImage("ButtonBar", panelGo.transform, dark, false);
        RectTransform bbR = btnBar.GetComponent<RectTransform>();
        bbR.anchorMin = new Vector2(0, 0); bbR.anchorMax = new Vector2(1, 0);
        bbR.pivot = new Vector2(0.5f, 0);
        bbR.offsetMin = new Vector2(2, 2); bbR.offsetMax = new Vector2(-2, 68);
        HorizontalLayoutGroup hlg = btnBar.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8; hlg.padding = new RectOffset(12, 12, 10, 10);
        hlg.childControlWidth = true; hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;
        confirmBtn = CreateButton("ConfirmCreateBtn", btnBar.transform, "[ CREAR PARTIDA ]", btnDark, accent, 15).GetComponent<Button>();
        backBtn    = CreateButton("BackButton",       btnBar.transform, "[ REGRESAR ]",      btnRed,  redText, 15).GetComponent<Button>();

        panelGo.SetActive(false);
        return panelGo;
    }

    static GameObject BuildJoinPanel(Transform parent,
        out TMP_InputField joinInput, out TextMeshProUGUI errorText,
        out Button joinConfirmBtn, out Button backBtn)
    {
        GameObject panelGo = CreatePanel("JoinGamePanel", parent, 540, 320);

        GameObject header = CreateImage("Header", panelGo.transform, dark, false);
        RectTransform hR = header.GetComponent<RectTransform>();
        hR.anchorMin = new Vector2(0, 1); hR.anchorMax = new Vector2(1, 1);
        hR.pivot = new Vector2(0.5f, 1); hR.sizeDelta = new Vector2(-4, 60); hR.anchoredPosition = new Vector2(0, -2);
        TextMeshProUGUI titleTxt = CreateText("TitleText", header.transform, "UNIRSE A PARTIDA", 22, white, FontStyles.Bold, TextAlignmentOptions.Center);
        SetFill(titleTxt.gameObject);

        GameObject body = new GameObject("Body", typeof(RectTransform));
        body.transform.SetParent(panelGo.transform, false);
        RectTransform bodyR = body.GetComponent<RectTransform>();
        bodyR.anchorMin = new Vector2(0, 0); bodyR.anchorMax = new Vector2(1, 1);
        bodyR.offsetMin = new Vector2(28, 78); bodyR.offsetMax = new Vector2(-28, -68);
        VerticalLayoutGroup vlg = body.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 14; vlg.childControlWidth = true; vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

        AddFieldLabel(body.transform, "NOMBRE DE LA PARTIDA");
        joinInput = BuildInputField("JoinNameInput", body.transform, "Ingresa el nombre exacto de la partida...", 42);

        TextMeshProUGUI errTxt = CreateText("JoinErrorText", panelGo.transform, "NO SE ENCUENTRA LA PARTIDA", 13, red, FontStyles.Bold, TextAlignmentOptions.Center);
        RectTransform errR = errTxt.GetComponent<RectTransform>();
        errR.anchorMin = new Vector2(0, 0); errR.anchorMax = new Vector2(1, 0);
        errR.pivot = new Vector2(0.5f, 0); errR.sizeDelta = new Vector2(-28, 24); errR.anchoredPosition = new Vector2(0, 74);
        errTxt.gameObject.SetActive(false);
        errorText = errTxt;

        GameObject btnBar = CreateImage("ButtonBar", panelGo.transform, dark, false);
        RectTransform bbR = btnBar.GetComponent<RectTransform>();
        bbR.anchorMin = new Vector2(0, 0); bbR.anchorMax = new Vector2(1, 0);
        bbR.pivot = new Vector2(0.5f, 0);
        bbR.offsetMin = new Vector2(2, 2); bbR.offsetMax = new Vector2(-2, 68);
        HorizontalLayoutGroup hlg = btnBar.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8; hlg.padding = new RectOffset(12, 12, 10, 10);
        hlg.childControlWidth = true; hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;
        joinConfirmBtn = CreateButton("JoinConfirmBtn", btnBar.transform, "[ UNIRSE ]",  btnDark, accent, 15).GetComponent<Button>();
        backBtn        = CreateButton("BackButton",     btnBar.transform, "[ REGRESAR ]", btnRed,  redText, 15).GetComponent<Button>();

        panelGo.SetActive(false);
        return panelGo;
    }

    static GameObject BuildAndSaveRowPrefab()
    {
        string folder = "Assets/Prefabs";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        GameObject row = CreateImage("ServerRowItem", null, new Color(0.08f, 0.10f, 0.12f, 0.9f), true);
        row.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 46);

        GameObject accentBar = CreateImage("AccentBar", row.transform, accent, false);
        RectTransform abR = accentBar.GetComponent<RectTransform>();
        abR.anchorMin = new Vector2(0, 0); abR.anchorMax = new Vector2(0, 1);
        abR.pivot = new Vector2(0, 0.5f); abR.sizeDelta = new Vector2(3, 0);

        TextMeshProUGUI nameT = CreateText("ServerNameText", row.transform, "NOMBRE SERVIDOR", 14, white, FontStyles.Bold, TextAlignmentOptions.Left);
        RectTransform nR = nameT.GetComponent<RectTransform>();
        nR.anchorMin = new Vector2(0, 0); nR.anchorMax = new Vector2(0.45f, 1);
        nR.offsetMin = new Vector2(14, 0); nR.offsetMax = Vector2.zero;

        TextMeshProUGUI capT = CreateText("MaxPlayersText", row.transform, "CAP: 8", 13, grey, FontStyles.Normal, TextAlignmentOptions.Center);
        RectTransform cR = capT.GetComponent<RectTransform>();
        cR.anchorMin = new Vector2(0.45f, 0); cR.anchorMax = new Vector2(0.65f, 1);
        cR.offsetMin = Vector2.zero; cR.offsetMax = Vector2.zero;

        TextMeshProUGUI typeT = CreateText("TypeText", row.transform, "PUBLICO", 13, grey, FontStyles.Normal, TextAlignmentOptions.Center);
        RectTransform tR = typeT.GetComponent<RectTransform>();
        tR.anchorMin = new Vector2(0.65f, 0); tR.anchorMax = new Vector2(0.82f, 1);
        tR.offsetMin = Vector2.zero; tR.offsetMax = Vector2.zero;

        TextMeshProUGUI statusT = CreateText("StatusText", row.transform, "DISPONIBLE", 13, new Color(0.29f, 0.69f, 0.31f, 1f), FontStyles.Bold, TextAlignmentOptions.Center);
        RectTransform sR = statusT.GetComponent<RectTransform>();
        sR.anchorMin = new Vector2(0.82f, 0); sR.anchorMax = new Vector2(1f, 1);
        sR.offsetMin = Vector2.zero; sR.offsetMax = new Vector2(-8, 0);

        ServerRowItem rowScript = row.AddComponent<ServerRowItem>();
        rowScript.serverNameText = nameT;
        rowScript.maxPlayersText = capT;
        rowScript.typeText       = typeT;
        rowScript.statusText     = statusT;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(row, folder + "/ServerRowItem.prefab");
        Object.DestroyImmediate(row);
        return prefab;
    }

    static GameObject BuildAndSaveSessionEntryPrefab()
    {
        string folder = "Assets/Prefabs";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        GameObject entry = CreateImage("SessionEntry", null, new Color(0.08f, 0.10f, 0.12f, 0.9f), true);
        entry.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 46);

        GameObject accentBar = CreateImage("AccentBar", entry.transform, accent, false);
        RectTransform abR = accentBar.GetComponent<RectTransform>();
        abR.anchorMin = new Vector2(0, 0); abR.anchorMax = new Vector2(0, 1);
        abR.pivot = new Vector2(0, 0.5f); abR.sizeDelta = new Vector2(3, 0);

        TextMeshProUGUI nameT = CreateText("ServerNameText", entry.transform, "NOMBRE SERVIDOR", 13, white, FontStyles.Bold, TextAlignmentOptions.Left);
        RectTransform nR = nameT.GetComponent<RectTransform>();
        nR.anchorMin = new Vector2(0f, 0f); nR.anchorMax = new Vector2(0.35f, 1f);
        nR.offsetMin = new Vector2(14, 0); nR.offsetMax = Vector2.zero;

        TextMeshProUGUI mapT = CreateText("MapNameText", entry.transform, "Mapa: Desconocido", 12, grey, FontStyles.Normal, TextAlignmentOptions.Center);
        RectTransform mapR = mapT.GetComponent<RectTransform>();
        mapR.anchorMin = new Vector2(0.35f, 0f); mapR.anchorMax = new Vector2(0.55f, 1f);
        mapR.offsetMin = Vector2.zero; mapR.offsetMax = Vector2.zero;

        TextMeshProUGUI modeT = CreateText("GameModeText", entry.transform, "Tipo: Aleatorio", 12, accent, FontStyles.Bold, TextAlignmentOptions.Center);
        RectTransform modeR = modeT.GetComponent<RectTransform>();
        modeR.anchorMin = new Vector2(0.55f, 0f); modeR.anchorMax = new Vector2(0.70f, 1f);
        modeR.offsetMin = Vector2.zero; modeR.offsetMax = Vector2.zero;

        TextMeshProUGUI playersT = CreateText("PlayersText", entry.transform, "Jugadores: 0/0", 12, grey, FontStyles.Normal, TextAlignmentOptions.Center);
        RectTransform pR = playersT.GetComponent<RectTransform>();
        pR.anchorMin = new Vector2(0.70f, 0f); pR.anchorMax = new Vector2(0.82f, 1f);
        pR.offsetMin = Vector2.zero; pR.offsetMax = Vector2.zero;

        GameObject joinBtnGo = CreateButton("JoinButton", entry.transform, "UNIRSE", btnDark, accent, 12);
        RectTransform jR = joinBtnGo.GetComponent<RectTransform>();
        jR.anchorMin = new Vector2(0.82f, 0.12f); jR.anchorMax = new Vector2(1f, 0.88f);
        jR.offsetMin = new Vector2(4, 0); jR.offsetMax = new Vector2(-8, 0);
        Button joinBtn = joinBtnGo.GetComponent<Button>();

        SessionEntry entryScript = entry.AddComponent<SessionEntry>();
        entryScript.serverNameText = nameT;
        entryScript.mapNameText    = mapT;
        entryScript.gameModeText   = modeT;
        entryScript.playersText    = playersT;
        entryScript.joinButton     = joinBtn;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(entry, folder + "/SessionEntry.prefab");
        Object.DestroyImmediate(entry);
        return prefab;
    }

    static GameObject CreatePanel(string name, Transform parent, float w, float h)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        if (parent != null) go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = panel;
        img.raycastTarget = false;
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = accent;
        outline.effectDistance = new Vector2(2, -2);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(w, h);
        return go;
    }

    static GameObject CreateImage(string name, Transform parent, Color c, bool raycast)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        if (parent != null) go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = c;
        img.raycastTarget = raycast;
        return go;
    }

    static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Color c, FontStyles style, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        if (parent != null) go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = c;
        t.fontStyle = style; t.alignment = align; t.raycastTarget = false;
        return t;
    }

    static GameObject CreateButton(string name, Transform parent, string label, Color bgCol, Color textCol, float fontSize)
    {
        GameObject go = CreateImage(name, parent, bgCol, true);
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = accent; outline.effectDistance = new Vector2(1, -1);
        TextMeshProUGUI txt = CreateText("Label", go.transform, label, fontSize, textCol, FontStyles.Bold, TextAlignmentOptions.Center);
        SetFill(txt.gameObject);
        go.AddComponent<Button>();
        return go;
    }

    static TMP_InputField BuildInputField(string name, Transform parent, string placeholder, float height)
    {
        GameObject go = CreateImage(name, parent, inputBg, true);
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = accent; outline.effectDistance = new Vector2(1, -1);
        RectTransform goR = go.GetComponent<RectTransform>();
        goR.sizeDelta = new Vector2(0, height);

        GameObject textArea = new GameObject("Text Area", typeof(RectTransform));
        textArea.transform.SetParent(go.transform, false);
        RectTransform taR = textArea.GetComponent<RectTransform>();
        taR.anchorMin = Vector2.zero; taR.anchorMax = Vector2.one;
        taR.offsetMin = new Vector2(10, 4); taR.offsetMax = new Vector2(-10, -4);
        textArea.AddComponent<RectMask2D>();

        TextMeshProUGUI phTxt = CreateText("Placeholder", textArea.transform, placeholder, 14, grey, FontStyles.Italic, TextAlignmentOptions.MidlineLeft);
        SetFill(phTxt.gameObject);

        TextMeshProUGUI inputTxt = CreateText("Text", textArea.transform, string.Empty, 14, white, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
        SetFill(inputTxt.gameObject);

        TMP_InputField field = go.AddComponent<TMP_InputField>();
        field.textViewport = taR;
        field.textComponent = inputTxt;
        field.placeholder = phTxt;
        field.caretColor = accent;
        return field;
    }

    static void BuildSliderRow(Transform parent, out Slider slider, out TextMeshProUGUI countLabel)
    {
        GameObject row = new GameObject("SliderRow", typeof(RectTransform));
        row.transform.SetParent(parent, false);
        row.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 34);
        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 12; hlg.childControlWidth = true; hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

        GameObject slGo = new GameObject("PlayerCountSlider", typeof(RectTransform));
        slGo.transform.SetParent(row.transform, false);
        slGo.AddComponent<LayoutElement>().flexibleWidth = 1;

        GameObject slBg = CreateImage("Background", slGo.transform, inputBg, true);
        SetFill(slBg);

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(slGo.transform, false);
        RectTransform faR = fillArea.GetComponent<RectTransform>();
        faR.anchorMin = new Vector2(0, 0.25f); faR.anchorMax = new Vector2(1, 0.75f);
        faR.offsetMin = Vector2.zero; faR.offsetMax = new Vector2(-10, 0);
        GameObject fillImg = CreateImage("Fill", fillArea.transform, accent, false);
        SetFill(fillImg);

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(slGo.transform, false);
        SetFill(handleArea);
        GameObject handle = CreateImage("Handle", handleArea.transform, white, true);
        handle.GetComponent<RectTransform>().sizeDelta = new Vector2(18, 18);

        slider = slGo.AddComponent<Slider>();
        slider.fillRect = fillImg.GetComponent<RectTransform>();
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 2; slider.maxValue = 10; slider.value = 8; slider.wholeNumbers = true;

        TextMeshProUGUI lbl = CreateText("PlayerCountLabel", row.transform, "8", 16, white, FontStyles.Bold, TextAlignmentOptions.Center);
        LayoutElement lblLE = lbl.gameObject.AddComponent<LayoutElement>();
        lblLE.minWidth = 40; lblLE.flexibleWidth = 0;
        countLabel = lbl;
    }

    static void BuildPrivacyRow(Transform parent, out Toggle toggle)
    {
        GameObject row = new GameObject("PrivacyRow", typeof(RectTransform));
        row.transform.SetParent(parent, false);
        row.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 36);
        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 12; hlg.childControlWidth = false; hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;

        GameObject togGo = new GameObject("PrivateToggle", typeof(RectTransform));
        togGo.transform.SetParent(row.transform, false);
        togGo.GetComponent<RectTransform>().sizeDelta = new Vector2(36, 36);

        GameObject togBg = CreateImage("Background", togGo.transform, inputBg, true);
        SetFill(togBg);
        Outline togOutline = togBg.AddComponent<Outline>();
        togOutline.effectColor = accent; togOutline.effectDistance = new Vector2(1, -1);

        GameObject checkmark = CreateImage("Checkmark", togBg.transform, accent, false);
        RectTransform cmR = checkmark.GetComponent<RectTransform>();
        cmR.anchorMin = new Vector2(0.15f, 0.15f); cmR.anchorMax = new Vector2(0.85f, 0.85f);
        cmR.offsetMin = Vector2.zero; cmR.offsetMax = Vector2.zero;

        toggle = togGo.AddComponent<Toggle>();
        toggle.targetGraphic = togBg.GetComponent<Image>();
        toggle.graphic = checkmark.GetComponent<Image>();
        toggle.isOn = false;

        TextMeshProUGUI lbl = CreateText("PrivateLabel", row.transform, "PARTIDA PRIVADA", 14, white, FontStyles.Bold, TextAlignmentOptions.Left);
        lbl.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 36);
    }

    static void AddFieldLabel(Transform parent, string text)
    {
        TextMeshProUGUI lbl = CreateText(text + "_Label", parent, text, 12, accent, FontStyles.Bold, TextAlignmentOptions.Left);
        lbl.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 18);
    }

    static void CreateColumnLabel(string name, Transform parent, string text, float xMin, float xMax, float offsetLeft, float offsetRight)
    {
        TextAlignmentOptions align = xMin == 0f ? TextAlignmentOptions.Left : TextAlignmentOptions.Center;
        TextMeshProUGUI t = CreateText(name, parent, text, 11, accent, FontStyles.Bold, align);
        RectTransform r = t.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(xMin, 0); r.anchorMax = new Vector2(xMax, 1);
        r.offsetMin = new Vector2(offsetLeft, 0); r.offsetMax = new Vector2(offsetRight, 0);
    }

    static void CreateHDivider(Transform parent, float yPos)
    {
        GameObject go = CreateImage("HeaderDivider", parent, accent, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1);
        r.pivot = new Vector2(0.5f, 1); r.sizeDelta = new Vector2(-4, 1);
        r.anchoredPosition = new Vector2(0, yPos);
    }

    static void SetFill(GameObject go)
    {
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
    }


static GameObject BuildTitlePanel(Transform parent, ServerMenuManager mgr)
    {
        GameObject panelGo = new GameObject("TitlePanel", typeof(RectTransform));
        panelGo.transform.SetParent(parent, false);
        SetFill(panelGo);

        GameObject bgDark = CreateImage("TitleBg", panelGo.transform, new Color(0.03f, 0.04f, 0.05f, 0.96f), false);
        SetFill(bgDark);

        GameObject topLine = CreateImage("TopAccentLine", panelGo.transform, accent, false);
        RectTransform tlR = topLine.GetComponent<RectTransform>();
        tlR.anchorMin = new Vector2(0, 1); tlR.anchorMax = new Vector2(1, 1);
        tlR.pivot = new Vector2(0.5f, 1); tlR.sizeDelta = new Vector2(0, 3);

        GameObject botLine = CreateImage("BotAccentLine", panelGo.transform, accent, false);
        RectTransform blR = botLine.GetComponent<RectTransform>();
        blR.anchorMin = new Vector2(0, 0); blR.anchorMax = new Vector2(1, 0);
        blR.pivot = new Vector2(0.5f, 0); blR.sizeDelta = new Vector2(0, 3);

        TextMeshProUGUI tacTop = CreateText("TacTopLabel", panelGo.transform, "// CLASIFICADO — USO RESTRINGIDO //", 12, accent, FontStyles.Bold, TextAlignmentOptions.Center);
        RectTransform ttR = tacTop.GetComponent<RectTransform>();
        ttR.anchorMin = new Vector2(0.1f, 0.72f); ttR.anchorMax = new Vector2(0.9f, 0.78f);
        ttR.offsetMin = Vector2.zero; ttR.offsetMax = Vector2.zero;

        TextMeshProUGUI titleTxt = CreateText("GameTitle", panelGo.transform, "BROTHER'S IN ARMS", 82, white, FontStyles.Bold, TextAlignmentOptions.Center);
        RectTransform tiR = titleTxt.GetComponent<RectTransform>();
        tiR.anchorMin = new Vector2(0.05f, 0.42f); tiR.anchorMax = new Vector2(0.95f, 0.72f);
        tiR.offsetMin = Vector2.zero; tiR.offsetMax = Vector2.zero;

        TextMeshProUGUI subtitleTxt = CreateText("Subtitle", panelGo.transform, "TACTICAL MULTIPLAYER", 18, accent, FontStyles.Bold, TextAlignmentOptions.Center);
        RectTransform stR = subtitleTxt.GetComponent<RectTransform>();
        stR.anchorMin = new Vector2(0.2f, 0.36f); stR.anchorMax = new Vector2(0.8f, 0.43f);
        stR.offsetMin = Vector2.zero; stR.offsetMax = Vector2.zero;

        GameObject divider = CreateImage("TitleDivider", panelGo.transform, accent, false);
        RectTransform divR = divider.GetComponent<RectTransform>();
        divR.anchorMin = new Vector2(0.3f, 0.345f); divR.anchorMax = new Vector2(0.7f, 0.348f);
        divR.offsetMin = Vector2.zero; divR.offsetMax = Vector2.zero;

        GameObject btnContainer = new GameObject("TitleButtons", typeof(RectTransform));
        btnContainer.transform.SetParent(panelGo.transform, false);
        RectTransform bcR = btnContainer.GetComponent<RectTransform>();
        bcR.anchorMin = new Vector2(0.3f, 0.14f); bcR.anchorMax = new Vector2(0.7f, 0.32f);
        bcR.offsetMin = Vector2.zero; bcR.offsetMax = Vector2.zero;
        VerticalLayoutGroup vlg = btnContainer.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 14;
        vlg.childControlWidth = true; vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = true;

        GameObject searchBtnGo = CreateButton("SearchGameButton", btnContainer.transform, "[ BUSCAR PARTIDA ]", new Color(0.10f, 0.12f, 0.14f, 1f), accent, 18);
        GameObject quitBtnGo  = CreateButton("QuitButton",        btnContainer.transform, "[ SALIR ]",          new Color(0.12f, 0.06f, 0.06f, 1f), new Color(0.90f, 0.40f, 0.35f, 1f), 18);

        UnityEventTools.AddVoidPersistentListener(searchBtnGo.GetComponent<Button>().onClick, mgr.OnSearchGame);
        UnityEventTools.AddVoidPersistentListener(quitBtnGo.GetComponent<Button>().onClick,  mgr.OnQuitGame);

        TextMeshProUGUI versionTxt = CreateText("VersionLabel", panelGo.transform, "BUILD 2.4.1 — ACCESO AUTORIZADO", 10, grey, FontStyles.Normal, TextAlignmentOptions.Center);
        RectTransform vR = versionTxt.GetComponent<RectTransform>();
        vR.anchorMin = new Vector2(0.2f, 0.06f); vR.anchorMax = new Vector2(0.8f, 0.11f);
        vR.offsetMin = Vector2.zero; vR.offsetMax = Vector2.zero;

        return panelGo;
    }
}
