using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

// Drives the three-page non-numeric VR summary dashboard (Session Overview, Communication Profile, Session Profile).
public class SummaryScreenController : MonoBehaviour
{
    public static SummaryScreenController Instance { get; private set; }

    [Header("Root Panel")]
    public GameObject rootScreenObject;

    [Header("Overview & Stage Pages")]
    public GameObject page0Overview;
    public GameObject page1Dialogue;
    public GameObject page2Perineal;
    public GameObject page3Draping;
    public GameObject page4TableAndFinal;

    [Header("Universal Footer Navigation")]
    public Button buttonBack;
    public Button buttonOverview;
    public TMP_Text textPageIndicator;
    public Button buttonNext;
    public Button buttonRestart;
    public Button buttonMainMenu;
    public Button buttonExit;

    [Header("3-Page Non-Numeric VR Summary Dashboard")]
    public GameObject betaDashboardRoot;
    public TMP_Text betaHeaderTitleText;
    public TMP_Text betaHeaderPageIndicatorText;
    public Image betaToolsDroppedPillBg;
    public TMP_Text betaToolsDroppedPillText;
    public Image betaHeaderStatusPillBg;
    public TMP_Text betaHeaderStatusPillText;

    [Header("Page 1 of 3: Session Activity Overview")]
    public GameObject betaPage1Overview;
    public Image betaDialogueTierPillBg;
    public TMP_Text betaDialogueTierPillText;
    public TMP_Text betaDialogueSentenceText;
    public TMP_Text betaDialogueFeedbackText;
    public Image betaCottonPillBg;
    public TMP_Text betaCottonPillText;
    public TMP_Text betaPerinealBodyText;
    public Image betaDrapingTablePillBg;
    public TMP_Text betaDrapingTablePillText;
    public TMP_Text betaDrapingTableBodyText;

    [Header("Page 2 of 3: Communication Sub-Matrix Profile")]
    public GameObject betaPage2Communication;
    public TMP_Text betaP2StatementText;
    public Image[] betaP2ProfSegments = new Image[4];
    public TMP_Text betaP2ProfLabelText;
    public Image[] betaP2EmpSegments = new Image[4];
    public TMP_Text betaP2EmpLabelText;
    public Image[] betaP2ClarSegments = new Image[4];
    public TMP_Text betaP2ClarLabelText;
    public Image betaP2DebriefAccent;
    public TMP_Text betaP2ArchetypeHeaderText;
    public TMP_Text betaP2DebriefBodyText;

    [Header("Page 3 of 3: Session Profile (4-Pillar Matrix)")]
    public GameObject betaPage3Competency;
    public Image betaP3OverallAccent;
    public Image[] betaP3OverallSegments = new Image[4];
    public GameObject betaP3OverallCriticalChip;
    public Image betaP3OverallPillBg;
    public TMP_Text betaP3OverallPillText;
    public TMP_Text betaP3TakeawayText;
    public Image[] betaP3PillarAccents = new Image[4];
    public TMP_Text[] betaP3PillarTitleTexts = new TMP_Text[4];
    public GameObject[] betaP3PillarCriticalChips = new GameObject[4];
    public Image[] betaP3PillarPillBgs = new Image[4];
    public TMP_Text[] betaP3PillarPillTexts = new TMP_Text[4];
    public Image[] betaP3PillarSegments = new Image[16];
    public TMP_Text[] betaP3PillarFeedbackTexts = new TMP_Text[4];

    [Header("Disclaimer (every evaluation page + report.html)")]
    [TextArea(2, 5)]
    public string disclaimer = EvaluationDisclaimer.DefaultText;
    public TMP_Text disclaimerText;

    [Header("Page 0: Overall Summary Components")]
    public TMP_Text ovHeroScoreText;
    public Image ovCompetencyPillBg;
    public TMP_Text ovCompetencyPillText;
    public Image ovProgressFill;

    [Tooltip("Exact 4 stage buttons in order: 0=Dialogue, 1=Perineal Cleaning, 2=Draping, 3=Table Preparation")]
    public Button[] ovStageButtons = new Button[4];
    public Image[] ovStagePillBgs = new Image[4];
    public TMP_Text[] ovStagePillTexts = new TMP_Text[4];

    [Tooltip("Exact separated Stage 2 sub-rows (Perineal Cleaning)")]
    public TMP_Text ovPerinealWashSubText;
    public TMP_Text ovPerinealCottonSubText;

    [Tooltip("Exact separated Stage 3 sub-rows (Draping)")]
    public TMP_Text ovDrapeMotherSubText;
    public TMP_Text ovDrapeTableSubText;

    [Header("Page 0: Mistake Breakdown Ledger")]
    public TMP_Text ovCottonAffectedValueText;
    public TMP_Text ovCottonDeductionValueText;
    public GameObject[] ovToolRowObjects = new GameObject[4];
    public TMP_Text[] ovToolRowLabelTexts = new TMP_Text[4];
    public TMP_Text[] ovToolRowValueTexts = new TMP_Text[4];
    public TMP_Text ovToolHandlingNoteText;
    public TMP_Text ovToolDeductionValueText;
    public TMP_Text ovTotalDeductionsValueText;

    [Header("Page 0: Clinical Feedback & Drill-Down")]
    public TMP_Text ovFeedbackHeadingText;
    public TMP_Text ovFeedbackBodyText;
    public Button buttonOverviewDrillDown;

    [Header("Page 1: Dialogue & Decision-Making UI")]
    public TMP_Text p1OverallRatingText;
    public TMP_Text p1ArchetypeTitleText;
    public TMP_Text p1DebriefNotesText;
    public Image p1BarProfessionalism;
    public TMP_Text p1TextProfessionalism;
    public Image p1BarEmpathy;
    public TMP_Text p1TextEmpathy;
    public Image p1BarClarity;
    public TMP_Text p1TextClarity;
    public TMP_Text p1CritiquesListText;

    [Header("Page 2: Perineal Cleaning UI (Separated Cards)")]
    public TMP_Text p2StatusSummaryText;
    public TMP_Text p2MistakesListText;
    public TMP_Text p2WashCardText;
    public TMP_Text p2CottonCardText;

    [Header("Page 3: Draping UI (Separated Cards)")]
    public TMP_Text p3StatusSummaryText;
    public TMP_Text p3MistakesListText;
    public TMP_Text p3MotherCardText;
    public TMP_Text p3TableCardText;

    [Header("Page 4: Table Preparation UI")]
    public TMP_Text p4FinalScoreText;
    public TMP_Text p4OverallMistakesListText;
    public TMP_Text p4PlacementsCardText;
    public TMP_Text p4DropsCardText;

    [Header("Page 5: Decision Matrix (parallel score)")]
    public GameObject page5Matrix;
    public TMP_Text p5ScoresText;
    public RectTransform p5GridContainer;
    public Button p5SaveButton;
    public Button p5DontSaveButton;
    public TMP_Text p5SaveStatusText;

    [Header("Page 6+: Mistake Gallery")]
    public GameObject page6Gallery;
    public TMP_Text p6HeaderText;
    public GameObject[] p6Cards;
    public RawImage[] p6Thumbnails;
    public TMP_Text[] p6CardTexts;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pageFlipSound;

    private int currentPageIndex = 0;
    private const int OverviewPageIndex = 0;
    private const int DialoguePageIndex = 1;
    private const int PerinealPageIndex = 2;
    private const int DrapingPageIndex = 3;
    private const int TablePrepPageIndex = 4;
    private const int MatrixPageIndex = 5;
    private const int FirstGalleryPageIndex = 6;

    private int MinPageIndex => page0Overview != null ? OverviewPageIndex : DialoguePageIndex;
    private int TotalPages => page5Matrix == null ? TablePrepPageIndex + 1 : FirstGalleryPageIndex + GalleryPageCount;

    private static readonly string[] PageTitles = new string[6]
    {
        "Overall Simulation Assessment",
        "Stage 1: Dialogue & Clinical Decision-Making",
        "Stage 2: Perineal Cleaning Review",
        "Stage 3: Sterile Draping Review",
        "Stage 4: Table Preparation Review",
        "Decision Matrix Evaluation"
    };

    private DecisionMatrixResult matrixResult;
    private SummaryFeedbackReport feedbackReport;
    private int betaCurrentPageIndex = 0;
    private const int BetaTotalPages = 3;

    public int BetaCurrentPageIndex => betaCurrentPageIndex;
    public SummaryFeedbackReport LastFeedbackReport => feedbackReport;
    public DecisionMatrixResult LastMatrixResult => matrixResult;

    private bool IsBetaThreePageLayout =>
        betaDashboardRoot != null &&
        betaPage1Overview != null &&
        betaPage2Communication != null &&
        betaPage3Competency != null &&
        page0Overview == null &&
        page1Dialogue == null;

    private readonly List<Texture2D> loadedThumbnails = new List<Texture2D>();
    private readonly Dictionary<string, Texture2D> thumbnailCache = new Dictionary<string, Texture2D>();

    // Theme Palette (Dark Navy Clinical Tablet — 4-tier non-numeric semantic ramp)
    private static readonly Color ColGreenBright  = new Color(0.18f, 0.84f, 0.48f, 1f);
    private static readonly Color ColGreenPillBg  = new Color(0.06f, 0.24f, 0.16f, 0.96f);
    private static readonly Color ColAmberBright  = new Color(0.98f, 0.75f, 0.18f, 1f);
    private static readonly Color ColAmberPillBg  = new Color(0.28f, 0.20f, 0.05f, 0.96f);
    private static readonly Color ColOrangeBright = new Color(0.98f, 0.50f, 0.16f, 1f);
    private static readonly Color ColOrangePillBg = new Color(0.30f, 0.14f, 0.05f, 0.96f);
    private static readonly Color ColRedBright    = new Color(0.95f, 0.34f, 0.34f, 1f);
    private static readonly Color ColRedPillBg    = new Color(0.30f, 0.09f, 0.11f, 0.96f);
    private static readonly Color ColCriticalBg   = new Color(0.62f, 0.11f, 0.15f, 0.98f);
    private static readonly Color ColSegmentEmpty = new Color(0.10f, 0.16f, 0.25f, 0.95f);
    private static readonly Color BarNeutral      = new Color(0.22f, 0.66f, 0.94f, 1f);
    private static readonly Color CellNA          = new Color(0.15f, 0.20f, 0.28f, 1f);
    private static readonly Color CellHeader      = new Color(0.08f, 0.12f, 0.18f, 0.95f);
    private static readonly Color CellScored      = new Color(0.20f, 0.29f, 0.40f, 1f);

    private bool isTransitioningScene = false;
    private static Sprite cachedRoundedSprite;
    private static Sprite cachedBarSprite;

    public static Sprite GetRoundedSprite()
    {
        if (cachedRoundedSprite != null) return cachedRoundedSprite;

        const int sz = 32;
        const float r = 7f;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color32[sz * sz];
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = x < r ? (r - x - 0.5f) : (x >= sz - r ? x - (sz - r) + 0.5f : 0f);
                float dy = y < r ? (r - y - 0.5f) : (y >= sz - r ? y - (sz - r) + 0.5f : 0f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = dist <= 0f ? 1f : Mathf.Clamp01(r + 0.5f - dist);
                byte a = (byte)Mathf.RoundToInt(alpha * 255f);
                pixels[y * sz + x] = new Color32(255, 255, 255, a);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        cachedRoundedSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(10, 10, 10, 10));
        return cachedRoundedSprite;
    }

    private int CardsPerGalleryPage => p6Cards != null && p6Cards.Length > 0 ? p6Cards.Length : 2;
    private int GalleryPageCount
    {
        get
        {
            if (page6Gallery == null) return 0;
            int n = matrixResult != null ? matrixResult.mistakes.Count : 0;
            return Mathf.Max(1, Mathf.CeilToInt(n / (float)CardsPerGalleryPage));
        }
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        if (rootScreenObject == null) rootScreenObject = gameObject;
        EvaluationDisclaimer.Text = disclaimer;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        WireButtons();

        EvaluationReportExporter.OnSaveStateChanged -= HandleSaveStateChanged;
        EvaluationReportExporter.OnSaveStateChanged += HandleSaveStateChanged;

        if (SceneManager.GetActiveScene().name == "SummaryScene" ||
            (VRDemoGameManager.Instance == null && EvaluationReportExporter.State != EvaluationReportExporter.SaveState.None))
        {
            OpenSummaryScreen();
        }
    }

    private void WireButtons()
    {
        BindButton(buttonBack, PreviousPage);
        BindButton(buttonNext, NextPage);
        BindButton(buttonOverview, () => ShowPage(OverviewPageIndex));
        BindButton(buttonOverviewDrillDown, () => ShowPage(DialoguePageIndex));
        BindButton(buttonRestart, RestartSimulation);
        BindButton(buttonMainMenu, ReturnToMainMenu);
        BindButton(buttonExit, ExitSimulation);
        BindButton(p5SaveButton, SaveEvaluation);
        BindButton(p5DontSaveButton, DontSaveEvaluation);

        if (ovStageButtons != null)
        {
            int[] targetPages = { DialoguePageIndex, PerinealPageIndex, DrapingPageIndex, TablePrepPageIndex };
            for (int i = 0; i < ovStageButtons.Length && i < targetPages.Length; i++)
            {
                int pageTarget = targetPages[i];
                BindButton(ovStageButtons[i], () => ShowPage(pageTarget));
            }
        }
    }

    private static void BindButton(Button btn, UnityEngine.Events.UnityAction action)
    {
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }

    public void OpenSummaryScreen()
    {
        if (rootScreenObject != null) rootScreenObject.SetActive(true);
        EnsureBetaDashboardBuilt();
        ApplyCrispRoundedSprites();
        WireButtons();
        EvaluationDisclaimer.Text = disclaimer;
        if (disclaimerText != null) disclaimerText.text = EvaluationDisclaimer.Text;

        var gm = VRDemoGameManager.Instance;
        var rubric = gm != null ? gm.scoringRubric : VRDemoGameManager.LastRubric;
        var debrief = gm != null ? gm.communicationDebrief : VRDemoGameManager.LastDebrief;
        var activeEvents = GetEvaluationEvents();
        matrixResult = EvaluationLogger.Instance.Evaluate(rubric, debrief, activeEvents);

        bool isBetaLayout = IsBetaThreePageLayout || (betaDashboardRoot != null && page0Overview == null && page1Dialogue == null);
        PopulateBetaDashboard(debrief, activeEvents);
        if (!isBetaLayout)
        {
            PopulatePage0_Overview(rubric, debrief);
            PopulatePage1_Dialogue(debrief);
            PopulatePage2_Perineal();
            PopulatePage3_Draping();
            PopulatePage4_TableAndFinal();
            PopulatePage5_Matrix(rubric);
        }

        if (isBetaLayout)
        {
            ShowBetaPage(0, playSound: true);
        }
        else
        {
            ShowPage(MinPageIndex);
        }
    }

    public void ShowPage(int index)
    {
        if (IsBetaThreePageLayout || (betaDashboardRoot != null && page0Overview == null && page1Dialogue == null))
        {
            ShowBetaPage(index, playSound: true);
            return;
        }

        currentPageIndex = Mathf.Clamp(index, MinPageIndex, TotalPages - 1);

        if (page0Overview != null) page0Overview.SetActive(currentPageIndex == OverviewPageIndex);
        if (page1Dialogue != null) page1Dialogue.SetActive(currentPageIndex == DialoguePageIndex);
        if (page2Perineal != null) page2Perineal.SetActive(currentPageIndex == PerinealPageIndex);
        if (page3Draping != null) page3Draping.SetActive(currentPageIndex == DrapingPageIndex);
        if (page4TableAndFinal != null) page4TableAndFinal.SetActive(currentPageIndex == TablePrepPageIndex);
        if (page5Matrix != null) page5Matrix.SetActive(currentPageIndex == MatrixPageIndex);

        bool onGallery = page5Matrix != null && currentPageIndex >= FirstGalleryPageIndex;
        if (page6Gallery != null) page6Gallery.SetActive(onGallery);
        if (onGallery) PopulateGalleryPage(currentPageIndex - FirstGalleryPageIndex);
        if (currentPageIndex == MatrixPageIndex) RefreshSaveBar();

        if (textPageIndicator != null)
        {
            string title = currentPageIndex < PageTitles.Length
                ? PageTitles[currentPageIndex]
                : (GalleryPageCount > 1
                    ? $"Mistake Gallery ({currentPageIndex - FirstGalleryPageIndex + 1}/{GalleryPageCount})"
                    : "Mistake Gallery");
            int displayIndex = currentPageIndex - MinPageIndex + 1;
            int displayTotal = TotalPages - MinPageIndex;
            textPageIndicator.text = $"{displayIndex} / {displayTotal}  •  {title}";
        }

        if (buttonBack != null) buttonBack.interactable = currentPageIndex > MinPageIndex;
        if (buttonOverview != null) buttonOverview.gameObject.SetActive(page0Overview != null && currentPageIndex != OverviewPageIndex);
        if (buttonNext != null) buttonNext.gameObject.SetActive(currentPageIndex < TotalPages - 1);
        if (buttonRestart != null) buttonRestart.gameObject.SetActive(currentPageIndex == TotalPages - 1);

        PlayPageSound();
    }

    public void ShowBetaPage(int index, bool playSound = true)
    {
        betaCurrentPageIndex = Mathf.Clamp(index, 0, BetaTotalPages - 1);
        if (betaDashboardRoot != null) betaDashboardRoot.SetActive(true);

        if (betaPage1Overview != null) betaPage1Overview.SetActive(betaCurrentPageIndex == 0);
        if (betaPage2Communication != null) betaPage2Communication.SetActive(betaCurrentPageIndex == 1);
        if (betaPage3Competency != null) betaPage3Competency.SetActive(betaCurrentPageIndex == 2);

        if (betaHeaderTitleText != null)
        {
            betaHeaderTitleText.text = betaCurrentPageIndex == 0
                ? "SESSION OVERVIEW"
                : (betaCurrentPageIndex == 1 ? "COMMUNICATION PROFILE" : "SESSION PROFILE");
        }

        if (betaHeaderPageIndicatorText != null)
        {
            betaHeaderPageIndicatorText.text = betaCurrentPageIndex == 0
                ? "1 / 3  •  Recorded Run"
                : (betaCurrentPageIndex == 1 ? "2 / 3  •  Briefing" : "3 / 3  •  Debrief");
        }

        // Page 1 is a pure factual record of the run (no counter pills or rating badges).
        if (betaToolsDroppedPillBg != null) betaToolsDroppedPillBg.gameObject.SetActive(false);
        if (betaHeaderStatusPillBg != null)
        {
            bool showStatusPill = betaCurrentPageIndex > 0;
            betaHeaderStatusPillBg.gameObject.SetActive(showStatusPill);
            if (showStatusPill && feedbackReport != null)
            {
                if (betaCurrentPageIndex == 1 && feedbackReport.communication != null)
                {
                    GetCompetencyColors(feedbackReport.communication.level, out Color fg, out Color bg);
                    string label = feedbackReport.communication.isCritical
                        ? $"CRITICAL  •  {feedbackReport.communication.levelLabel}"
                        : feedbackReport.communication.levelLabel;
                    SetPill(betaHeaderStatusPillBg, betaHeaderStatusPillText, label, fg, bg);
                }
                else
                {
                    GetCompetencyColors(feedbackReport.overallLevel, out Color fg, out Color bg);
                    string label = feedbackReport.hasCritical
                        ? $"CRITICAL  •  {feedbackReport.overallLevelLabel}"
                        : feedbackReport.overallLevelLabel;
                    SetPill(betaHeaderStatusPillBg, betaHeaderStatusPillText, label, fg, bg);
                }
            }
        }

        if (disclaimerText != null)
        {
            disclaimerText.gameObject.SetActive(true);
            disclaimerText.text = EvaluationDisclaimer.Text;
        }

        if (buttonBack != null)
        {
            buttonBack.gameObject.SetActive(betaCurrentPageIndex > 0);
            buttonBack.interactable = betaCurrentPageIndex > 0;
        }
        if (buttonNext != null)
        {
            buttonNext.gameObject.SetActive(betaCurrentPageIndex < BetaTotalPages - 1);
            buttonNext.interactable = betaCurrentPageIndex < BetaTotalPages - 1;
        }
        if (buttonRestart != null) buttonRestart.gameObject.SetActive(true);
        if (buttonMainMenu != null) buttonMainMenu.gameObject.SetActive(true);
        if (buttonExit != null) buttonExit.gameObject.SetActive(true);

        if (playSound) PlayPageSound();
    }

    public void NextPage()
    {
        if (IsBetaThreePageLayout)
        {
            if (betaCurrentPageIndex < BetaTotalPages - 1) ShowBetaPage(betaCurrentPageIndex + 1, playSound: true);
            return;
        }
        if (currentPageIndex < TotalPages - 1) ShowPage(currentPageIndex + 1);
    }

    public void PreviousPage()
    {
        if (IsBetaThreePageLayout)
        {
            if (betaCurrentPageIndex > 0) ShowBetaPage(betaCurrentPageIndex - 1, playSound: true);
            return;
        }
        if (currentPageIndex > MinPageIndex) ShowPage(currentPageIndex - 1);
    }

    // Three-page VR summary dashboard builder

    public void EnsureBetaDashboardBuilt()
    {
        // Auto-upgrade legacy or older pre-scroll layouts whenever the scrollable Page 1 structure is missing.
        bool hasScrollablePage1 = betaPage1Overview != null &&
            betaPage1Overview.transform.Find("Card_2_PerinealCleaning/Perineal_ScrollView") != null &&
            betaPage1Overview.transform.Find("Card_3_DrapingAndTablePrep/DrapingTable_ScrollView") != null;

        if (betaDashboardRoot != null &&
            hasScrollablePage1 &&
            betaPage2Communication != null &&
            betaPage3Competency != null &&
            disclaimerText != null &&
            buttonBack != null &&
            buttonNext != null &&
            buttonExit != null)
        {
            return;
        }

        GameObject root = rootScreenObject != null ? rootScreenObject : gameObject;
        TMP_FontAsset font = null;
        var existingTmp = root.GetComponentInChildren<TMP_Text>(true);
        if (existingTmp != null) font = existingTmp.font;

        Sprite panelSprite = root.GetComponent<Image>()?.sprite ?? GetRoundedSprite();
        Sprite btnSprite = panelSprite;
        var existingBtn = root.GetComponentInChildren<Button>(true);
        if (existingBtn != null)
        {
            var btnImg = existingBtn.GetComponent<Image>();
            if (btnImg != null && btnImg.sprite != null) btnSprite = btnImg.sprite;
        }

        if (root.transform.parent != null && root.transform.parent.name == "SummaryCanvas")
        {
            var canvasRt = root.transform.parent.GetComponent<RectTransform>();
            if (canvasRt != null)
            {
                canvasRt.sizeDelta = new Vector2(820f, 620f);
                canvasRt.localScale = Vector3.one * 0.0019f;
            }
            var scaler = root.transform.parent.GetComponent<CanvasScaler>();
            if (scaler != null && scaler.dynamicPixelsPerUnit < 10f)
            {
                scaler.dynamicPixelsPerUnit = 10f;
            }
        }
        else if (root.transform.parent != null && root.transform.parent.name == "DialogueCanvas")
        {
            var rootRt = root.GetComponent<RectTransform>();
            if (rootRt != null)
            {
                rootRt.anchorMin = new Vector2(0.5f, 0.5f);
                rootRt.anchorMax = new Vector2(0.5f, 0.5f);
                rootRt.pivot = new Vector2(0.5f, 0.5f);
                rootRt.anchoredPosition = Vector2.zero;
                rootRt.sizeDelta = new Vector2(820f, 620f);
                rootRt.localScale = Vector3.one;
            }
        }

        // Clear any legacy children so there is zero visual overlap.
        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            var childGo = root.transform.GetChild(i).gameObject;
            if (Application.isPlaying)
            {
                childGo.SetActive(false);
                Destroy(childGo);
            }
            else
            {
                DestroyImmediate(childGo);
            }
        }

        page0Overview = null;
        page1Dialogue = null;
        page2Perineal = null;
        page3Draping = null;
        page4TableAndFinal = null;
        page5Matrix = null;
        page6Gallery = null;
        disclaimerText = null;
        textPageIndicator = null;
        buttonBack = null;
        buttonOverview = null;
        buttonNext = null;
        p5SaveButton = null;
        p5DontSaveButton = null;

        ConstructBetaDashboardUI(this, font, panelSprite, btnSprite);
    }

    private void ApplyCrispRoundedSprites()
    {
        GameObject root = rootScreenObject != null ? rootScreenObject : gameObject;
        if (root == null) return;

        if (root.transform.parent != null)
        {
            var scaler = root.transform.parent.GetComponent<CanvasScaler>();
            if (scaler != null && scaler.dynamicPixelsPerUnit < 10f)
            {
                scaler.dynamicPixelsPerUnit = 10f;
            }
        }

        Sprite rounded = GetRoundedSprite();
        if (rounded == null) return;

        var images = root.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < images.Length; i++)
        {
            var img = images[i];
            // Replace dark/beveled serialized sprites with flat pure-white GetRoundedSprite()
            // so cards, pills, buttons, and 4-segment bars stay bright and sharp in Play Mode.
            if (img != null && img.sprite != null && img.type == Image.Type.Sliced && img.sprite != rounded)
            {
                img.sprite = rounded;
            }
        }
    }

    public static void ConstructBetaDashboardUI(SummaryScreenController c, TMP_FontAsset font, Sprite panelSprite, Sprite btnSprite)
    {
        if (c == null) return;
        GameObject root = c.rootScreenObject != null ? c.rootScreenObject : c.gameObject;
        Sprite pSprite = panelSprite != null ? panelSprite : GetRoundedSprite();
        Sprite bSprite = btnSprite != null ? btnSprite : pSprite;

        var rootImg = root.GetComponent<Image>() ?? root.AddComponent<Image>();
        rootImg.sprite = pSprite;
        rootImg.type = Image.Type.Sliced;
        rootImg.color = new Color(0.032f, 0.052f, 0.098f, 0.985f);
        rootImg.raycastTarget = false;

        var rootOutline = root.GetComponent<Outline>() ?? root.AddComponent<Outline>();
        rootOutline.effectColor = new Color(0.18f, 0.44f, 0.62f, 0.72f);
        rootOutline.effectDistance = new Vector2(1.5f, -1.5f);

        // Main 3-page dashboard area sits cleanly above the persistent CI disclaimer + footer bar.
        var dashboard = CreateBetaRect("BetaDashboard", root.transform, new Vector2(0.028f, 0.172f), new Vector2(0.972f, 0.972f));
        c.betaDashboardRoot = dashboard;

        // Shared header bar
        var headerBar = CreateBetaRect("HeaderBar", dashboard.transform, new Vector2(0f, 0.905f), new Vector2(1f, 0.998f));
        c.betaHeaderTitleText = CreateBetaTMP(headerBar.transform, "Title", "SESSION OVERVIEW", 16f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.96f, 0.98f, 1f, 1f), font);
        SetBetaAnchors(c.betaHeaderTitleText.rectTransform, 0.004f, 0f, 0.455f, 1f);
        c.betaHeaderTitleText.enableAutoSizing = true;
        c.betaHeaderTitleText.fontSizeMin = 11f;
        c.betaHeaderTitleText.fontSizeMax = 16f;
        c.betaHeaderTitleText.overflowMode = TextOverflowModes.Ellipsis;

        c.betaHeaderPageIndicatorText = CreateBetaTMP(headerBar.transform, "PageIndicator", "1 / 3  •  Recorded Run", 10.5f, FontStyles.Bold, TextAlignmentOptions.Center, new Color(0.49f, 0.83f, 0.99f, 1f), font);
        SetBetaAnchors(c.betaHeaderPageIndicatorText.rectTransform, 0.455f, 0f, 0.665f, 1f);
        c.betaHeaderPageIndicatorText.enableAutoSizing = true;
        c.betaHeaderPageIndicatorText.fontSizeMin = 8.5f;
        c.betaHeaderPageIndicatorText.fontSizeMax = 10.8f;

        // Legacy Tools Dropped pill kept disabled (Page 1 lists drops purely as factual catches inside cards).
        c.betaToolsDroppedPillBg = null;
        c.betaToolsDroppedPillText = null;

        // Pages 2 & 3 header pill: Ethics-safe status pill
        var headerStatusObj = CreateBetaRect("HeaderStatusPill", headerBar.transform, new Vector2(0.675f, 0.08f), new Vector2(0.996f, 0.92f));
        c.betaHeaderStatusPillBg = AddBetaRoundedImage(headerStatusObj, ColGreenPillBg, bSprite, false);
        AddBetaOutline(headerStatusObj, new Color(0.20f, 0.45f, 0.60f, 0.45f), new Vector2(1f, -1f));
        c.betaHeaderStatusPillText = CreateBetaTMP(headerStatusObj.transform, "Text", "Optimal", 9.8f, FontStyles.Bold, TextAlignmentOptions.Center, ColGreenBright, font);
        SetBetaAnchors(c.betaHeaderStatusPillText.rectTransform, 0.04f, 0.08f, 0.96f, 0.92f);
        c.betaHeaderStatusPillText.enableAutoSizing = true;
        c.betaHeaderStatusPillText.fontSizeMin = 7.6f;
        c.betaHeaderStatusPillText.fontSizeMax = 10.0f;
        c.betaHeaderStatusPillText.overflowMode = TextOverflowModes.Ellipsis;
        headerStatusObj.SetActive(false);

        var hdrDiv = CreateBetaRect("HeaderDivider", dashboard.transform, new Vector2(0f, 0.888f), new Vector2(1f, 0.893f));
        AddBetaRoundedImage(hdrDiv, new Color(0.18f, 0.29f, 0.42f, 0.85f), null, false);

        // Page 1: session activity overview (pure factual run record — no counters or evaluative feedback)
        var page1 = CreateBetaRect("Page1_Overview", dashboard.transform, new Vector2(0f, 0.008f), new Vector2(1f, 0.876f));
        c.betaPage1Overview = page1;

        // Card 1: Patient Briefing (built sentence + early tool-touch catches only; all debrief lives on Page 2)
        var card1 = CreateBetaCard("Card_1_Dialogue", page1.transform, new Vector2(0f, 0.625f), new Vector2(1f, 1.000f), pSprite, new Color(0.22f, 0.74f, 0.97f, 0.90f));
        var hdr1 = CreateBetaRect("HeaderRow", card1.transform, new Vector2(0.024f, 0.74f), new Vector2(0.976f, 0.94f));
        var hdr1Title = CreateBetaTMP(hdr1.transform, "SectionTitle", "1. PATIENT BRIEFING", 11.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.22f, 0.74f, 0.97f, 1f), font);
        SetBetaAnchors(hdr1Title.rectTransform, 0f, 0f, 1f, 1f);

        c.betaDialogueTierPillBg = null;
        c.betaDialogueTierPillText = null;

        var div1 = CreateBetaRect("Divider", card1.transform, new Vector2(0.024f, 0.69f), new Vector2(0.976f, 0.702f));
        AddBetaRoundedImage(div1, new Color(0.16f, 0.26f, 0.38f, 0.75f), null, false);

        c.betaDialogueSentenceText = CreateBetaTMP(card1.transform, "BuiltSentenceText", "<color=#94A3B8><b>Built Sentence:</b></color>  \"\"", 10.2f, FontStyles.Normal, TextAlignmentOptions.TopLeft, new Color(0.94f, 0.97f, 1f, 1f), font);
        SetBetaAnchors(c.betaDialogueSentenceText.rectTransform, 0.024f, 0.24f, 0.976f, 0.65f);
        c.betaDialogueSentenceText.enableAutoSizing = true;
        c.betaDialogueSentenceText.fontSizeMin = 8.2f;
        c.betaDialogueSentenceText.fontSizeMax = 10.4f;
        c.betaDialogueSentenceText.overflowMode = TextOverflowModes.Ellipsis;

        // Reserved strictly for factual Step 1 catches (e.g., instrument handled before consent); empty when none.
        c.betaDialogueFeedbackText = CreateBetaTMP(card1.transform, "Step1CatchesText", string.Empty, 9.2f, FontStyles.Normal, TextAlignmentOptions.TopLeft, new Color(0.97f, 0.44f, 0.44f, 1f), font);
        SetBetaAnchors(c.betaDialogueFeedbackText.rectTransform, 0.024f, 0.05f, 0.976f, 0.23f);
        c.betaDialogueFeedbackText.enableAutoSizing = true;
        c.betaDialogueFeedbackText.fontSizeMin = 7.6f;
        c.betaDialogueFeedbackText.fontSizeMax = 9.4f;
        c.betaDialogueFeedbackText.overflowMode = TextOverflowModes.Ellipsis;

        // Card 2: Perineal Cleaning (scrollable factual catches)
        var card2 = CreateBetaCard("Card_2_PerinealCleaning", page1.transform, new Vector2(0f, 0f), new Vector2(0.486f, 0.595f), pSprite, new Color(0.22f, 0.74f, 0.97f, 0.90f));
        var hdr2 = CreateBetaRect("HeaderRow", card2.transform, new Vector2(0.042f, 0.83f), new Vector2(0.965f, 0.95f));
        var hdr2Title = CreateBetaTMP(hdr2.transform, "SectionTitle", "2. PERINEAL CLEANING", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.22f, 0.74f, 0.97f, 1f), font);
        SetBetaAnchors(hdr2Title.rectTransform, 0f, 0f, 1f, 1f);
        hdr2Title.enableAutoSizing = true;
        hdr2Title.fontSizeMin = 8.2f;
        hdr2Title.fontSizeMax = 11f;

        c.betaCottonPillBg = null;
        c.betaCottonPillText = null;

        var div2 = CreateBetaRect("Divider", card2.transform, new Vector2(0.042f, 0.79f), new Vector2(0.965f, 0.80f));
        AddBetaRoundedImage(div2, new Color(0.16f, 0.26f, 0.38f, 0.75f), null, false);

        c.betaPerinealBodyText = CreateBetaScrollableBodyText(
            card2.transform,
            "Perineal",
            new Vector2(0.042f, 0.045f),
            new Vector2(0.965f, 0.76f),
            "<color=#34D399><b>✓ No Cleaning Deviations Recorded</b></color>\n• All 9 cleansing strokes (7.5% scrub and 10% paint), warm water wash, and antiseptic rinse were completed.",
            bSprite,
            font);

        // Card 3: Draping & Table Prep (scrollable factual catches)
        var card3 = CreateBetaCard("Card_3_DrapingAndTablePrep", page1.transform, new Vector2(0.514f, 0f), new Vector2(1f, 0.595f), pSprite, new Color(0.22f, 0.74f, 0.97f, 0.90f));
        var hdr3 = CreateBetaRect("HeaderRow", card3.transform, new Vector2(0.042f, 0.83f), new Vector2(0.965f, 0.95f));
        var hdr3Title = CreateBetaTMP(hdr3.transform, "SectionTitle", "3. DRAPING & TABLE PREP", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.22f, 0.74f, 0.97f, 1f), font);
        SetBetaAnchors(hdr3Title.rectTransform, 0f, 0f, 1f, 1f);
        hdr3Title.enableAutoSizing = true;
        hdr3Title.fontSizeMin = 8.2f;
        hdr3Title.fontSizeMax = 11f;

        c.betaDrapingTablePillBg = null;
        c.betaDrapingTablePillText = null;

        var div3 = CreateBetaRect("Divider", card3.transform, new Vector2(0.042f, 0.79f), new Vector2(0.965f, 0.80f));
        AddBetaRoundedImage(div3, new Color(0.16f, 0.26f, 0.38f, 0.75f), null, false);

        c.betaDrapingTableBodyText = CreateBetaScrollableBodyText(
            card3.transform,
            "DrapingTable",
            new Vector2(0.042f, 0.045f),
            new Vector2(0.965f, 0.76f),
            "<color=#34D399><b>✓ No Draping or Setup Deviations Recorded</b></color>\n• All 4 mother zones and the Mayo stand were draped in order.\n• All 6 surgical instruments were confirmed in their designated slots.",
            bSprite,
            font);

        // Page 2: communication profile
        var page2 = CreateBetaRect("Page2_Communication", dashboard.transform, new Vector2(0f, 0.008f), new Vector2(1f, 0.876f));
        c.betaPage2Communication = page2;

        // Top Card: Recorded Consent Statement
        var p2StmtCard = CreateBetaCard("Card_Statement", page2.transform, new Vector2(0f, 0.725f), new Vector2(1f, 1.000f), pSprite, new Color(0.22f, 0.74f, 0.97f, 0.90f));
        var p2StmtTitle = CreateBetaTMP(p2StmtCard.transform, "Title", "RECORDED CONSENT STATEMENT", 10.8f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.22f, 0.74f, 0.97f, 1f), font);
        SetBetaAnchors(p2StmtTitle.rectTransform, 0.024f, 0.70f, 0.976f, 0.94f);
        var p2StmtDiv = CreateBetaRect("Divider", p2StmtCard.transform, new Vector2(0.024f, 0.64f), new Vector2(0.976f, 0.655f));
        AddBetaRoundedImage(p2StmtDiv, new Color(0.16f, 0.26f, 0.38f, 0.75f), null, false);
        c.betaP2StatementText = CreateBetaTMP(p2StmtCard.transform, "StatementText",
            "\"Good day, ma'am. I am your student nurse today... May I verify your full name and date of birth... I will be performing perineal cleaning with warm water and antiseptic...\"",
            10.2f, FontStyles.Normal, TextAlignmentOptions.TopLeft, new Color(0.94f, 0.97f, 1f, 1f), font);
        SetBetaAnchors(c.betaP2StatementText.rectTransform, 0.024f, 0.08f, 0.976f, 0.60f);
        c.betaP2StatementText.enableAutoSizing = true;
        c.betaP2StatementText.fontSizeMin = 8.2f;
        c.betaP2StatementText.fontSizeMax = 10.4f;
        c.betaP2StatementText.overflowMode = TextOverflowModes.Ellipsis;

        // Middle Card: 3 Numberless 4-Segment Visual Bars
        var p2BarsCard = CreateBetaCard("Card_CriteriaBars", page2.transform, new Vector2(0f, 0.370f), new Vector2(1f, 0.695f), pSprite, BarNeutral);
        var p2BarsHdr = CreateBetaRect("HeaderRow", p2BarsCard.transform, new Vector2(0.024f, 0.76f), new Vector2(0.976f, 0.95f));
        var p2BarsTitle = CreateBetaTMP(p2BarsHdr.transform, "Title", "COMMUNICATION CRITERIA PROFILE", 10.8f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.49f, 0.83f, 0.99f, 1f), font);
        SetBetaAnchors(p2BarsTitle.rectTransform, 0f, 0f, 0.62f, 1f);
        var p2BarsSub = CreateBetaTMP(p2BarsHdr.transform, "SubTitle", "Visual Sub-Matrix  •  Qualitative Standing", 8.5f, FontStyles.Italic, TextAlignmentOptions.MidlineRight, new Color(0.58f, 0.66f, 0.76f, 1f), font);
        SetBetaAnchors(p2BarsSub.rectTransform, 0.62f, 0f, 1f, 1f);

        var p2BarsDiv = CreateBetaRect("Divider", p2BarsCard.transform, new Vector2(0.024f, 0.71f), new Vector2(0.976f, 0.722f));
        AddBetaRoundedImage(p2BarsDiv, new Color(0.16f, 0.26f, 0.38f, 0.75f), null, false);

        c.betaP2ProfSegments = CreateCriterionBarRow(p2BarsCard.transform, "Row_Professionalism", "Professionalism", 0.49f, 0.67f, bSprite, font, out c.betaP2ProfLabelText);
        c.betaP2EmpSegments  = CreateCriterionBarRow(p2BarsCard.transform, "Row_Empathy", "Bedside Empathy", 0.27f, 0.45f, bSprite, font, out c.betaP2EmpLabelText);
        c.betaP2ClarSegments = CreateCriterionBarRow(p2BarsCard.transform, "Row_Clarity", "Procedural Clarity", 0.05f, 0.23f, bSprite, font, out c.betaP2ClarLabelText);
        ApplySegmentedBar(c.betaP2ProfSegments, 4, ColGreenBright);
        ApplySegmentedBar(c.betaP2EmpSegments, 4, ColGreenBright);
        ApplySegmentedBar(c.betaP2ClarSegments, 4, ColGreenBright);

        // Bottom Card: Tree 1 Archetype & Next-Run Focus (Weak Slots Only)
        var p2DebriefCard = CreateBetaCard("Card_CommunicationDebrief", page2.transform, new Vector2(0f, 0f), new Vector2(1f, 0.340f), pSprite, ColGreenBright);
        c.betaP2DebriefAccent = p2DebriefCard.transform.Find("LeftAccent")?.GetComponent<Image>();
        c.betaP2ArchetypeHeaderText = CreateBetaTMP(p2DebriefCard.transform, "ArchetypeHeader", "CLINICAL COMMUNICATION DEBRIEF  •  Exemplary Therapeutic Communication", 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, ColGreenBright, font);
        SetBetaAnchors(c.betaP2ArchetypeHeaderText.rectTransform, 0.024f, 0.74f, 0.976f, 0.94f);
        c.betaP2ArchetypeHeaderText.enableAutoSizing = true;
        c.betaP2ArchetypeHeaderText.fontSizeMin = 8.4f;
        c.betaP2ArchetypeHeaderText.fontSizeMax = 10.5f;
        c.betaP2ArchetypeHeaderText.overflowMode = TextOverflowModes.Ellipsis;

        var p2DebriefDiv = CreateBetaRect("Divider", p2DebriefCard.transform, new Vector2(0.024f, 0.685f), new Vector2(0.976f, 0.698f));
        AddBetaRoundedImage(p2DebriefDiv, new Color(0.16f, 0.26f, 0.38f, 0.75f), null, false);

        c.betaP2DebriefBodyText = CreateBetaTMP(p2DebriefCard.transform, "DebriefBody",
            "The recorded statement included clear student nurse role disclosure, two-way patient ID verification, and reassuring sensory preparation.",
            9.6f, FontStyles.Normal, TextAlignmentOptions.TopLeft, new Color(0.90f, 0.95f, 0.99f, 1f), font);
        SetBetaAnchors(c.betaP2DebriefBodyText.rectTransform, 0.024f, 0.06f, 0.976f, 0.64f);
        c.betaP2DebriefBodyText.enableAutoSizing = true;
        c.betaP2DebriefBodyText.fontSizeMin = 7.8f;
        c.betaP2DebriefBodyText.fontSizeMax = 9.8f;
        c.betaP2DebriefBodyText.lineSpacing = 3.0f;
        c.betaP2DebriefBodyText.overflowMode = TextOverflowModes.Ellipsis;

        page2.SetActive(false);

        // Page 3: session profile (2x2 pillar grid)
        var page3 = CreateBetaRect("Page3_SessionProfile", dashboard.transform, new Vector2(0f, 0.008f), new Vector2(1f, 0.876f));
        c.betaPage3Competency = page3;

        // Top Banner: Overall Session Profile + Tree 3 Key Clinical Takeaway
        var banner = CreateBetaCard("Banner_OverallProfile", page3.transform, new Vector2(0f, 0.715f), new Vector2(1f, 1.000f), pSprite, ColGreenBright);
        c.betaP3OverallAccent = banner.transform.Find("LeftAccent")?.GetComponent<Image>();

        var bannerHdr = CreateBetaRect("TopRow", banner.transform, new Vector2(0.024f, 0.64f), new Vector2(0.976f, 0.93f));
        var bannerTitle = CreateBetaTMP(bannerHdr.transform, "Title", "OVERALL SESSION PROFILE", 10.8f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.96f, 0.98f, 1f, 1f), font);
        SetBetaAnchors(bannerTitle.rectTransform, 0f, 0f, 0.305f, 1f);
        bannerTitle.enableAutoSizing = true;
        bannerTitle.fontSizeMin = 8.4f;
        bannerTitle.fontSizeMax = 10.8f;

        c.betaP3OverallSegments = CreateSegmentedBar(bannerHdr.transform, "OverallMeter", 0.315f, 0.20f, 0.640f, 0.80f, bSprite);
        ApplySegmentedBar(c.betaP3OverallSegments, 4, ColGreenBright);
        c.betaP3OverallCriticalChip = CreateCriticalChip(bannerHdr.transform, "OverallCriticalChip", 0.652f, 0.12f, 0.772f, 0.88f, bSprite, font);

        var overallPillObj = CreateBetaRect("OverallStatusPill", bannerHdr.transform, new Vector2(0.782f, 0.06f), new Vector2(1f, 0.94f));
        c.betaP3OverallPillBg = AddBetaRoundedImage(overallPillObj, ColGreenPillBg, bSprite, false);
        c.betaP3OverallPillText = CreateBetaTMP(overallPillObj.transform, "Text", "Optimal", 9.4f, FontStyles.Bold, TextAlignmentOptions.Center, ColGreenBright, font);
        SetBetaAnchors(c.betaP3OverallPillText.rectTransform, 0.05f, 0.06f, 0.95f, 0.94f);
        c.betaP3OverallPillText.enableAutoSizing = true;
        c.betaP3OverallPillText.fontSizeMin = 7.4f;
        c.betaP3OverallPillText.fontSizeMax = 9.5f;

        var bannerDiv = CreateBetaRect("Divider", banner.transform, new Vector2(0.024f, 0.58f), new Vector2(0.976f, 0.592f));
        AddBetaRoundedImage(bannerDiv, new Color(0.16f, 0.26f, 0.38f, 0.75f), null, false);

        c.betaP3TakeawayText = CreateBetaTMP(banner.transform, "KeyTakeawayText",
            "<color=#7DD3FC><b>Key Takeaway:</b></color> No procedural deviations were recorded across briefing, sterility, sequence, or technique in this run. Review this session summary with your Clinical Instructor.",
            9.8f, FontStyles.Normal, TextAlignmentOptions.TopLeft, new Color(0.92f, 0.96f, 1f, 1f), font);
        SetBetaAnchors(c.betaP3TakeawayText.rectTransform, 0.024f, 0.06f, 0.976f, 0.54f);
        c.betaP3TakeawayText.enableAutoSizing = true;
        c.betaP3TakeawayText.fontSizeMin = 7.8f;
        c.betaP3TakeawayText.fontSizeMax = 9.8f;
        c.betaP3TakeawayText.overflowMode = TextOverflowModes.Ellipsis;

        // 2x2 Pillar Grid: 0=Sterility (Primary), 1=Sequence, 2=Technique, 3=Communication
        c.betaP3PillarAccents = new Image[4];
        c.betaP3PillarTitleTexts = new TMP_Text[4];
        c.betaP3PillarCriticalChips = new GameObject[4];
        c.betaP3PillarPillBgs = new Image[4];
        c.betaP3PillarPillTexts = new TMP_Text[4];
        c.betaP3PillarSegments = new Image[16];
        c.betaP3PillarFeedbackTexts = new TMP_Text[4];

        Vector2[] cardMins =
        {
            new Vector2(0.000f, 0.358f),
            new Vector2(0.514f, 0.358f),
            new Vector2(0.000f, 0.000f),
            new Vector2(0.514f, 0.000f)
        };
        Vector2[] cardMaxs =
        {
            new Vector2(0.486f, 0.685f),
            new Vector2(1.000f, 0.685f),
            new Vector2(0.486f, 0.327f),
            new Vector2(1.000f, 0.327f)
        };
        string[] pillarNames = { "STERILITY  <color=#94A3B8>(Primary)</color>", "SEQUENCE", "TECHNIQUE", "COMMUNICATION" };
        string[] pillarDefaults =
        {
            "Sterile field kept intact. Each cotton ball was used once and discarded in the waste basin, and instruments stayed over the sterile field.",
            "Consent was obtained before touching instruments, strokes followed the clean-to-dirty order, and drapes were placed in the correct order.",
            "Technique followed the validated protocol — downward wiping on directional zones (either direction on mons pubis, single touch on anus), proper forceps transfer, targeted water pouring, two-handed draping, and accurate 6-slot Mayo setup.",
            "Exemplary Therapeutic Communication. The selected phrases included a role introduction, patient identity verification, reassurance, and preparation for the sensations of the procedure."
        };

        for (int i = 0; i < 4; i++)
        {
            var pCard = CreateBetaCard($"PillarCard_{i}", page3.transform, cardMins[i], cardMaxs[i], pSprite, ColGreenBright);
            c.betaP3PillarAccents[i] = pCard.transform.Find("LeftAccent")?.GetComponent<Image>();

            var pHdr = CreateBetaRect("HeaderRow", pCard.transform, new Vector2(0.042f, 0.73f), new Vector2(0.962f, 0.94f));
            var pTitle = CreateBetaTMP(pHdr.transform, "Title", pillarNames[i], 10.2f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.92f, 0.96f, 1f, 1f), font);
            SetBetaAnchors(pTitle.rectTransform, 0f, 0f, 0.46f, 1f);
            pTitle.enableAutoSizing = true;
            pTitle.fontSizeMin = 7.6f;
            pTitle.fontSizeMax = 10.2f;
            c.betaP3PillarTitleTexts[i] = pTitle;

            c.betaP3PillarCriticalChips[i] = CreateCriticalChip(pHdr.transform, "CriticalChip", 0.465f, 0.12f, 0.675f, 0.88f, bSprite, font);

            var pPillObj = CreateBetaRect("StatusPill", pHdr.transform, new Vector2(0.688f, 0.04f), new Vector2(1f, 0.96f));
            c.betaP3PillarPillBgs[i] = AddBetaRoundedImage(pPillObj, ColGreenPillBg, bSprite, false);
            c.betaP3PillarPillTexts[i] = CreateBetaTMP(pPillObj.transform, "Text", "Optimal", 8.6f, FontStyles.Bold, TextAlignmentOptions.Center, ColGreenBright, font);
            SetBetaAnchors(c.betaP3PillarPillTexts[i].rectTransform, 0.04f, 0.06f, 0.96f, 0.94f);
            c.betaP3PillarPillTexts[i].enableAutoSizing = true;
            c.betaP3PillarPillTexts[i].fontSizeMin = 6.8f;
            c.betaP3PillarPillTexts[i].fontSizeMax = 8.8f;

            Image[] segs = CreateSegmentedBar(pCard.transform, "PillarMeter", 0.042f, 0.555f, 0.962f, 0.675f, bSprite);
            ApplySegmentedBar(segs, 4, ColGreenBright);
            for (int s = 0; s < 4; s++) c.betaP3PillarSegments[i * 4 + s] = segs[s];

            var pBody = CreateBetaTMP(pCard.transform, "FeedbackBody", pillarDefaults[i], 9.0f, FontStyles.Normal, TextAlignmentOptions.TopLeft, new Color(0.86f, 0.92f, 0.98f, 1f), font);
            SetBetaAnchors(pBody.rectTransform, 0.042f, 0.06f, 0.962f, 0.505f);
            pBody.enableAutoSizing = true;
            pBody.fontSizeMin = 7.4f;
            pBody.fontSizeMax = 9.2f;
            pBody.lineSpacing = 2.5f;
            pBody.overflowMode = TextOverflowModes.Ellipsis;
            c.betaP3PillarFeedbackTexts[i] = pBody;
        }

        page3.SetActive(false);

        // Persistent disclaimer strip across all three pages
        var discStrip = CreateBetaRect("DisclaimerStrip", root.transform, new Vector2(0.028f, 0.114f), new Vector2(0.972f, 0.165f));
        AddBetaRoundedImage(discStrip, new Color(0.045f, 0.072f, 0.125f, 0.94f), bSprite, false);
        AddBetaOutline(discStrip, new Color(0.16f, 0.28f, 0.42f, 0.40f), new Vector2(1f, -1f));
        c.disclaimerText = CreateBetaTMP(discStrip.transform, "DisclaimerText", EvaluationDisclaimer.Text, 7.8f, FontStyles.Italic, TextAlignmentOptions.Center, new Color(0.66f, 0.74f, 0.84f, 1f), font);
        SetBetaAnchors(c.disclaimerText.rectTransform, 0.016f, 0.06f, 0.984f, 0.94f);
        c.disclaimerText.enableAutoSizing = true;
        c.disclaimerText.fontSizeMin = 6.5f;
        c.disclaimerText.fontSizeMax = 8.0f;
        c.disclaimerText.overflowMode = TextOverflowModes.Ellipsis;

        // Five-button navigation footer (Back, Retry, Return to Menu, Exit, Next)
        var footer = CreateBetaRect("FooterNavBar", root.transform, new Vector2(0.028f, 0.020f), new Vector2(0.972f, 0.106f));
        AddBetaRoundedImage(footer, new Color(0.055f, 0.090f, 0.150f, 0.96f), bSprite, false);
        AddBetaOutline(footer, new Color(0.16f, 0.32f, 0.48f, 0.45f), new Vector2(1f, -1f));

        c.buttonBack     = CreateBetaButton("Button_Back",     footer.transform, "Back",           new Vector2(0.014f, 0.14f), new Vector2(0.172f, 0.86f), new Color(0.14f, 0.28f, 0.44f, 0.96f), bSprite, font);
        c.buttonRestart  = CreateBetaButton("Button_Retry",    footer.transform, "Retry",          new Vector2(0.200f, 0.14f), new Vector2(0.376f, 0.86f), new Color(0.13f, 0.58f, 0.38f, 0.96f), bSprite, font);
        c.buttonMainMenu = CreateBetaButton("Button_MainMenu", footer.transform, "Return to Menu", new Vector2(0.392f, 0.14f), new Vector2(0.608f, 0.86f), new Color(0.14f, 0.44f, 0.72f, 0.96f), bSprite, font);
        c.buttonExit     = CreateBetaButton("Button_Exit",     footer.transform, "Exit",           new Vector2(0.624f, 0.14f), new Vector2(0.800f, 0.86f), new Color(0.56f, 0.18f, 0.22f, 0.96f), bSprite, font);
        c.buttonNext     = CreateBetaButton("Button_Next",     footer.transform, "Next",           new Vector2(0.828f, 0.14f), new Vector2(0.986f, 0.86f), new Color(0.08f, 0.48f, 0.62f, 0.96f), bSprite, font);

        c.buttonBack.gameObject.SetActive(false);
    }

    private static Image[] CreateSegmentedBar(Transform parent, string name, float xMin, float yMin, float xMax, float yMax, Sprite sprite)
    {
        var container = CreateBetaRect(name, parent, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
        var segments = new Image[4];
        const float gap = 0.025f;
        float segWidth = (1f - gap * 3f) / 4f;
        for (int i = 0; i < 4; i++)
        {
            float sx0 = i * (segWidth + gap);
            float sx1 = sx0 + segWidth;
            var segObj = CreateBetaRect($"Seg_{i}", container.transform, new Vector2(sx0, 0f), new Vector2(sx1, 1f));
            segments[i] = AddBetaRoundedImage(segObj, ColSegmentEmpty, sprite, false);
            AddBetaOutline(segObj, new Color(0.20f, 0.34f, 0.48f, 0.45f), new Vector2(0.8f, -0.8f));
        }
        return segments;
    }

    private static Image[] CreateCriterionBarRow(Transform parent, string name, string label, float yMin, float yMax, Sprite sprite, TMP_FontAsset font, out TMP_Text levelText)
    {
        var row = CreateBetaRect(name, parent, new Vector2(0.024f, yMin), new Vector2(0.976f, yMax));
        var lbl = CreateBetaTMP(row.transform, "Label", label, 9.8f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, new Color(0.88f, 0.93f, 0.98f, 1f), font);
        SetBetaAnchors(lbl.rectTransform, 0f, 0f, 0.275f, 1f);
        lbl.enableAutoSizing = true;
        lbl.fontSizeMin = 8.0f;
        lbl.fontSizeMax = 10.0f;

        Image[] segs = CreateSegmentedBar(row.transform, "Meter", 0.290f, 0.14f, 0.775f, 0.86f, sprite);

        levelText = CreateBetaTMP(row.transform, "LevelAnchor", "Optimal", 9.6f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, ColGreenBright, font);
        SetBetaAnchors(levelText.rectTransform, 0.790f, 0f, 1f, 1f);
        levelText.enableAutoSizing = true;
        levelText.fontSizeMin = 7.8f;
        levelText.fontSizeMax = 9.8f;

        return segs;
    }

    private static GameObject CreateCriticalChip(Transform parent, string name, float xMin, float yMin, float xMax, float yMax, Sprite sprite, TMP_FontAsset font)
    {
        var chip = CreateBetaRect(name, parent, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
        AddBetaRoundedImage(chip, ColCriticalBg, sprite, false);
        AddBetaOutline(chip, new Color(0.98f, 0.42f, 0.42f, 0.75f), new Vector2(1f, -1f));
        var txt = CreateBetaTMP(chip.transform, "Text", "CRITICAL", 7.8f, FontStyles.Bold, TextAlignmentOptions.Center, Color.white, font);
        SetBetaAnchors(txt.rectTransform, 0.04f, 0.04f, 0.96f, 0.96f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 6.5f;
        txt.fontSizeMax = 8.0f;
        chip.SetActive(false);
        return chip;
    }

    private static GameObject CreateBetaRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        return go;
    }

    private static void SetBetaAnchors(RectTransform rt, float xMin, float yMin, float xMax, float yMax)
    {
        rt.anchorMin = new Vector2(xMin, yMin);
        rt.anchorMax = new Vector2(xMax, yMax);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Image AddBetaRoundedImage(GameObject go, Color color, Sprite sprite, bool raycast = true)
    {
        var img = go.GetComponent<Image>() ?? go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = raycast;
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        return img;
    }

    private static void AddBetaOutline(GameObject go, Color color, Vector2 dist)
    {
        var ol = go.GetComponent<Outline>() ?? go.AddComponent<Outline>();
        ol.effectColor = color;
        ol.effectDistance = dist;
    }

    private static GameObject CreateBetaCard(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Sprite panelSprite, Color accentColor)
    {
        var box = CreateBetaRect(name, parent, anchorMin, anchorMax);
        AddBetaRoundedImage(box, new Color(0.062f, 0.102f, 0.168f, 0.92f), panelSprite, false);
        AddBetaOutline(box, new Color(0.20f, 0.42f, 0.58f, 0.48f), new Vector2(1f, -1f));
        box.AddComponent<RectMask2D>();

        var accent = CreateBetaRect("LeftAccent", box.transform, new Vector2(0f, 0.04f), new Vector2(0.009f, 0.96f));
        AddBetaRoundedImage(accent, accentColor, null, false);
        return box;
    }

    private static TextMeshProUGUI CreateBetaTMP(Transform parent, string name, string text, float size, FontStyles style, TextAlignmentOptions align, Color color, TMP_FontAsset font)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.alignment = align;
        tmp.color = color;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateBetaButton(string name, Transform parent, string text, Vector2 anchorMin, Vector2 anchorMax, Color bgColor, Sprite btnSprite, TMP_FontAsset font)
    {
        var btnObj = CreateBetaRect(name, parent, anchorMin, anchorMax);
        var btnImg = AddBetaRoundedImage(btnObj, bgColor, btnSprite, true);
        AddBetaOutline(btnObj, new Color(0.32f, 0.72f, 0.90f, 0.45f), new Vector2(1f, -1f));
        var btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.16f, 1.16f, 1.16f, 1f);
        colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        colors.selectedColor = colors.highlightedColor;
        btn.colors = colors;

        var txt = CreateBetaTMP(btnObj.transform, "Text", text, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center, Color.white, font);
        SetBetaAnchors(txt.rectTransform, 0.05f, 0.05f, 0.95f, 0.95f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 9f;
        txt.fontSizeMax = 12f;
        return btn;
    }

    private static TMP_Text CreateBetaScrollableBodyText(
        Transform cardParent,
        string namePrefix,
        Vector2 anchorMin,
        Vector2 anchorMax,
        string defaultText,
        Sprite roundedSprite,
        TMP_FontAsset font)
    {
        var scrollObj = CreateBetaRect($"{namePrefix}_ScrollView", cardParent, anchorMin, anchorMax);
        var scrollBg = scrollObj.AddComponent<Image>();
        scrollBg.color = new Color(0f, 0f, 0f, 0f);
        scrollBg.raycastTarget = true;

        var scrollRect = scrollObj.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 24f;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.135f;

        var viewport = CreateBetaRect("Viewport", scrollObj.transform, new Vector2(0f, 0f), new Vector2(0.955f, 1f));
        viewport.AddComponent<RectMask2D>();
        scrollRect.viewport = viewport.GetComponent<RectTransform>();

        var content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        var contentRt = content.GetComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0f, 1f);
        contentRt.anchorMax = new Vector2(1f, 1f);
        contentRt.pivot = new Vector2(0.5f, 1f);
        contentRt.anchoredPosition = Vector2.zero;
        contentRt.sizeDelta = Vector2.zero;

        var fitter = content.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.padding = new RectOffset(0, 6, 0, 6);

        var bodyTxt = CreateBetaTMP(
            content.transform,
            "BodyText",
            defaultText,
            9.2f,
            FontStyles.Normal,
            TextAlignmentOptions.TopLeft,
            new Color(0.90f, 0.95f, 0.99f, 1f),
            font);
        bodyTxt.enableAutoSizing = false;
        bodyTxt.fontSize = 9.2f;
        bodyTxt.lineSpacing = 3.5f;
        bodyTxt.textWrappingMode = TextWrappingModes.Normal;
        bodyTxt.overflowMode = TextOverflowModes.Overflow;

        scrollRect.content = contentRt;

        // Vertical slider scrollbar along right edge (auto-hides when content fits cleanly)
        var sbObj = CreateBetaRect("VerticalScrollbar", scrollObj.transform, new Vector2(0.968f, 0f), new Vector2(1f, 1f));
        var trackImg = AddBetaRoundedImage(sbObj, new Color(0.10f, 0.16f, 0.25f, 0.78f), roundedSprite, false);
        trackImg.raycastTarget = true;

        var slidingArea = CreateBetaRect("SlidingArea", sbObj.transform, new Vector2(0f, 0.02f), new Vector2(1f, 0.98f));
        var handleObj = CreateBetaRect("Handle", slidingArea.transform, new Vector2(0f, 0f), new Vector2(1f, 1f));
        var handleImg = AddBetaRoundedImage(handleObj, new Color(0.32f, 0.68f, 0.92f, 0.92f), roundedSprite, false);
        handleImg.raycastTarget = true;

        var scrollbar = sbObj.AddComponent<Scrollbar>();
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scrollbar.handleRect = handleObj.GetComponent<RectTransform>();
        scrollbar.targetGraphic = handleImg;

        scrollRect.verticalScrollbar = scrollbar;
        scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        scrollRect.verticalScrollbarSpacing = 4f;

        return bodyTxt;
    }

    private void PopulateBetaDashboard(CommunicationDebriefData debrief, List<EvaluationEvent> events)
    {
        var activeEvents = events ?? GetEvaluationEvents();

        // Dropped cotton count tracks actual outside-basin cotton drops only (never reused cotton balls).
        int droppedCottons = CountViolations(activeEvents, ClinicalViolationType.Contaminated_Drop_Outside_Basin);
        if (droppedCottons == 0)
        {
            int fallbackDrops = GetAffectedCottonCount();
            if (fallbackDrops > 0 && CountViolations(activeEvents, ClinicalViolationType.Reused_Cotton_Ball) == 0)
                droppedCottons = fallbackDrops;
        }

        // Run Tree 1 (Communication) + Trees 2 & 3 (4-Pillar & Cross-Pillar Feedback).
        var commFeedback = BuildCommunicationFeedback(debrief, activeEvents);
        feedbackReport = SummaryFeedbackEngine.GenerateReport(matrixResult, activeEvents, commFeedback, droppedCottons);

        int totalDrops = GetTotalToolDropCount();
        var dropEntries = GetToolDropBreakdownEntries();
        if (totalDrops == 0 && dropEntries.Count == 0)
        {
            var dropEvents = FilterEventsByType(activeEvents, ClinicalViolationType.Floor_Drop_Instrument);
            if (dropEvents.Count > 0)
            {
                totalDrops = dropEvents.Count;
                foreach (var grp in dropEvents.GroupBy(e => CleanToolDropName(e)))
                {
                    dropEntries.Add(new ToolDropSummaryEntry { toolName = grp.Key, dropCount = grp.Count() });
                }
            }
        }

        if (betaToolsDroppedPillBg != null) betaToolsDroppedPillBg.gameObject.SetActive(false);

        // Page 1: purely factual run record
        PopulateBetaDialogueSection(debrief, activeEvents, commFeedback);
        PopulateBetaPerinealSection(activeEvents, droppedCottons);
        PopulateBetaDrapingAndTableSection(activeEvents, dropEntries, totalDrops);

        // Page 2: communication profile
        PopulateBetaPage2Communication(debrief, commFeedback);

        // Page 3: session profile
        PopulateBetaPage3Competency(feedbackReport);
    }

    private static CommunicationFeedbackResult BuildCommunicationFeedback(CommunicationDebriefData debrief, List<EvaluationEvent> events)
    {
        bool hasInadequate = CountViolations(events, ClinicalViolationType.Inadequate_Dialogue) > 0;
        bool hasSuboptimal = CountViolations(events, ClinicalViolationType.Suboptimal_Dialogue) > 0;

        bool hasDebriefScores = debrief != null &&
            (debrief.compositeScore > 0f || debrief.professionalismPercent > 0f ||
             debrief.empathyPercent > 0f || debrief.clarityPercent > 0f ||
             (debrief.decisionEntries != null && debrief.decisionEntries.Count > 0));

        List<CommunicationSlotInput> slotInputs = null;
        if (debrief?.decisionEntries != null && debrief.decisionEntries.Count > 0)
        {
            slotInputs = new List<CommunicationSlotInput>(debrief.decisionEntries.Count);
            for (int i = 0; i < debrief.decisionEntries.Count; i++)
            {
                var entry = debrief.decisionEntries[i];
                if (entry == null) continue;
                slotInputs.Add(new CommunicationSlotInput
                {
                    slotIndex = (int)entry.category,
                    slotLabel = entry.slotLabel,
                    selectedPhrase = entry.selectedPhrase,
                    isWeak = entry.isSuboptimalOrWrong
                });
            }
        }

        return SummaryFeedbackEngine.EvaluateCommunication(
            hasDebriefScores ? debrief.professionalismPercent : (float?)null,
            hasDebriefScores ? debrief.empathyPercent : (float?)null,
            hasDebriefScores ? debrief.clarityPercent : (float?)null,
            hasDebriefScores ? debrief.compositeScore : (float?)null,
            hasInadequateViolation: hasInadequate,
            hasSuboptimalViolation: hasSuboptimal,
            slots: slotInputs);
    }

    private void PopulateBetaDialogueSection(CommunicationDebriefData debrief, List<EvaluationEvent> events, CommunicationFeedbackResult commFeedback)
    {
        if (betaDialogueTierPillBg != null) betaDialogueTierPillBg.gameObject.SetActive(false);

        if (betaDialogueSentenceText != null)
        {
            string builtSentence = BuildAssembledDialogueSentence(debrief);
            betaDialogueSentenceText.text = string.IsNullOrEmpty(builtSentence)
                ? "<color=#94A3B8><b>Built Sentence:</b></color>  <i>No patient dialogue statement was submitted.</i>"
                : $"<color=#94A3B8><b>Built Sentence:</b></color>  \"{builtSentence}\"";
        }

        if (betaDialogueFeedbackText != null)
        {
            // Page 1 shows factual Step 1 catches only (no communication feedback paragraphs).
            var earlyCatches = new List<string>();
            if (events != null)
            {
                foreach (var e in events)
                {
                    if (e == null || e.isCorrect) continue;
                    if (e.violationType == ClinicalViolationType.Tool_Handled_Before_Consent.ToString())
                    {
                        string item = CleanToolDropName(e);
                        earlyCatches.Add($"Handled {item} before completing patient briefing");
                    }
                }
            }

            var grouped = GroupBulletsAll(earlyCatches);
            betaDialogueFeedbackText.text = grouped.Count > 0
                ? string.Join("   ", grouped)
                : string.Empty;
        }
    }

    private void PopulateBetaPage2Communication(CommunicationDebriefData debrief, CommunicationFeedbackResult comm)
    {
        if (comm == null) return;

        if (betaP2StatementText != null)
        {
            string builtSentence = BuildAssembledDialogueSentence(debrief);
            betaP2StatementText.text = string.IsNullOrEmpty(builtSentence)
                ? "<i>No patient consent statement was recorded in Step 1.</i>"
                : $"\"{builtSentence}\"";
        }

        ApplyCriterionBar(betaP2ProfSegments, betaP2ProfLabelText, comm.professionalismLevel, comm.professionalismLabel);
        ApplyCriterionBar(betaP2EmpSegments,  betaP2EmpLabelText,  comm.empathyLevel,         comm.empathyLabel);
        ApplyCriterionBar(betaP2ClarSegments, betaP2ClarLabelText, comm.clarityLevel,         comm.clarityLabel);

        GetCompetencyColors(comm.level, out Color levelFg, out _);
        if (betaP2DebriefAccent != null) betaP2DebriefAccent.color = levelFg;

        if (betaP2ArchetypeHeaderText != null)
        {
            betaP2ArchetypeHeaderText.color = levelFg;
            string critPrefix = comm.isCritical ? "CRITICAL  •  " : string.Empty;
            betaP2ArchetypeHeaderText.text = $"CLINICAL COMMUNICATION DEBRIEF  •  {critPrefix}{comm.archetypeTitle}";
        }

        if (betaP2DebriefBodyText != null)
        {
            var sb = new StringBuilder();
            sb.Append(comm.rationale);

            if (comm.nextRunFocusTips != null && comm.nextRunFocusTips.Count > 0)
            {
                sb.Append("\n<color=#FBBF24><b>Next-Run Focus:</b></color>");
                int count = Mathf.Min(2, comm.nextRunFocusTips.Count);
                for (int i = 0; i < count; i++)
                {
                    sb.Append("\n• ").Append(comm.nextRunFocusTips[i]);
                }
            }
            else if (comm.level == CompetencyLevel.Optimal)
            {
                sb.Append("\n<color=#34D399><b>✓ Recorded:</b></color> All three briefing elements (role introduction, two-way patient ID verification, and sensory preparation) were included in this run.");
            }

            betaP2DebriefBodyText.text = sb.ToString();
        }
    }

    private void PopulateBetaPage3Competency(SummaryFeedbackReport report)
    {
        if (report == null) return;

        // Top Banner: Overall Session Profile + Tree 3 Key Clinical Takeaway
        GetCompetencyColors(report.overallLevel, out Color overallFg, out Color overallBg);
        if (betaP3OverallAccent != null) betaP3OverallAccent.color = overallFg;
        ApplySegmentedBar(betaP3OverallSegments, report.overallSegments, overallFg);
        if (betaP3OverallCriticalChip != null) betaP3OverallCriticalChip.SetActive(report.hasCritical);
        SetPill(betaP3OverallPillBg, betaP3OverallPillText, report.overallLevelLabel, overallFg, overallBg);

        if (betaP3TakeawayText != null)
        {
            betaP3TakeawayText.text =
                $"<color=#7DD3FC><b>Key Takeaway:</b></color> {report.keyClinicalTakeaway}";
        }

        // 2x2 Grid: Sterility (Primary), Sequence, Technique, Communication
        if (report.pillars == null) return;
        for (int i = 0; i < 4 && i < report.pillars.Count; i++)
        {
            var pillar = report.pillars[i];
            if (pillar == null) continue;

            GetCompetencyColors(pillar.level, out Color pFg, out Color pBg);

            if (betaP3PillarAccents != null && i < betaP3PillarAccents.Length && betaP3PillarAccents[i] != null)
                betaP3PillarAccents[i].color = pFg;

            if (betaP3PillarTitleTexts != null && i < betaP3PillarTitleTexts.Length && betaP3PillarTitleTexts[i] != null)
                betaP3PillarTitleTexts[i].text = pillar.isPrimary
                    ? $"{pillar.title}  <color=#94A3B8>(Primary)</color>"
                    : pillar.title;

            if (betaP3PillarCriticalChips != null && i < betaP3PillarCriticalChips.Length && betaP3PillarCriticalChips[i] != null)
                betaP3PillarCriticalChips[i].SetActive(pillar.isCritical);

            if (betaP3PillarPillBgs != null && betaP3PillarPillTexts != null &&
                i < betaP3PillarPillBgs.Length && i < betaP3PillarPillTexts.Length)
            {
                SetPill(betaP3PillarPillBgs[i], betaP3PillarPillTexts[i], pillar.levelLabel, pFg, pBg);
            }

            if (betaP3PillarSegments != null && betaP3PillarSegments.Length >= (i + 1) * 4)
            {
                for (int s = 0; s < 4; s++)
                {
                    var seg = betaP3PillarSegments[i * 4 + s];
                    if (seg != null) seg.color = s < pillar.segments ? pFg : ColSegmentEmpty;
                }
            }

            if (betaP3PillarFeedbackTexts != null && i < betaP3PillarFeedbackTexts.Length && betaP3PillarFeedbackTexts[i] != null)
                betaP3PillarFeedbackTexts[i].text = pillar.feedbackText;
        }
    }

    private static void ApplyCriterionBar(Image[] segments, TMP_Text anchorLabel, CriterionBarLevel level, string labelText)
    {
        Color fill = GetCriterionBarColor(level);
        ApplySegmentedBar(segments, (int)level, fill);
        if (anchorLabel != null)
        {
            anchorLabel.text = labelText;
            anchorLabel.color = fill;
        }
    }

    private static void ApplySegmentedBar(Image[] segments, int filledCount, Color fillColor)
    {
        if (segments == null) return;
        for (int i = 0; i < segments.Length; i++)
        {
            if (segments[i] != null)
                segments[i].color = i < filledCount ? fillColor : ColSegmentEmpty;
        }
    }

    private static Color GetCriterionBarColor(CriterionBarLevel level)
    {
        switch (level)
        {
            case CriterionBarLevel.Strong: return ColGreenBright;
            case CriterionBarLevel.Adequate: return ColAmberBright;
            case CriterionBarLevel.Developing: return ColOrangeBright;
            default: return ColRedBright;
        }
    }

    private static void GetCompetencyColors(CompetencyLevel level, out Color fg, out Color bg)
    {
        switch (level)
        {
            case CompetencyLevel.Optimal:
                fg = ColGreenBright;
                bg = ColGreenPillBg;
                break;
            case CompetencyLevel.Suboptimal:
                fg = ColAmberBright;
                bg = ColAmberPillBg;
                break;
            case CompetencyLevel.NeedsPractice:
                fg = ColOrangeBright;
                bg = ColOrangePillBg;
                break;
            default:
                fg = ColRedBright;
                bg = ColRedPillBg;
                break;
        }
    }

    private static string BuildAssembledDialogueSentence(CommunicationDebriefData debrief)
    {
        if (debrief?.decisionEntries == null || debrief.decisionEntries.Count == 0)
            return string.Empty;

        var parts = new List<string>();
        foreach (var entry in debrief.decisionEntries)
        {
            if (entry != null && !string.IsNullOrWhiteSpace(entry.selectedPhrase))
            {
                parts.Add(entry.selectedPhrase.Trim());
            }
        }
        return string.Join(" ", parts);
    }

    private void PopulateBetaPerinealSection(List<EvaluationEvent> events, int droppedCottons)
    {
        if (betaCottonPillBg != null) betaCottonPillBg.gameObject.SetActive(false);

        if (betaPerinealBodyText == null) return;

        var rawFaults = new List<string>();
        int loggedCottonDrops = 0;

        foreach (var e in events)
        {
            if (e == null || e.isCorrect) continue;

            if (e.violationType == ClinicalViolationType.Out_Of_Order_Stroke.ToString())
            {
                string detail = CleanFaultText(e.detail);
                rawFaults.Add(!string.IsNullOrEmpty(detail) ? detail : CleanFaultText(e.action));
            }
            else if (e.violationType == ClinicalViolationType.Reverse_Wipe_Direction.ToString())
            {
                string detail = CleanFaultText(e.detail);
                rawFaults.Add(!string.IsNullOrEmpty(detail)
                    ? detail
                    : "Wiped directional stroke in reverse (top to bottom required)");
            }
            else if (e.violationType == ClinicalViolationType.Wrong_Washing_Area.ToString())
            {
                string detail = CleanFaultText(e.detail);
                if (string.IsNullOrEmpty(detail)) detail = CleanFaultText(e.action);
                if (!detail.StartsWith("Water Wash", StringComparison.OrdinalIgnoreCase) &&
                    !detail.StartsWith("Antiseptic Rinse", StringComparison.OrdinalIgnoreCase))
                {
                    detail = detail.StartsWith("Poured", StringComparison.OrdinalIgnoreCase)
                        ? $"Water Wash: {detail}"
                        : $"Water Wash: Poured onto {detail} instead of perineum";
                }
                rawFaults.Add(detail);
            }
            else if (e.violationType == ClinicalViolationType.Wrong_Antiseptic_Solution.ToString())
            {
                string detail = CleanFaultText(e.detail);
                rawFaults.Add(!string.IsNullOrEmpty(detail) ? detail : "Applied wrong antiseptic solution for current step");
            }
            else if (e.violationType == ClinicalViolationType.Forceps_Transfer_Error.ToString())
            {
                string detail = CleanFaultText(e.detail);
                string action = CleanFaultText(e.action);
                bool isJarError =
                    (!string.IsNullOrEmpty(detail) && (detail.IndexOf("Handling", StringComparison.OrdinalIgnoreCase) >= 0 || detail.IndexOf("jar", StringComparison.OrdinalIgnoreCase) >= 0 || detail.IndexOf("Iodine_", StringComparison.OrdinalIgnoreCase) >= 0)) ||
                    (!string.IsNullOrEmpty(action) && (action.IndexOf("Handling", StringComparison.OrdinalIgnoreCase) >= 0 || action.IndexOf("jar", StringComparison.OrdinalIgnoreCase) >= 0));
                if (isJarError)
                {
                    rawFaults.Add(!string.IsNullOrEmpty(detail) && detail.IndexOf("jar", StringComparison.OrdinalIgnoreCase) >= 0
                        ? detail
                        : "Placed Handling forceps inside cotton jar (use Pickup forceps)");
                }
                else
                {
                    rawFaults.Add(!string.IsNullOrEmpty(detail)
                        ? $"Used Pickup forceps on perineum ({detail})"
                        : "Used Pickup forceps on perineum (use Handling forceps)");
                }
            }
            else if (e.violationType == ClinicalViolationType.Reused_Cotton_Ball.ToString())
            {
                string detail = CleanFaultText(e.detail);
                rawFaults.Add(!string.IsNullOrEmpty(detail)
                    ? detail
                    : "Reused a previously used cotton ball");
            }
            else if (e.violationType == ClinicalViolationType.Contaminated_Drop_Outside_Basin.ToString())
            {
                loggedCottonDrops++;
                rawFaults.Add("Cotton ball dropped outside waste basin");
            }
            else if (e.violationType == ClinicalViolationType.Floor_Drop_Instrument.ToString() && e.step >= 2 && e.step <= 5)
            {
                string toolName = CleanToolDropName(e);
                if (toolName.IndexOf("cotton", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    rawFaults.Add($"CRITICAL — Instrument dropped on floor: {toolName}");
                }
            }
        }

        if (loggedCottonDrops == 0 && droppedCottons > 0)
        {
            for (int i = 0; i < droppedCottons; i++)
                rawFaults.Add("Cotton ball dropped outside waste basin");
        }

        var bullets = GroupBulletsAll(rawFaults);
        if (bullets.Count == 0)
        {
            betaPerinealBodyText.text =
                "<color=#34D399><b>✓ No Cleaning Deviations Recorded</b></color>\n" +
                "• All 9 cleansing strokes (7.5% scrub and 10% paint), warm water wash, and antiseptic rinse were completed.";
        }
        else
        {
            betaPerinealBodyText.text =
                "<color=#F87171><b>Recorded Cleaning Catches:</b></color>\n" +
                string.Join("\n", bullets);
        }

        ResetParentScrollToTop(betaPerinealBodyText);
    }

    private void PopulateBetaDrapingAndTableSection(List<EvaluationEvent> events, List<ToolDropSummaryEntry> dropEntries, int totalDrops)
    {
        if (betaDrapingTablePillBg != null) betaDrapingTablePillBg.gameObject.SetActive(false);

        var drapeAndDropCatches = new List<string>();
        var tablePrepLines = new List<string>();
        string tablePrepCompletedDetail = null;

        foreach (var e in events)
        {
            if (e == null) continue;

            if (e.isCorrect)
            {
                if (!string.IsNullOrEmpty(e.action) &&
                    e.action.IndexOf("Mayo table setup confirmed", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    !string.IsNullOrEmpty(e.detail))
                {
                    tablePrepCompletedDetail = CleanFaultText(e.detail);
                }
                continue;
            }

            if (e.violationType == ClinicalViolationType.Out_Of_Order_Drape.ToString())
            {
                drapeAndDropCatches.Add(FormatOutOfOrderDrapeCatch(e.detail, e.action));
            }
            else if (e.violationType == ClinicalViolationType.One_Handed_Drape_Violation.ToString())
            {
                bool isMayo = (!string.IsNullOrEmpty(e.detail) && e.detail.IndexOf("Mayo", StringComparison.OrdinalIgnoreCase) >= 0) ||
                              (!string.IsNullOrEmpty(e.action) && e.action.IndexOf("Mayo", StringComparison.OrdinalIgnoreCase) >= 0);
                drapeAndDropCatches.Add(isMayo
                    ? "Draping: Handled Mayo Stand drape with 1 hand"
                    : "Draping: Handled mother drape with 1 hand");
            }
            else if (e.violationType == ClinicalViolationType.Unsterile_Mayo_Placement_Violation.ToString())
            {
                string detail = CleanFaultText(e.detail);
                drapeAndDropCatches.Add(!string.IsNullOrEmpty(detail)
                    ? $"CRITICAL — Mayo Stand: {detail}"
                    : "CRITICAL — Mayo Stand: Placed instrument before draping the Mayo stand");
            }
            else if (e.violationType == ClinicalViolationType.Incorrect_Table_Slot.ToString())
            {
                string detail = CleanFaultText(e.detail);
                if (!string.IsNullOrEmpty(detail) && detail.StartsWith("Try ", StringComparison.OrdinalIgnoreCase))
                {
                    tablePrepLines.Add($"• Table Prep ({detail})");
                }
                else if (!string.IsNullOrEmpty(detail) && detail.Contains(";"))
                {
                    foreach (var part in detail.Split(';'))
                    {
                        string trimmed = part.Trim();
                        if (!string.IsNullOrEmpty(trimmed))
                            tablePrepLines.Add($"• Table Prep: {trimmed}");
                    }
                }
                else
                {
                    tablePrepLines.Add(!string.IsNullOrEmpty(detail)
                        ? $"• Table Prep: {detail}"
                        : "• Table Prep: Misplaced instrument on Mayo tray");
                }
            }
            else if (e.violationType == ClinicalViolationType.Floor_Drop_Instrument.ToString() && (e.step >= 6 || e.step == 0))
            {
                string toolName = CleanToolDropName(e);
                if (toolName.IndexOf("cotton", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    drapeAndDropCatches.Add($"CRITICAL — Instrument dropped on floor: {toolName}");
                }
            }
        }

        // If tool drops were recorded in toolDropBreakdown without matching Step 6/7 events, show them too.
        bool hasAnyDropInEvents = events != null && events.Any(e => e != null && !e.isCorrect && e.violationType == ClinicalViolationType.Floor_Drop_Instrument.ToString());
        if (!hasAnyDropInEvents && totalDrops > 0 && dropEntries != null && dropEntries.Count > 0)
        {
            foreach (var d in dropEntries)
            {
                if (d == null || d.dropCount <= 0) continue;
                for (int i = 0; i < d.dropCount; i++)
                    drapeAndDropCatches.Add($"CRITICAL — Instrument dropped on floor: {d.toolName}");
            }
        }

        if (betaDrapingTableBodyText == null) return;

        var finalBullets = GroupBulletsAll(drapeAndDropCatches);
        if (tablePrepLines.Count > 0)
        {
            finalBullets.AddRange(tablePrepLines);
            if (!string.IsNullOrEmpty(tablePrepCompletedDetail))
            {
                finalBullets.Add($"<color=#34D399>• Table Prep ({tablePrepCompletedDetail})</color>");
            }
        }

        if (finalBullets.Count == 0)
        {
            string tableDoneLine = !string.IsNullOrEmpty(tablePrepCompletedDetail)
                ? $"• Table Prep ({tablePrepCompletedDetail})."
                : "• All 6 surgical instruments were confirmed in their designated slots.";
            betaDrapingTableBodyText.text =
                "<color=#34D399><b>✓ No Draping or Setup Deviations Recorded</b></color>\n" +
                "• All 4 mother zones and the Mayo stand were draped in order.\n" +
                tableDoneLine;
        }
        else
        {
            betaDrapingTableBodyText.text =
                "<color=#F87171><b>Recorded Draping & Setup Catches:</b></color>\n" +
                string.Join("\n", finalBullets);
        }

        ResetParentScrollToTop(betaDrapingTableBodyText);
    }

    private static void ResetParentScrollToTop(TMP_Text bodyText)
    {
        if (bodyText == null) return;
        var scrollRect = bodyText.GetComponentInParent<ScrollRect>();
        if (scrollRect == null) return;
        Canvas.ForceUpdateCanvases();
        if (scrollRect.content != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
        }
        scrollRect.verticalNormalizedPosition = 1f;
    }

    private static List<string> GroupBulletsAll(List<string> items)
    {
        var result = new List<string>();
        if (items == null || items.Count == 0) return result;

        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var orderedKeys = new List<string>();
        var displayMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var raw in items)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            string key = raw.Trim();
            if (!counts.ContainsKey(key))
            {
                counts[key] = 0;
                orderedKeys.Add(key);
                displayMap[key] = key;
            }
            counts[key]++;
        }

        for (int i = 0; i < orderedKeys.Count; i++)
        {
            string k = orderedKeys[i];
            int c = counts[k];
            string label = displayMap[k];
            result.Add(c > 1 ? $"• {label} <color=#FBBF24>({c}x)</color>" : $"• {label}");
        }

        return result;
    }

    private static string FormatOutOfOrderDrapeCatch(string detail, string action)
    {
        string src = !string.IsNullOrWhiteSpace(detail) ? detail : action;
        if (string.IsNullOrWhiteSpace(src))
            return "Draping: Placed sterile drape out of sequence";

        // Parse "Target: <Expected>, Placed: <Actual>"
        int targetIdx = src.IndexOf("Target:", StringComparison.OrdinalIgnoreCase);
        int placedIdx = src.IndexOf("Placed:", StringComparison.OrdinalIgnoreCase);
        if (targetIdx >= 0 && placedIdx > targetIdx)
        {
            string expected = src.Substring(targetIdx + 7, placedIdx - (targetIdx + 7)).Trim().TrimEnd(',');
            string placed = src.Substring(placedIdx + 7).Trim();
            return $"Draping: Placed {CleanDrapeZoneLabel(placed)} first/out of order (expected {CleanDrapeZoneLabel(expected)})";
        }

        return $"Draping: {CleanFaultText(src)}";
    }

    private static string CleanDrapeZoneLabel(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "Drape";
        string s = raw.Trim();
        int paren = s.IndexOf('(');
        if (paren > 0) s = s.Substring(0, paren).Trim();
        if (s.Length > 2 && char.IsDigit(s[0]) && s[1] == '.')
            s = s.Substring(2).Trim();
        return s;
    }

    private static string CleanToolDropName(EvaluationEvent e)
    {
        if (e == null) return "Instrument";
        if (!string.IsNullOrWhiteSpace(e.detail))
            return VRDemoGameManager.NormalizeToolDisplayName(CleanFaultText(e.detail));
        if (!string.IsNullOrWhiteSpace(e.action))
        {
            string act = CleanFaultText(e.action);
            if (act.StartsWith("Dropped ", StringComparison.OrdinalIgnoreCase))
                act = act.Substring(8).Trim();
            return VRDemoGameManager.NormalizeToolDisplayName(act);
        }
        return "Instrument";
    }

    private static string CleanFaultText(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        string s = raw.Trim().TrimEnd('.');
        // Strip legacy penalty suffixes like "(-5 pts)" or "(Total tool drops: ...)"
        int tierIdx = s.IndexOf("(Total tool drops:", StringComparison.OrdinalIgnoreCase);
        if (tierIdx >= 0) s = s.Substring(0, tierIdx).Trim();
        int cottonIdx = s.IndexOf("(Affected cottons:", StringComparison.OrdinalIgnoreCase);
        if (cottonIdx >= 0) s = s.Substring(0, cottonIdx).Trim();
        if (s.EndsWith("pts)", StringComparison.OrdinalIgnoreCase))
        {
            int openParen = s.LastIndexOf('(');
            if (openParen > 0) s = s.Substring(0, openParen).Trim();
        }
        return s.TrimEnd('.');
    }

    private static List<string> GroupAndCapBullets(List<string> items, int maxBullets)
    {
        var result = new List<string>();
        if (items == null || items.Count == 0) return result;

        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var orderedKeys = new List<string>();
        var displayMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var raw in items)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            string key = raw.Trim();
            if (!counts.ContainsKey(key))
            {
                counts[key] = 0;
                orderedKeys.Add(key);
                displayMap[key] = key;
            }
            counts[key]++;
        }

        int limit = orderedKeys.Count > maxBullets ? maxBullets - 1 : orderedKeys.Count;
        for (int i = 0; i < limit; i++)
        {
            string k = orderedKeys[i];
            int c = counts[k];
            string label = displayMap[k];
            result.Add(c > 1 ? $"• {label} <color=#FBBF24>({c}x)</color>" : $"• {label}");
        }

        if (orderedKeys.Count > limit)
        {
            int remainingTypes = orderedKeys.Count - limit;
            result.Add($"<color=#94A3B8>• and {remainingTypes} more recorded issue{(remainingTypes == 1 ? "" : "s")}</color>");
        }

        return result;
    }

    private List<EvaluationEvent> GetEvaluationEvents()
    {
        if (EvaluationLogger.Instance != null && EvaluationLogger.Instance.events != null && EvaluationLogger.Instance.events.Count > 0)
            return EvaluationLogger.Instance.events;
        if (VRDemoGameManager.LastCompletedRecord?.evaluationEvents != null && VRDemoGameManager.LastCompletedRecord.evaluationEvents.Count > 0)
            return VRDemoGameManager.LastCompletedRecord.evaluationEvents;
        return EvaluationLogger.Instance?.events ?? new List<EvaluationEvent>();
    }

    // Multi-page fallback layout: Page 0 (overall summary)

    private void PopulatePage0_Overview(SimulationScoringRubricSO rubric, CommunicationDebriefData debrief)
    {
        if (page0Overview == null) return;

        int finalScore = GetRecordedFinalScore();
        int totalDeductions = GetRecordedTotalDeductions(finalScore);
        int passScore = rubric != null ? rubric.passThresholdScore : 70;
        int honorsScore = rubric != null ? rubric.honorsThresholdScore : 85;

        Color heroColor = finalScore >= honorsScore ? ColGreenBright : (finalScore >= passScore ? ColAmberBright : ColRedBright);
        Color pillBg = finalScore >= honorsScore ? ColGreenPillBg : (finalScore >= passScore ? ColAmberPillBg : ColRedPillBg);
        string pillText = finalScore >= honorsScore ? "Good performance" : (finalScore >= passScore ? "Passed" : "Needs improvement");
        if (finalScore == 100) pillText = "Excellent";

        if (ovHeroScoreText != null)
        {
            ovHeroScoreText.text = $"{finalScore}<size=55%><color=#7A92AD>/100</color></size>";
            ovHeroScoreText.color = heroColor;
        }
        SetPill(ovCompetencyPillBg, ovCompetencyPillText, pillText, heroColor, pillBg);

        if (ovProgressFill != null)
        {
            EnsureFillableSprite(ovProgressFill);
            ovProgressFill.fillAmount = Mathf.Clamp01(finalScore / 100f);
            ovProgressFill.color = heroColor;
        }

        // Gather stage metrics
        var events = EvaluationLogger.Instance.events ?? new List<EvaluationEvent>();
        int wrongWashCount = CountViolations(events, ClinicalViolationType.Wrong_Washing_Area);
        int washDeduction = SumLegacyDeductionsForTypes(events, ClinicalViolationType.Wrong_Washing_Area);

        int cottonMistakes = CountViolations(events,
            ClinicalViolationType.Out_Of_Order_Stroke,
            ClinicalViolationType.Reverse_Wipe_Direction,
            ClinicalViolationType.Reused_Cotton_Ball,
            ClinicalViolationType.Contaminated_Drop_Outside_Basin,
            ClinicalViolationType.Forceps_Transfer_Error);
        int affectedCottons = GetAffectedCottonCount();
        int cottonTierDeduction = GetCottonDeduction(affectedCottons);
        int strokePenalty = SumLegacyDeductionsForTypes(events,
            ClinicalViolationType.Out_Of_Order_Stroke,
            ClinicalViolationType.Reverse_Wipe_Direction);

        int motherDrapeMistakes = CountViolationsForStepAndDetail(events, 6, "Mayo", excludeMatch: true);
        int tableDrapeMistakes = CountViolationsForStepAndDetail(events, 6, "Mayo", excludeMatch: false);

        int tablePrepSlotMistakes = CountViolations(events, ClinicalViolationType.Incorrect_Table_Slot, ClinicalViolationType.Unsterile_Mayo_Placement_Violation);
        int toolDrops = GetTotalToolDropCount();
        int toolDeduction = GetToolDropDeduction(toolDrops);

        bool dialogueOk = debrief == null || (debrief.compositeScore >= 80f && CountViolations(events, ClinicalViolationType.Tool_Handled_Before_Consent) == 0);
        bool washOk = wrongWashCount == 0;
        bool cottonOk = affectedCottons == 0 && cottonMistakes == 0;
        bool perinealOk = washOk && cottonOk;
        bool motherDrapeOk = motherDrapeMistakes == 0;
        bool tableDrapeOk = tableDrapeMistakes == 0;
        bool drapingOk = motherDrapeOk && tableDrapeOk;
        bool tablePrepOk = tablePrepSlotMistakes == 0 && toolDrops == 0;

        // 4 Mandatory Top-Level Stages in Exact Order
        SetStagePill(0, dialogueOk ? "Passed" : "Needs improvement", dialogueOk);
        SetStagePill(1, perinealOk ? "Passed" : "Needs improvement", perinealOk);
        SetStagePill(2, drapingOk ? "Passed" : "Needs improvement", drapingOk);
        SetStagePill(3, tablePrepOk ? "Passed" : "Needs improvement", tablePrepOk);

        // Exact 2 Separated Sub-Rows under Perineal Cleaning
        if (ovPerinealWashSubText != null)
        {
            ovPerinealWashSubText.text = washOk
                ? "<color=#34D399>Passed</color>"
                : $"<color=#FBBF24>{wrongWashCount} wrong area{(washDeduction > 0 ? $" (-{washDeduction})" : "")}</color>";
        }
        if (ovPerinealCottonSubText != null)
        {
            int cottonStagePen = cottonTierDeduction + strokePenalty;
            ovPerinealCottonSubText.text = cottonOk
                ? "<color=#34D399>Passed</color>"
                : $"<color=#FBBF24>{cottonMistakes + affectedCottons} issue(s){(cottonStagePen > 0 ? $" (-{cottonStagePen})" : "")}</color>";
        }

        // Exact 2 Separated Sub-Rows under Draping
        if (ovDrapeMotherSubText != null)
        {
            ovDrapeMotherSubText.text = motherDrapeOk
                ? "<color=#34D399>Passed</color>"
                : $"<color=#FBBF24>{motherDrapeMistakes} error(s)</color>";
        }
        if (ovDrapeTableSubText != null)
        {
            ovDrapeTableSubText.text = tableDrapeOk
                ? "<color=#34D399>Passed</color>"
                : $"<color=#FBBF24>{tableDrapeMistakes} error(s)</color>";
        }

        // Mistake Breakdown Ledger
        if (ovCottonAffectedValueText != null) ovCottonAffectedValueText.text = affectedCottons.ToString();
        if (ovCottonDeductionValueText != null)
        {
            ovCottonDeductionValueText.text = cottonTierDeduction > 0 ? $"-{cottonTierDeduction}" : "0";
            ovCottonDeductionValueText.color = cottonTierDeduction > 0 ? ColRedBright : new Color(0.58f, 0.68f, 0.78f, 1f);
        }

        var dropEntries = GetToolDropBreakdownEntries();
        PopulateToolBreakdownRows(dropEntries, toolDrops);

        if (ovToolDeductionValueText != null)
        {
            ovToolDeductionValueText.text = toolDeduction > 0 ? $"-{toolDeduction}" : "0";
            ovToolDeductionValueText.color = toolDeduction > 0 ? ColRedBright : new Color(0.58f, 0.68f, 0.78f, 1f);
        }
        if (ovTotalDeductionsValueText != null)
        {
            ovTotalDeductionsValueText.text = totalDeductions > 0 ? $"-{totalDeductions}" : "0";
            ovTotalDeductionsValueText.color = totalDeductions > 0 ? ColRedBright : ColGreenBright;
        }

        // Clinical Feedback Block
        AssignClinicalFeedback(debrief, washOk, cottonOk, drapingOk, tablePrepSlotMistakes == 0, toolDrops);
    }

    private void PopulateToolBreakdownRows(List<ToolDropSummaryEntry> dropEntries, int totalDrops)
    {
        if (ovToolRowObjects == null) return;

        for (int i = 0; i < ovToolRowObjects.Length; i++)
        {
            if (ovToolRowObjects[i] != null) ovToolRowObjects[i].SetActive(false);
        }

        if (totalDrops == 0 || dropEntries.Count == 0)
        {
            if (ovToolRowObjects.Length > 0 && ovToolRowObjects[0] != null)
            {
                ovToolRowObjects[0].SetActive(true);
                if (ovToolRowLabelTexts[0] != null) ovToolRowLabelTexts[0].text = "Dropped tools";
                if (ovToolRowValueTexts[0] != null) ovToolRowValueTexts[0].text = "0";
            }
            if (ovToolHandlingNoteText != null)
            {
                ovToolHandlingNoteText.gameObject.SetActive(true);
                ovToolHandlingNoteText.text = "All instruments were handled properly.";
            }
            return;
        }

        if (ovToolHandlingNoteText != null) ovToolHandlingNoteText.gameObject.SetActive(false);

        int slotCap = Mathf.Min(ovToolRowObjects.Length, dropEntries.Count);
        for (int i = 0; i < slotCap; i++)
        {
            if (ovToolRowObjects[i] == null) continue;
            ovToolRowObjects[i].SetActive(true);

            // If more than 4 distinct tools dropped, summarize remaining in the last row cleanly
            if (i == slotCap - 1 && dropEntries.Count > ovToolRowObjects.Length)
            {
                int restCount = 0;
                for (int r = i; r < dropEntries.Count; r++) restCount += dropEntries[r].dropCount;
                if (ovToolRowLabelTexts[i] != null) ovToolRowLabelTexts[i].text = "Other tools dropped";
                if (ovToolRowValueTexts[i] != null) ovToolRowValueTexts[i].text = restCount.ToString();
            }
            else
            {
                if (ovToolRowLabelTexts[i] != null) ovToolRowLabelTexts[i].text = $"{dropEntries[i].toolName} dropped";
                if (ovToolRowValueTexts[i] != null) ovToolRowValueTexts[i].text = dropEntries[i].dropCount.ToString();
            }
        }
    }

    private void AssignClinicalFeedback(CommunicationDebriefData debrief, bool washOk, bool cottonOk, bool drapingOk, bool tableSlotsOk, int toolDrops)
    {
        if (ovFeedbackHeadingText == null || ovFeedbackBodyText == null) return;

        if (toolDrops > 0 || !tableSlotsOk)
        {
            ovFeedbackHeadingText.text = "Instrument handling";
            ovFeedbackBodyText.text = "Improper handling or misplacement of instruments can compromise sterility and increase contamination risks. Maintain firm control of instruments over the sterile field.";
        }
        else if (!cottonOk || !washOk)
        {
            ovFeedbackHeadingText.text = "Aseptic perineal cleansing";
            ovFeedbackBodyText.text = "Ensure anterior-to-posterior cleansing over the perineal zone using one fresh cotton ball per stroke and discarding cleanly into the waste basin.";
        }
        else if (!drapingOk)
        {
            ovFeedbackHeadingText.text = "Sterile draping technique";
            ovFeedbackBodyText.text = "Unfold sterile linen using both hands and drape anatomical zones and the Mayo stand in proper aseptic order.";
        }
        else if (debrief != null && debrief.compositeScore < 80f)
        {
            ovFeedbackHeadingText.text = "Therapeutic communication";
            ovFeedbackBodyText.text = "Verify two patient identifiers, introduce your nursing role clearly, and explain expected physical sensations before beginning care.";
        }
        else
        {
            ovFeedbackHeadingText.text = "Optimal sterile adherence";
            ovFeedbackBodyText.text = "All communication checks, perineal cleansing strokes, sterile drapes, and instrument placements met aseptic protocol standards.";
        }
    }

    private void SetStagePill(int idx, string text, bool passed)
    {
        if (ovStagePillBgs == null || idx >= ovStagePillBgs.Length) return;
        Color fg = passed ? ColGreenBright : ColAmberBright;
        Color bg = passed ? ColGreenPillBg : ColAmberPillBg;
        SetPill(ovStagePillBgs[idx], ovStagePillTexts != null && idx < ovStagePillTexts.Length ? ovStagePillTexts[idx] : null, text, fg, bg);
    }

    private static void SetPill(Image bg, TMP_Text label, string text, Color fg, Color fill)
    {
        if (bg != null)
        {
            if (bg.sprite == null) bg.sprite = GetRoundedSprite();
            bg.type = Image.Type.Sliced;
            bg.color = fill;
        }
        if (label != null)
        {
            label.text = text;
            label.color = fg;
        }
    }

    // Page 1 fallback: dialogue details

    private void PopulatePage1_Dialogue(CommunicationDebriefData debrief)
    {
        if (debrief == null)
        {
            debrief = new CommunicationDebriefData
            {
                professionalismPercent = 80f,
                empathyPercent = 80f,
                clarityPercent = 80f,
                compositeScore = 80f,
                personalizedInstructorDebrief = "No communication notes were recorded."
            };
        }

        if (p1OverallRatingText != null)
        {
            string penTxt = debrief.dialogueDeduction > 0 ? $"  <color=#F87171>(-{debrief.dialogueDeduction} pts)</color>" : "  <color=#34D399>(0 deduction)</color>";
            p1OverallRatingText.text = $"Communication score: <b>{Mathf.RoundToInt(debrief.compositeScore)}%</b>{penTxt}";
        }

        if (p1ArchetypeTitleText != null)
        {
            p1ArchetypeTitleText.text = $"{debrief.tierRating}  •  {debrief.archetypeTitle}";
        }

        if (p1DebriefNotesText != null)
        {
            p1DebriefNotesText.text = string.IsNullOrWhiteSpace(debrief.personalizedInstructorDebrief)
                ? "No communication notes were recorded."
                : debrief.personalizedInstructorDebrief;
        }

        SetBar(p1BarProfessionalism, p1TextProfessionalism, debrief.professionalismPercent);
        SetBar(p1BarEmpathy, p1TextEmpathy, debrief.empathyPercent);
        SetBar(p1BarClarity, p1TextClarity, debrief.clarityPercent);

        if (p1CritiquesListText != null)
        {
            p1CritiquesListText.text = BuildDialogueDecisionsMarkup(debrief);
        }
    }

    private static string BuildDialogueDecisionsMarkup(CommunicationDebriefData debrief)
    {
        if (debrief.decisionEntries != null && debrief.decisionEntries.Count > 0)
        {
            var sb = new StringBuilder();
            foreach (var entry in debrief.decisionEntries)
            {
                string statusTag = entry.isSuboptimalOrWrong
                    ? $"<color=#FBBF24>[Needs Review • {entry.selectedScore:0.0}/5]</color>"
                    : $"<color=#34D399>[Optimal • {entry.selectedScore:0.0}/5]</color>";
                sb.AppendLine($"<b>{entry.slotLabel}</b> {statusTag}");
                sb.AppendLine($"<color=#9FB3C8>Q: {entry.promptQuestion}</color>");
                if (entry.isSuboptimalOrWrong)
                {
                    sb.AppendLine($"<color=#F87171>• Your Choice:</color> \"{entry.selectedPhrase}\" — {entry.whyWrongNote}");
                    sb.AppendLine($"<color=#34D399>• Recommended Answer:</color> \"{entry.recommendedPhrase}\"");
                    sb.AppendLine($"<color=#94A3B8>  Why it matters: {entry.clinicalRationale}</color>");
                }
                else
                {
                    sb.AppendLine($"<color=#E2E8F0>• Your Choice:</color> \"{entry.selectedPhrase}\"");
                    sb.AppendLine($"<color=#94A3B8>  Rationale: {entry.clinicalRationale}</color>");
                }
                sb.AppendLine();
            }
            return sb.ToString().TrimEnd();
        }

        return debrief.specificTokenCritiques.Count > 0
            ? "<b>Phrase observations:</b>\n• " + string.Join("\n• ", debrief.specificTokenCritiques.ToArray())
            : "<b>Phrase observations:</b>\n• No phrase observations were recorded.";
    }

    private void SetBar(Image bar, TMP_Text label, float percentage)
    {
        if (bar != null)
        {
            EnsureFillableSprite(bar);
            bar.fillAmount = Mathf.Clamp01(percentage / 100f);
            bar.color = BarNeutral;
        }

        if (label != null) label.text = $"{Mathf.RoundToInt(percentage)}%";
    }

    private static void EnsureFillableSprite(Image img)
    {
        if (img.sprite == null)
        {
            if (cachedBarSprite == null)
                cachedBarSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f));
            img.sprite = cachedBarSprite;
        }
    }

    // Page 2 fallback: perineal cleaning details

    private void PopulatePage2_Perineal()
    {
        var events = EvaluationLogger.Instance.events ?? new List<EvaluationEvent>();
        int wrongWashCount = CountViolations(events, ClinicalViolationType.Wrong_Washing_Area);
        int affectedCottons = GetAffectedCottonCount();
        int cottonTierDeduction = GetCottonDeduction(affectedCottons);
        int strokes3 = CountCorrectEvents(3, "Stroke");
        int strokes5 = CountCorrectEvents(5, "Stroke");

        if (p2WashCardText != null)
        {
            var washMistakes = FilterEventsByType(events, ClinicalViolationType.Wrong_Washing_Area);
            var sb = new StringBuilder();
            sb.AppendLine("<b>PART 1 — PERINEAL WASHING (Steps 2 & 4)</b>");
            sb.AppendLine($"• {StepStatusLine(2)}");
            sb.AppendLine($"• {StepStatusLine(4)}");
            if (washMistakes.Count == 0)
            {
                sb.AppendLine("<color=#34D399>• Area Compliance: Warm water poured cleanly over perineal area (0 off-target errors).</color>");
            }
            else
            {
                sb.AppendLine($"<color=#F87171>• Off-Target Pouring ({wrongWashCount}x):</color> Poured onto surrounding legs/abdomen during Step 2 wash.");
            }
            p2WashCardText.text = sb.ToString().TrimEnd();
        }

        if (p2CottonCardText != null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>PART 2 — 9-COTTON-BALL CLEANSING TECHNIQUE (Steps 3 & 5)</b>");
            sb.AppendLine($"• Step 3 (7.5% Scrub): {strokes3} strokes  |  Step 5 (10% Paint): {strokes5} strokes");
            sb.AppendLine($"• Cotton balls affected: <b>{affectedCottons}</b>   |   Cotton ball deduction: <b>{(cottonTierDeduction > 0 ? $"<color=#F87171>-{cottonTierDeduction} pts</color>" : "<color=#34D399>0 pts</color>")}</b>");

            var techMistakes = FilterMistakesByKeywords("wipe", "stroke", "cotton", "used", "order", "reverse");
            if (techMistakes.Count == 0)
            {
                sb.AppendLine("<color=#34D399>• Technique Compliance: Clean anterior-to-posterior order preserved with single-use cotton balls.</color>");
            }
            else
            {
                sb.AppendLine($"<color=#FBBF24>• Recorded Issues ({techMistakes.Count}):</color> " + string.Join("; ", techMistakes.Take(3)));
            }
            sb.Append("<color=#9FB3C8>Rationale: Clean-to-dirty strokes and single-use cotton prevent perineal-to-vaginal fecal flora transfer.</color>");
            p2CottonCardText.text = sb.ToString();
        }

        // Legacy fallback fields if an un-upgraded scene uses them
        if (p2StatusSummaryText != null)
        {
            p2StatusSummaryText.text =
                "<b>Steps recorded:</b>\n" +
                StepStatusLine(2) + "\n" +
                StepStatusLine(3, strokes3, "strokes") + "\n" +
                StepStatusLine(4) + "\n" +
                StepStatusLine(5, strokes5, "strokes");
        }
        if (p2MistakesListText != null)
        {
            p2MistakesListText.text = RecordedMistakesText(FilterMistakesByKeywords("wipe", "stroke", "cotton", "wash", "perineal", "iodine"));
        }
    }

    // Page 3 fallback: draping details

    private void PopulatePage3_Draping()
    {
        var events = EvaluationLogger.Instance.events ?? new List<EvaluationEvent>();
        int placedDrapeCount = CountCorrectEvents(6, "Drape");
        int motherMistakes = CountViolationsForStepAndDetail(events, 6, "Mayo", excludeMatch: true);
        int tableMistakes = CountViolationsForStepAndDetail(events, 6, "Mayo", excludeMatch: false);

        if (p3MotherCardText != null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>PART 1 — DRAPING THE MOTHER (4 Anatomical Zones)</b>");
            sb.AppendLine($"• Patient drapes placed: <b>{Mathf.Min(4, placedDrapeCount)} / 4</b> (Buttocks -> Abdomen -> Left Thigh -> Right Thigh)");
            sb.AppendLine(motherMistakes == 0
                ? "<color=#34D399>• Protocol Compliance: Sequential two-handed sterile draping maintained.</color>"
                : $"<color=#F87171>• Recorded Violations ({motherMistakes}):</color> One-handed hold or out-of-order drape placement.");
            p3MotherCardText.text = sb.ToString().TrimEnd();
        }

        if (p3TableCardText != null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>PART 2 — DRAPING THE TABLE (Mayo Stand Sterile Cover)</b>");
            bool mayoDraped = TablePrepManager.Instance != null ? TablePrepManager.Instance.isMayoDraped : placedDrapeCount >= 4;
            sb.AppendLine($"• Mayo stand sterile drape status: <b>{(mayoDraped ? "<color=#34D399>Draped & Sterile</color>" : "<color=#FBBF24>Not Completed</color>")}</b>");
            sb.AppendLine(tableMistakes == 0
                ? "<color=#34D399>• Technique Compliance: Mayo stand draped properly before placing any surgical tools.</color>"
                : $"<color=#F87171>• Recorded Violations ({tableMistakes}):</color> Improper 1-handed drape or instrument placed on bare Mayo stand.");
            sb.Append("<color=#9FB3C8>Rationale: Maintaining a sterile barrier over both mother and Mayo tray isolates the surgical field.</color>");
            p3TableCardText.text = sb.ToString();
        }

        if (p3StatusSummaryText != null)
        {
            p3StatusSummaryText.text =
                "<b>Steps recorded:</b>\n" +
                StepStatusLine(6, placedDrapeCount, "drapes placed");
        }
        if (p3MistakesListText != null)
        {
            p3MistakesListText.text = RecordedMistakesText(FilterMistakesByStep(6));
        }
    }

    // Page 4 fallback: table preparation details

    private void PopulatePage4_TableAndFinal()
    {
        int score = GetRecordedFinalScore();
        var events = EvaluationLogger.Instance.events ?? new List<EvaluationEvent>();
        int wrongSlots = CountViolations(events, ClinicalViolationType.Incorrect_Table_Slot);
        int unsterileMayo = CountViolations(events, ClinicalViolationType.Unsterile_Mayo_Placement_Violation);
        int totalDrops = GetTotalToolDropCount();
        int toolDeduction = GetToolDropDeduction(totalDrops);
        var dropEntries = GetToolDropBreakdownEntries();

        if (p4PlacementsCardText != null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>MAYO TABLE INSTRUMENT PLACEMENTS</b>");
            bool prepDone = TablePrepManager.Instance != null && TablePrepManager.Instance.isTablePrepCompleted;
            sb.AppendLine($"• Setup Confirmation: <b>{(prepDone ? "<color=#34D399>Confirmed Complete</color>" : StepStatusLine(7))}</b>");
            sb.AppendLine($"• Wrong-slot placement attempts: <b>{wrongSlots}</b>   |   Unsterile bare-Mayo breaches: <b>{unsterileMayo}</b>");
            if (wrongSlots == 0 && unsterileMayo == 0)
            {
                sb.AppendLine("<color=#34D399>• Slot Accuracy: All instruments matched their designated tray positions.</color>");
            }
            else
            {
                var step7Mistakes = FilterMistakesByStep(7);
                if (step7Mistakes.Count > 0) sb.AppendLine($"<color=#FBBF24>• Recent Issues:</color> " + string.Join("; ", step7Mistakes.Take(3)));
            }
            p4PlacementsCardText.text = sb.ToString().TrimEnd();
        }

        if (p4DropsCardText != null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>INSTRUMENT HANDLING & DROPS</b>");
            if (totalDrops == 0 || dropEntries.Count == 0)
            {
                sb.AppendLine("• Dropped tools: <b>0</b>   |   Tool deduction: <color=#34D399><b>0 pts</b></color>");
                sb.AppendLine("<color=#34D399>• All instruments were handled properly throughout the simulation.</color>");
            }
            else
            {
                foreach (var entry in dropEntries)
                {
                    sb.AppendLine($"• {entry.toolName} dropped: <b>{entry.dropCount}</b>");
                }
                sb.AppendLine($"• Tool deduction (tiered): <color=#F87171><b>-{toolDeduction} pts</b></color>");
            }
            sb.Append("<color=#9FB3C8>Rationale: Dropping sterile instruments onto non-sterile surfaces contaminates the tray and requires replacement.</color>");
            p4DropsCardText.text = sb.ToString();
        }

        if (p4FinalScoreText != null) p4FinalScoreText.text = $"Recorded score: <b>{score} / 100</b>";
        if (p4OverallMistakesListText != null)
        {
            var allMistakes = GetRecordedMistakeStrings();
            p4OverallMistakesListText.text = allMistakes.Count == 0
                ? "<b>Recorded mistakes (0):</b>\n• No mistakes were recorded by the simulation."
                : $"<b>Recorded mistakes ({allMistakes.Count}):</b>\n• " + string.Join("\n• ", allMistakes.ToArray());
        }
    }

    // Page 5 fallback: decision matrix table

    private void PopulatePage5_Matrix(SimulationScoringRubricSO rubric)
    {
        if (page5Matrix == null) return;
        var config = EvaluationLogger.Instance.Matrix.ToConfig(rubric);
        int legacy = GetRecordedFinalScore();

        if (p5ScoresText != null)
        {
            p5ScoresText.text =
                $"Simulation score (penalty-based): <b>{legacy} / 100</b>     " +
                $"Decision matrix score: <b>{matrixResult.matrixScore:0.0} / 100</b>\n" +
                $"<size=85%>Severe mistakes recorded: {matrixResult.severeCount}  •  [!] = Severe  •  N/A = not assessed</size>";
        }

        BuildMatrixGrid(config);
    }

    private void BuildMatrixGrid(DecisionMatrixConfig config)
    {
        if (p5GridContainer == null) return;
        for (int i = p5GridContainer.childCount - 1; i >= 0; i--) Destroy(p5GridContainer.GetChild(i).gameObject);

        int cols = DecisionMatrixConfig.CriterionCount + 1;
        int rows = config.StepCount + 2;
        const float nameColWidth = 0.32f;
        float critColWidth = (1f - nameColWidth) / DecisionMatrixConfig.CriterionCount;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float x0 = c == 0 ? 0f : nameColWidth + (c - 1) * critColWidth;
                float x1 = c == 0 ? nameColWidth : x0 + critColWidth;
                float y1 = 1f - r / (float)rows, y0 = 1f - (r + 1) / (float)rows;

                Color bg = CellHeader;
                string text;
                bool bold = r == 0 || r == rows - 1 || c == 0;
                var criterion = (MatrixCriterion)(c - 1);
                var cs = c > 0 ? matrixResult.GetCriterion(criterion) : null;

                if (r == 0)
                {
                    text = c == 0 ? "Step" : $"{criterion} ({cs.weight * 100f:0}%)";
                }
                else if (r == rows - 1)
                {
                    text = c == 0 ? "Criterion Score" : cs.applicable ? $"{cs.score:0.0}" : "N/A";
                    if (c > 0) bg = cs.applicable ? CellScored : CellNA;
                }
                else if (c == 0)
                {
                    text = $"{r}. {config.StepName(r)}";
                }
                else
                {
                    var cell = matrixResult.GetCell(r, criterion);
                    if (cell == null || !cell.applicable)
                    {
                        text = "<color=#8A96A8>N/A</color>";
                        bg = CellNA;
                    }
                    else
                    {
                        bg = CellScored;
                        text = $"{cell.score:0}";
                        if (cell.hasSevere) text += " <color=#FFE4E4>[!]</color>";
                        if (cell.usesCommunicationScore) text += " <size=80%>(dialogue)</size>";
                        else if (cell.totalOccurrences > 0) text += $" <size=80%>x{cell.totalOccurrences}</size>";
                    }
                }

                CreateGridCell(r, c, x0, x1, y0, y1, bg, text, bold, c == 0 && r > 0);
            }
        }
    }

    private void CreateGridCell(int r, int c, float x0, float x1, float y0, float y1, Color bg, string text, bool bold, bool leftAlign)
    {
        var cellGo = new GameObject($"Cell_{r}_{c}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        cellGo.layer = p5GridContainer.gameObject.layer;
        var rt = (RectTransform)cellGo.transform;
        rt.SetParent(p5GridContainer, false);
        rt.anchorMin = new Vector2(x0, y0);
        rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = new Vector2(1f, 1f);
        rt.offsetMax = new Vector2(-1f, -1f);
        var img = cellGo.GetComponent<Image>();
        img.color = bg;
        img.raycastTarget = false;

        var textGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGo.layer = cellGo.layer;
        var trt = (RectTransform)textGo.transform;
        trt.SetParent(rt, false);
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(6f, 0f);
        trt.offsetMax = new Vector2(-6f, 0f);
        var tmp = textGo.GetComponent<TextMeshProUGUI>();
        if (p5ScoresText != null) tmp.font = p5ScoresText.font;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 8f;
        tmp.fontSizeMax = 10.5f;
        tmp.fontSize = 10.5f;
        tmp.color = Color.white;
        tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        tmp.alignment = leftAlign ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Ellipsis;
        tmp.raycastTarget = false;
        tmp.text = text;
    }

    // Page 6+ fallback: mistake gallery

    private void PopulateGalleryPage(int galleryPage)
    {
        var mistakes = matrixResult != null ? matrixResult.mistakes : new List<MistakeSummary>();
        int perPage = CardsPerGalleryPage;
        int start = galleryPage * perPage;

        if (p6HeaderText != null)
        {
            p6HeaderText.text = mistakes.Count == 0
                ? "<color=#34D399><b>[OK] No mistakes recorded - nothing to review.</b></color>"
                : $"MISTAKE GALLERY  <size=75%>({mistakes.Count} total, Severe first  •  showing {start + 1}-{Mathf.Min(start + perPage, mistakes.Count)})</size>";
        }

        var matrixSO = EvaluationLogger.Instance.Matrix;
        var config = matrixSO.ToConfig();
        for (int i = 0; i < perPage; i++)
        {
            int idx = start + i;
            bool has = idx < mistakes.Count;
            if (p6Cards != null && i < p6Cards.Length && p6Cards[i] != null) p6Cards[i].SetActive(has);
            if (!has) continue;

            var m = mistakes[idx];
            if (p6Thumbnails != null && i < p6Thumbnails.Length && p6Thumbnails[i] != null)
            {
                var tex = LoadThumbnail(m.captureId);
                p6Thumbnails[i].texture = tex;
                p6Thumbnails[i].color = tex != null ? Color.white : CellNA;
            }

            if (p6CardTexts != null && i < p6CardTexts.Length && p6CardTexts[i] != null)
            {
                bool severe = m.severity == MistakeSeverity.Severe;
                string tag = severe ? "<color=#EF4444><b>[SEVERE]</b></color>" : "<color=#FBBF24><b>[MODERATE]</b></color>";
                string criterion = m.criterion == MatrixCriterion.Unclassified ? "Unclassified" : m.criterion.ToString();
                string fix = EvaluationReportExporter.CorrectTechnique(matrixSO, m.violationType);
                string detail = EvaluationReportExporter.DetailIfInformative(m);
                p6CardTexts[i].text =
                    $"{tag} {criterion}  <color=#9FB3C8>•  Step {m.step}: {config.StepName(m.step)}  •  {m.count}x</color>\n" +
                    $"<color=#F87171>What went wrong:</color> {m.action}{(detail.Length > 0 ? $" ({detail})" : "")}\n" +
                    (string.IsNullOrEmpty(fix) ? "" : $"<color=#34D399>Correct technique:</color> {fix}");
            }
        }
    }

    // Data helpers and lifecycle

    private int GetRecordedFinalScore()
    {
        if (VRDemoGameManager.Instance != null) return Mathf.Clamp(VRDemoGameManager.Instance.currentScore, 0, 100);
        if (VRDemoGameManager.LastCompletedRecord != null) return Mathf.Clamp(VRDemoGameManager.LastCompletedRecord.finalScore, 0, 100);
        return 100;
    }

    private int GetRecordedTotalDeductions(int finalScore)
    {
        if (VRDemoGameManager.Instance != null) return VRDemoGameManager.Instance.TotalDeductions;
        if (VRDemoGameManager.LastCompletedRecord != null && VRDemoGameManager.LastCompletedRecord.totalDeductions > 0)
            return VRDemoGameManager.LastCompletedRecord.totalDeductions;
        return Mathf.Max(0, 100 - finalScore);
    }

    private int GetAffectedCottonCount()
    {
        if (VRDemoGameManager.Instance != null) return VRDemoGameManager.Instance.AffectedCottonBallCount;
        if (VRDemoGameManager.LastCompletedRecord != null) return VRDemoGameManager.LastCompletedRecord.affectedCottonBallCount;
        return 0;
    }

    private static int GetCottonDeduction(int count) => VRDemoGameManager.GetCottonBallTierPenalty(count);

    private int GetTotalToolDropCount()
    {
        if (VRDemoGameManager.Instance != null) return VRDemoGameManager.Instance.TotalToolDropCount;
        if (VRDemoGameManager.LastCompletedRecord != null) return VRDemoGameManager.LastCompletedRecord.totalToolDropCount;
        return 0;
    }

    private static int GetToolDropDeduction(int count) => VRDemoGameManager.GetToolDropTierPenalty(count);

    private List<ToolDropSummaryEntry> GetToolDropBreakdownEntries()
    {
        var result = new List<ToolDropSummaryEntry>();
        if (VRDemoGameManager.Instance != null)
        {
            foreach (var kvp in VRDemoGameManager.Instance.ToolDropCounts)
            {
                if (kvp.Value > 0) result.Add(new ToolDropSummaryEntry { toolName = kvp.Key, dropCount = kvp.Value });
            }
        }
        else if (VRDemoGameManager.LastCompletedRecord?.toolDropBreakdown != null)
        {
            foreach (var e in VRDemoGameManager.LastCompletedRecord.toolDropBreakdown)
            {
                if (e != null && e.dropCount > 0) result.Add(e);
            }
        }
        result.Sort((a, b) => b.dropCount.CompareTo(a.dropCount));
        return result;
    }

    private static int CountViolations(List<EvaluationEvent> events, params ClinicalViolationType[] types)
    {
        int count = 0;
        var set = new HashSet<string>(types.Select(t => t.ToString()));
        foreach (var e in events)
        {
            if (e != null && !e.isCorrect && !string.IsNullOrEmpty(e.violationType) && set.Contains(e.violationType)) count++;
        }
        return count;
    }

    private static int SumLegacyDeductionsForTypes(List<EvaluationEvent> events, params ClinicalViolationType[] types)
    {
        int sum = 0;
        var set = new HashSet<string>(types.Select(t => t.ToString()));
        foreach (var e in events)
        {
            if (e != null && !e.isCorrect && e.legacyPenaltyApplied && set.Contains(e.violationType)) sum += e.legacyPenalty;
        }
        return sum;
    }

    private static List<EvaluationEvent> FilterEventsByType(List<EvaluationEvent> events, ClinicalViolationType type)
    {
        string target = type.ToString();
        return events.Where(e => e != null && !e.isCorrect && e.violationType == target).ToList();
    }

    private static int CountViolationsForStepAndDetail(List<EvaluationEvent> events, int step, string keyword, bool excludeMatch)
    {
        int count = 0;
        foreach (var e in events)
        {
            if (e == null || e.isCorrect || e.step != step) continue;
            bool hasKw = (!string.IsNullOrEmpty(e.detail) && e.detail.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                         (!string.IsNullOrEmpty(e.action) && e.action.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            if (excludeMatch ? !hasKw : hasKw) count++;
        }
        return count;
    }

    private static string RecordedMistakesText(List<string> mistakes)
    {
        return mistakes.Count == 0
            ? "<b>Recorded mistakes (0):</b>\n• No mistakes were recorded in this section."
            : $"<b>Recorded mistakes ({mistakes.Count}):</b>\n• " + string.Join("\n• ", mistakes.ToArray());
    }

    private static string StepStatusLine(int step, int count = -1, string countLabel = null)
    {
        bool completed = false;
        foreach (var t in EvaluationLogger.Instance.stepTimings)
            if (t.step == step && t.endTime >= 0f) { completed = true; break; }

        string name = EvaluationLogger.Instance.Matrix.ToConfig().StepName(step);
        string extra = count >= 0 ? $"  <color=#9FB3C8>({count} {countLabel})</color>" : "";
        return $"Step {step}: {name} — {(completed ? "Completed" : "Not completed")}{extra}";
    }

    private static int CountCorrectEvents(int step, string actionPrefix)
    {
        int n = 0;
        foreach (var e in EvaluationLogger.Instance.events)
            if (e.isCorrect && e.step == step && e.action != null && e.action.StartsWith(actionPrefix)) n++;
        return n;
    }

    private List<string> GetRecordedMistakeStrings()
    {
        if (VRDemoGameManager.Instance != null) return VRDemoGameManager.Instance.mistakeLog;
        if (VRDemoGameManager.LastCompletedRecord?.mistakesMade != null) return VRDemoGameManager.LastCompletedRecord.mistakesMade;
        return new List<string>();
    }

    private List<string> FilterMistakesByStep(int step)
    {
        var matches = new List<string>();
        string prefix = $"Step {step}:";
        foreach (var m in GetRecordedMistakeStrings())
            if (m != null && m.StartsWith(prefix)) matches.Add(m);
        return matches;
    }

    private List<string> FilterMistakesByKeywords(params string[] keywords)
    {
        var matches = new List<string>();
        foreach (var m in GetRecordedMistakeStrings())
        {
            if (string.IsNullOrEmpty(m)) continue;
            string lower = m.ToLowerInvariant();
            foreach (var kw in keywords)
            {
                if (lower.Contains(kw)) { matches.Add(m); break; }
            }
        }
        return matches;
    }

    // Session export controls

    public void SaveEvaluation()
    {
        PreloadAllThumbnails();
        EvaluationReportExporter.SaveSession();
        PlayPageSound();
        RefreshSaveBar();
    }

    public void DontSaveEvaluation()
    {
        PreloadAllThumbnails();
        EvaluationReportExporter.DiscardSession();
        PlayPageSound();
        RefreshSaveBar();
    }

    private void HandleSaveStateChanged(EvaluationReportExporter.SaveState state) => RefreshSaveBar();

    private void RefreshSaveBar()
    {
        var state = EvaluationReportExporter.State;
        bool canChoose = state == EvaluationReportExporter.SaveState.Pending;
        if (p5SaveButton != null) p5SaveButton.gameObject.SetActive(canChoose);
        if (p5DontSaveButton != null) p5DontSaveButton.gameObject.SetActive(canChoose);
        if (p5SaveStatusText == null) return;

        switch (state)
        {
            case EvaluationReportExporter.SaveState.Pending:
                p5SaveStatusText.text = "Save this evaluation (report, CSV, screenshots)?";
                break;
            case EvaluationReportExporter.SaveState.Saved:
                p5SaveStatusText.text = $"<color=#34D399><b>Evaluation saved.</b></color> <size=85%>{EvaluationReportExporter.SavedFolderPath}</size>";
                break;
            case EvaluationReportExporter.SaveState.Discarded:
                p5SaveStatusText.text = "<color=#FBBF24>Evaluation not saved.</color> <size=85%>Temporary screenshots deleted.</size>";
                break;
            default:
                p5SaveStatusText.text = "";
                break;
        }
    }

    private void PreloadAllThumbnails()
    {
        if (matrixResult == null) return;
        foreach (var m in matrixResult.mistakes) LoadThumbnail(m.captureId);
    }

    private Texture2D LoadThumbnail(string captureId)
    {
        if (string.IsNullOrEmpty(captureId)) return null;
        if (thumbnailCache.TryGetValue(captureId, out var cached) && cached != null) return cached;
        var capture = GameplayCaptureService.Instance;
        if (capture == null) return null;
        if (!capture.savedCaptures.TryGetValue(captureId, out string path))
            path = Path.Combine(capture.SessionFolder ?? "", captureId + ".png");
        if (!File.Exists(path)) return null;

        try
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(File.ReadAllBytes(path))) { Destroy(tex); return null; }
            loadedThumbnails.Add(tex);
            thumbnailCache[captureId] = tex;
            return tex;
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SummaryScreen] Could not load capture '{captureId}': {ex.Message}");
            return null;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        EvaluationReportExporter.OnSaveStateChanged -= HandleSaveStateChanged;
        foreach (var t in loadedThumbnails) if (t != null) Destroy(t);
        loadedThumbnails.Clear();
        thumbnailCache.Clear();
    }

    public void RestartSimulation()
    {
        if (isTransitioningScene) return;
        isTransitioningScene = true;
        EvaluationReportExporter.DiscardSession();
        PlayPageSound();
        Debug.Log("[SummaryScreen] Restarting simulation into MainScene...");
        VRSceneTransitionFader.FadeToScene("MainScene");
    }

    public void ReturnToMainMenu()
    {
        if (isTransitioningScene) return;
        isTransitioningScene = true;
        EvaluationReportExporter.DiscardSession();
        PlayPageSound();
        Debug.Log("[SummaryScreen] Returning to Main Menu...");
        VRSceneTransitionFader.FadeToScene("MenuScene");
    }

    public void ExitSimulation()
    {
        if (isTransitioningScene) return;
        isTransitioningScene = true;
        EvaluationReportExporter.DiscardSession();
        PlayPageSound();
        Debug.Log("[SummaryScreen] Exiting application...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void PlayPageSound()
    {
        if (audioSource != null && pageFlipSound != null) audioSource.PlayOneShot(pageFlipSound);
    }
}
