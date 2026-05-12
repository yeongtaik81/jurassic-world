using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DinoFrontierRanch.Data;
using DinoFrontierRanch.Farm;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DinoFrontierRanch.Runtime
{
    public sealed class DinoRanchPrototype : MonoBehaviour
    {
        private const float TickInterval = 10f;
        private const float DefaultZoom = 0.84f;
        private const float FocusZoom = 1.14f;
        private const float MinZoom = 0.30f;
        private const float MaxZoom = 1.72f;
        private static readonly Vector2 ReferenceResolution = new Vector2(1280f, 720f);
        private static readonly Vector2 MapBaseSize = new Vector2(2000f, 1050f);
        private static readonly Vector2 MapVisualBias = Vector2.zero;

        private static readonly Color CanvasSky = new Color(0.80f, 0.94f, 1.00f, 1f);
        private static readonly Color PageTint = new Color(0.72f, 0.89f, 1.00f, 1f);
        private static readonly Color PanelWarm = new Color(1.00f, 0.98f, 0.94f, 0.985f);
        private static readonly Color PanelMint = new Color(0.92f, 0.99f, 0.91f, 0.98f);
        private static readonly Color PanelBlue = new Color(0.91f, 0.97f, 1.00f, 0.98f);
        private static readonly Color OutlineBrown = new Color(0.55f, 0.43f, 0.24f, 0.74f);
        private static readonly Color ShadowBrown = new Color(0.33f, 0.23f, 0.12f, 0.20f);
        private static readonly Color TextDark = new Color(0.25f, 0.21f, 0.15f, 1f);
        private static readonly Color TextMuted = new Color(0.46f, 0.41f, 0.31f, 1f);
        private static readonly Color CreditGold = new Color(0.97f, 0.81f, 0.32f, 1f);
        private static readonly Color FeedMint = new Color(0.59f, 0.84f, 0.59f, 1f);
        private static readonly Color ProgressBlue = new Color(0.40f, 0.74f, 0.97f, 1f);
        private static readonly Color DangerRed = new Color(0.90f, 0.48f, 0.41f, 1f);
        private static readonly Color CloudWhite = new Color(1f, 1f, 1f, 0.90f);
        private static readonly Color GlowCream = new Color(1f, 0.98f, 0.90f, 0.34f);

        private readonly Dictionary<string, Rect> zoneBaseRects = new Dictionary<string, Rect>
        {
            { "main_lab", new Rect(520f, 35f, 305f, 220f) },
            { "herbivore_lab", new Rect(90f, 155f, 330f, 195f) },
            { "pterosaur_lab", new Rect(35f, 65f, 190f, 235f) },
            { "carnivore_lab", new Rect(760f, 115f, 275f, 205f) },
            { "battle_gate", new Rect(965f, 165f, 250f, 220f) },
            { "herbivore_pen", new Rect(150f, 235f, 405f, 220f) },
            { "carnivore_pen", new Rect(650f, 285f, 410f, 250f) },
            { "farm_district", new Rect(115f, 510f, 520f, 280f) },
            { "zoo_district", new Rect(680f, 575f, 475f, 245f) },
            { "marine_lab", new Rect(960f, 385f, 405f, 275f) }
        };

        private readonly Dictionary<string, string> zoneTitles = new Dictionary<string, string>
        {
            { "main_lab", "메인 연구소" },
            { "herbivore_lab", "초식 연구소" },
            { "pterosaur_lab", "익룡 연구소" },
            { "carnivore_lab", "육식 연구소" },
            { "battle_gate", "전투 게이트" },
            { "herbivore_pen", "초식 우리" },
            { "carnivore_pen", "육식 우리" },
            { "farm_district", "채소 평원" },
            { "zoo_district", "고기 동물원" },
            { "marine_lab", "해양 연구소" }
        };

        private readonly Dictionary<string, Color> zoneAccents = new Dictionary<string, Color>
        {
            { "main_lab", new Color(0.73f, 0.57f, 0.20f, 1f) },
            { "herbivore_lab", new Color(0.35f, 0.67f, 0.27f, 1f) },
            { "pterosaur_lab", new Color(0.24f, 0.68f, 0.78f, 1f) },
            { "carnivore_lab", new Color(0.72f, 0.40f, 0.28f, 1f) },
            { "battle_gate", new Color(0.78f, 0.35f, 0.31f, 1f) },
            { "herbivore_pen", new Color(0.30f, 0.62f, 0.24f, 1f) },
            { "carnivore_pen", new Color(0.60f, 0.33f, 0.20f, 1f) },
            { "farm_district", new Color(0.36f, 0.63f, 0.25f, 1f) },
            { "zoo_district", new Color(0.61f, 0.41f, 0.19f, 1f) },
            { "marine_lab", new Color(0.20f, 0.57f, 0.78f, 1f) }
        };

        private readonly Dictionary<string, string> zoneIconResources = new Dictionary<string, string>
        {
            { "main_lab", "Art/Icons/main_lab_v2" },
            { "herbivore_lab", "Art/Icons/herbivore_v2" },
            { "pterosaur_lab", "Art/Icons/pterosaur_v2" },
            { "carnivore_lab", "Art/Icons/carnivore_v2" },
            { "battle_gate", "Art/Icons/battle_gate_v2" },
            { "herbivore_pen", "Art/Icons/herbivore_v2" },
            { "carnivore_pen", "Art/Icons/carnivore_v2" },
            { "farm_district", "Art/Icons/farm_v2" },
            { "zoo_district", "Art/Icons/zoo_v2" },
            { "marine_lab", "Art/Icons/marine_v2" }
        };

        private readonly List<Vector2> herbivoreTokenAnchors = new List<Vector2>
        {
            new Vector2(340f, 500f),
            new Vector2(430f, 544f),
            new Vector2(530f, 516f),
            new Vector2(410f, 622f),
            new Vector2(560f, 604f)
        };

        private readonly List<Vector2> carnivoreTokenAnchors = new List<Vector2>
        {
            new Vector2(1360f, 504f),
            new Vector2(1476f, 540f),
            new Vector2(1580f, 506f),
            new Vector2(1430f, 636f),
            new Vector2(1586f, 626f)
        };

        private FarmSimulator simulator;
        private FarmGameState state;

        private Font uiFont;
        private Sprite whiteSprite;
        private Sprite roundedPanelSprite;
        private Sprite pillSprite;
        private Sprite mapSprite;
        private Sprite herbivoreDinoSprite;
        private Sprite carnivoreDinoSprite;

        private Canvas rootCanvas;
        private RectTransform topPanel;
        private RectTransform mapViewport;
        private RectTransform mapContent;
        private RectTransform inspectorContent;
        private RectTransform tokenLayer;
        private ScrollRect mapScrollRect;
        private ScrollRect inspectorScrollRect;
        private Image mapImage;

        private Text titleText;
        private Text subtitleText;
        private Text progressText;
        private Text progressMetaText;
        private Image progressFill;
        private RectTransform progressFillShine;
        private Text eventText;
        private Text autosaveText;
        private Text toastText;
        private Image toastBackground;
        private Image inspectorWatermark;
        private Image inspectorPreviewImage;
        private Image inspectorPreviewCardImage;
        private Image inspectorPreviewBackdropImage;
        private Image inspectorPreviewAuraImage;
        private Text inspectorTitleText;
        private Text inspectorHintText;
        private RectTransform inspectorPreviewArtRoot;

        private readonly Dictionary<string, Text> summaryValueTexts = new Dictionary<string, Text>();
        private readonly Dictionary<string, Text> summaryMetaTexts = new Dictionary<string, Text>();
        private readonly Dictionary<string, ZoneView> zones = new Dictionary<string, ZoneView>();
        private readonly List<AnimatedToken> animatedTokens = new List<AnimatedToken>();
        private readonly Dictionary<string, Sprite> zoneIconSprites = new Dictionary<string, Sprite>();

        private string selectedSection = "main_lab";
        private float tickTimer;
        private float toastTimer;
        private string toastMessage = string.Empty;
        private float mapZoom = DefaultZoom;
        private Vector2 currentMapImageOffset = Vector2.zero;
        private bool captureVerificationScreenshot;
        private string verificationScreenshotPath = string.Empty;
        private int verificationScreenshotWidth = 1600;
        private int verificationScreenshotHeight = 900;
        private Camera verificationScreenshotCamera;

        private sealed class ZoneView
        {
            public string Id;
            public Rect BaseRect;
            public RectTransform Root;
            public Image HitImage;
            public Image Highlight;
            public Image Badge;
            public Text BadgeLabel;
            public Image Chip;
            public Text ChipLabel;
            public RectTransform IconRoot;
            public Image IconImage;
            public Color Accent;
        }

        private sealed class AnimatedToken
        {
            public RectTransform Root;
            public Vector2 BasePosition;
            public Vector3 BaseScale;
            public float Phase;
            public float Speed;
            public float BobAmplitude;
            public bool Pulse;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrap()
        {
            if (FindAnyObjectByType<DinoRanchPrototype>() != null)
            {
                return;
            }

            GameObject go = new GameObject("DinoRanchPrototype");
            go.AddComponent<DinoRanchPrototype>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;

            simulator = new FarmSimulator();
            simulator.NotificationRaised += HandleNotification;
            state = simulator.CreateDefaultState();
            ResolveVerificationScreenshotRequest();

            BuildRuntimeUi();
            RefreshAllViews();
        }

        private IEnumerator Start()
        {
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
            ShowWholeMap();

            if (captureVerificationScreenshot)
            {
                yield return CaptureVerificationScreenshot();
            }
        }

        private void OnDestroy()
        {
            if (simulator != null)
            {
                simulator.NotificationRaised -= HandleNotification;
            }
        }

        private void Update()
        {
            if (state == null)
            {
                return;
            }

            tickTimer += Time.deltaTime;
            while (tickTimer >= TickInterval)
            {
                tickTimer -= TickInterval;
                simulator.Tick(state);
                RefreshAllViews();
            }

            if (toastTimer > 0f)
            {
                toastTimer = Mathf.Max(0f, toastTimer - Time.deltaTime);
                if (toastText != null)
                {
                    Color color = toastText.color;
                    color.a = Mathf.Clamp01(toastTimer / 2.2f);
                    toastText.color = color;
                }
                if (toastBackground != null)
                {
                    Color background = toastBackground.color;
                    background.a = 0.9f * Mathf.Clamp01(toastTimer / 2.2f);
                    toastBackground.color = background;
                }
            }
            else if (toastBackground != null && toastBackground.color.a > 0f)
            {
                Color background = toastBackground.color;
                background.a = 0f;
                toastBackground.color = background;
            }

            UpdateAnimatedTokens();
            UpdateZoneSelectionVisuals();
            UpdateAmbientUiMotion();
        }

        private void ResolveVerificationScreenshotRequest()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int index = 0; index < args.Length; index += 1)
            {
                string arg = args[index];
                if (arg == "-dinoRanchScreenshotPath" && index + 1 < args.Length)
                {
                    verificationScreenshotPath = args[index + 1];
                    captureVerificationScreenshot = true;
                    index += 1;
                }
                else if (arg == "-dinoRanchScreenshotWidth" && index + 1 < args.Length)
                {
                    int width;
                    if (int.TryParse(args[index + 1], out width))
                    {
                        verificationScreenshotWidth = Mathf.Max(640, width);
                    }
                    index += 1;
                }
                else if (arg == "-dinoRanchScreenshotHeight" && index + 1 < args.Length)
                {
                    int height;
                    if (int.TryParse(args[index + 1], out height))
                    {
                        verificationScreenshotHeight = Mathf.Max(360, height);
                    }
                    index += 1;
                }
            }

            if (!captureVerificationScreenshot || !string.IsNullOrWhiteSpace(verificationScreenshotPath))
            {
                if (captureVerificationScreenshot)
                {
                    Debug.Log("Verification screenshot requested: " + verificationScreenshotPath + " (" + verificationScreenshotWidth + "x" + verificationScreenshotHeight + ")");
                }
                return;
            }

            verificationScreenshotPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Verification", "dino-ranch-ui.png"));
            Debug.Log("Verification screenshot requested: " + verificationScreenshotPath + " (" + verificationScreenshotWidth + "x" + verificationScreenshotHeight + ")");
        }

        private IEnumerator CaptureVerificationScreenshot()
        {
            Debug.Log("Preparing Dino Ranch verification screenshot capture.");
            yield return null;
            Canvas.ForceUpdateCanvases();
            ShowWholeMap();
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();

            string errorMessage;
            if (TrySaveVerificationScreenshot(out errorMessage))
            {
                Debug.Log("Saved Dino Ranch verification screenshot to: " + verificationScreenshotPath);
            }
            else
            {
                Debug.LogError("Failed to save Dino Ranch verification screenshot: " + errorMessage);
            }
        }

        private bool TrySaveVerificationScreenshot(out string errorMessage)
        {
            if (verificationScreenshotCamera == null)
            {
                errorMessage = "Verification camera was not initialized.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(verificationScreenshotPath))
            {
                errorMessage = "Screenshot path is empty.";
                return false;
            }

            string directory = Path.GetDirectoryName(verificationScreenshotPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            RenderTexture renderTexture = new RenderTexture(verificationScreenshotWidth, verificationScreenshotHeight, 24, RenderTextureFormat.ARGB32);
            renderTexture.name = "DinoRanchVerificationCapture";
            renderTexture.Create();

            Texture2D snapshot = new Texture2D(verificationScreenshotWidth, verificationScreenshotHeight, TextureFormat.RGBA32, false);
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture previousTarget = verificationScreenshotCamera.targetTexture;
            Rect previousPixelRect = verificationScreenshotCamera.pixelRect;
            float previousAspect = verificationScreenshotCamera.aspect;

            try
            {
                verificationScreenshotCamera.targetTexture = renderTexture;
                verificationScreenshotCamera.pixelRect = new Rect(0f, 0f, verificationScreenshotWidth, verificationScreenshotHeight);
                verificationScreenshotCamera.aspect = verificationScreenshotWidth / (float)verificationScreenshotHeight;

                Canvas.ForceUpdateCanvases();
                verificationScreenshotCamera.Render();

                RenderTexture.active = renderTexture;
                snapshot.ReadPixels(new Rect(0f, 0f, verificationScreenshotWidth, verificationScreenshotHeight), 0, 0, false);
                snapshot.Apply(false, false);
                File.WriteAllBytes(verificationScreenshotPath, snapshot.EncodeToPNG());
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception exception)
            {
                errorMessage = exception.Message;
                return false;
            }
            finally
            {
                verificationScreenshotCamera.targetTexture = previousTarget;
                verificationScreenshotCamera.pixelRect = previousPixelRect;
                verificationScreenshotCamera.aspect = previousAspect;
                RenderTexture.active = previousActive;

                Object.Destroy(renderTexture);
                Object.Destroy(snapshot);
            }
        }

        private void BuildRuntimeUi()
        {
            EnsureEventSystem();
            uiFont = LoadBuiltinFont();
            whiteSprite = BuildWhiteSprite();
            roundedPanelSprite = BuildRoundedSprite("RuntimeRoundedPanel", 32, 8);
            pillSprite = BuildRoundedSprite("RuntimePill", 32, 16);
            mapSprite = LoadMapSprite();
            LoadZoneIcons();
            LoadDinoSprites();

            rootCanvas = CreateCanvas();
            BuildBackground(rootCanvas.transform);

            RectTransform contentRoot = CreateRect("ContentRoot", rootCanvas.transform);
            Stretch(contentRoot, 12f, 12f, 12f, 12f);
            VerticalLayoutGroup contentLayout = contentRoot.gameObject.AddComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 8f;
            contentLayout.childControlHeight = true;
            contentLayout.childControlWidth = true;
            contentLayout.childForceExpandHeight = false;
            contentLayout.childForceExpandWidth = true;

            topPanel = CreatePanel("TopPanel", contentRoot, PanelWarm, OutlineBrown, 14, 10, 14, 10);
            LayoutElement topLayout = topPanel.gameObject.AddComponent<LayoutElement>();
            topLayout.preferredHeight = 190f;
            topLayout.flexibleHeight = 0f;
            BuildTopPanel(topPanel);

            RectTransform bodyRow = CreateRect("BodyRow", contentRoot);
            LayoutElement bodyLayout = bodyRow.gameObject.AddComponent<LayoutElement>();
            bodyLayout.flexibleHeight = 1f;
            HorizontalLayoutGroup bodyRowLayout = bodyRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            bodyRowLayout.spacing = 8f;
            bodyRowLayout.childControlHeight = true;
            bodyRowLayout.childControlWidth = true;
            bodyRowLayout.childForceExpandHeight = true;
            bodyRowLayout.childForceExpandWidth = false;

            RectTransform mapPanel = CreatePanel("MapPanel", bodyRow, PanelBlue, OutlineBrown, 10, 8, 10, 10);
            LayoutElement mapPanelLayout = mapPanel.gameObject.AddComponent<LayoutElement>();
            mapPanelLayout.minWidth = 940f;
            mapPanelLayout.preferredWidth = 1236f;
            mapPanelLayout.flexibleWidth = 1.45f;
            mapPanelLayout.flexibleHeight = 1f;
            BuildMapPanel(mapPanel);

            RectTransform sidePanel = CreatePanel("SidePanel", bodyRow, PanelMint, OutlineBrown, 10, 10, 10, 12);
            LayoutElement sideLayout = sidePanel.gameObject.AddComponent<LayoutElement>();
            sideLayout.minWidth = 304f;
            sideLayout.preferredWidth = 320f;
            sideLayout.flexibleWidth = 0.34f;
            sideLayout.flexibleHeight = 1f;
            BuildInspectorPanel(sidePanel);

            BuildToast(rootCanvas.transform);
        }

        private Font LoadBuiltinFont()
        {
            Font bundledFont = Resources.Load<Font>("Fonts/AppleGothic");
            if (bundledFont != null)
            {
                return bundledFont;
            }

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null)
            {
                return font;
            }

            // Older editor versions still expose Arial as the legacy built-in font.
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        private void BuildBackground(Transform parent)
        {
            RectTransform backdrop = CreateRect("Backdrop", parent);
            Stretch(backdrop, 0f, 0f, 0f, 0f);

            Image sky = CreateImage("Sky", backdrop, CanvasSky);
            Stretch(sky.rectTransform, 0f, 0f, 0f, 0f);

            Image blush = CreateImage("SkyBlush", backdrop, new Color(1f, 0.97f, 0.88f, 0.42f));
            Stretch(blush.rectTransform, 0f, 0f, 0f, 0f);
            blush.rectTransform.offsetMin = new Vector2(-120f, Screen.height * 0.54f);
            blush.rectTransform.offsetMax = new Vector2(220f, -24f);

            Image haze = CreateImage("TopHaze", backdrop, new Color(1f, 1f, 1f, 0.28f));
            Stretch(haze.rectTransform, 0f, 0f, 0f, 0f);
            haze.rectTransform.offsetMin = new Vector2(0f, Screen.height * 0.56f);

            Image farHill = CreateRoundedBackdropShape("FarHill", backdrop, new Color(0.78f, 0.93f, 0.73f, 0.92f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(1720f, 320f), new Vector2(0f, 96f));
            farHill.rectTransform.localScale = new Vector3(1.04f, 1f, 1f);
            CreateRoundedBackdropShape("NearHill", backdrop, new Color(0.68f, 0.86f, 0.58f, 0.98f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(1840f, 240f), new Vector2(0f, -16f));

            BuildCloudCluster(backdrop, new Vector2(140f, -86f), 1.05f, 0.92f);
            BuildCloudCluster(backdrop, new Vector2(448f, -132f), 0.78f, 0.78f);
            BuildCloudCluster(backdrop, new Vector2(1040f, -92f), 0.94f, 0.86f);
            BuildCloudCluster(backdrop, new Vector2(1440f, -154f), 0.72f, 0.70f);
        }

        private Image CreateRoundedBackdropShape(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Vector2 anchoredPosition)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = pillSprite != null ? pillSprite : whiteSprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private void BuildCloudCluster(Transform parent, Vector2 anchoredPosition, float scale, float alpha)
        {
            RectTransform root = CreateRect("Cloud", parent);
            root.anchorMin = new Vector2(0f, 1f);
            root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0f, 1f);
            root.anchoredPosition = anchoredPosition;
            root.sizeDelta = new Vector2(180f * scale, 72f * scale);

            CreateCloudPuff(root, new Vector2(26f, -28f), new Vector2(56f, 32f), alpha * 0.82f);
            CreateCloudPuff(root, new Vector2(68f, -18f), new Vector2(72f, 40f), alpha);
            CreateCloudPuff(root, new Vector2(118f, -28f), new Vector2(60f, 34f), alpha * 0.9f);
            CreateCloudPuff(root, new Vector2(82f, -42f), new Vector2(148f, 26f), alpha * 0.68f);
        }

        private void CreateCloudPuff(Transform parent, Vector2 anchoredPosition, Vector2 size, float alpha)
        {
            RectTransform rect = CreateRect("Puff", parent);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = pillSprite != null ? pillSprite : whiteSprite;
            image.type = Image.Type.Sliced;
            image.color = new Color(CloudWhite.r, CloudWhite.g, CloudWhite.b, alpha);
            image.raycastTarget = false;
        }

        private void BuildTopPanel(RectTransform parent)
        {
            VerticalLayoutGroup layout = parent.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 6f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.padding = new RectOffset(14, 14, 12, 10);

            RectTransform headerRow = CreateRect("HeaderRow", parent);
            LayoutElement headerLayout = headerRow.gameObject.AddComponent<LayoutElement>();
            headerLayout.preferredHeight = 72f;
            HorizontalLayoutGroup headerRowLayout = headerRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            headerRowLayout.spacing = 12f;
            headerRowLayout.childControlHeight = true;
            headerRowLayout.childControlWidth = true;
            headerRowLayout.childForceExpandHeight = true;
            headerRowLayout.childForceExpandWidth = false;

            RectTransform headingGroup = CreateRect("HeadingGroup", headerRow);
            LayoutElement headingLayout = headingGroup.gameObject.AddComponent<LayoutElement>();
            headingLayout.flexibleWidth = 1f;
            VerticalLayoutGroup headingStack = headingGroup.gameObject.AddComponent<VerticalLayoutGroup>();
            headingStack.spacing = 4f;
            headingStack.childControlHeight = true;
            headingStack.childControlWidth = true;
            headingStack.childForceExpandHeight = false;
            headingStack.childForceExpandWidth = true;

            RectTransform engineTag = CreateSoftChip(headingGroup, "COZY DINO PARK", new Color(0.82f, 0.95f, 0.75f, 1f), new Color(0.34f, 0.54f, 0.24f, 1f), 138f, 20f, 10);
            engineTag.GetComponent<LayoutElement>().preferredHeight = 20f;

            titleText = CreateText("Title", headingGroup, "Dino Frontier Ranch", 24, FontStyle.Bold, TextDark);
            LayoutElement titleLayout = titleText.gameObject.AddComponent<LayoutElement>();
            titleLayout.preferredHeight = 24f;
            titleText.alignment = TextAnchor.MiddleLeft;

            subtitleText = CreateText("Subtitle", headingGroup, string.Empty, 12, FontStyle.Normal, TextMuted);
            subtitleText.horizontalOverflow = HorizontalWrapMode.Wrap;
            subtitleText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform actionRow = CreateRect("ActionRow", headerRow);
            HorizontalLayoutGroup actionLayout = actionRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            actionLayout.spacing = 7f;
            actionLayout.childControlHeight = true;
            actionLayout.childControlWidth = true;
            actionLayout.childForceExpandHeight = false;
            actionLayout.childForceExpandWidth = false;

            CreateActionButton(actionRow, "연구↑", CreditGold, delegate
            {
                HandleResult(simulator.UpgradeMainLab(state));
            }, 74f, 30f, 11);
            CreateActionButton(actionRow, "농장+", FeedMint, delegate
            {
                HandleResult(simulator.BuildFarmDistrict(state));
            }, 74f, 30f, 11);
            CreateActionButton(actionRow, "동물원+", ProgressBlue, delegate
            {
                HandleResult(simulator.BuildZooDistrict(state));
            }, 82f, 30f, 11);
            CreateActionButton(actionRow, "리셋", DangerRed, ResetState, 62f, 26f, 10);

            RectTransform statRow = CreateRect("StatRow", parent);
            LayoutElement statRowLayout = statRow.gameObject.AddComponent<LayoutElement>();
            statRowLayout.preferredHeight = 60f;
            HorizontalLayoutGroup statsLayout = statRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            statsLayout.spacing = 8f;
            statsLayout.childControlWidth = true;
            statsLayout.childControlHeight = true;
            statsLayout.childForceExpandHeight = true;
            statsLayout.childForceExpandWidth = true;

            BuildSummaryTile(statRow, "research", "연구");
            BuildSummaryTile(statRow, "resources", "자원");
            BuildSummaryTile(statRow, "habitats", "서식지");
            BuildSummaryTile(statRow, "missions", "미션");

            RectTransform progressCard = CreatePanel("ProgressCard", parent, new Color(1f, 0.97f, 0.89f, 0.98f), new Color(0.73f, 0.61f, 0.31f, 0.70f), 8, 6, 8, 6);
            VerticalLayoutGroup progressLayout = progressCard.gameObject.AddComponent<VerticalLayoutGroup>();
            progressLayout.spacing = 3f;
            progressLayout.childControlHeight = true;
            progressLayout.childControlWidth = true;
            progressLayout.childForceExpandHeight = false;
            progressLayout.childForceExpandWidth = true;
            progressLayout.padding = new RectOffset(10, 10, 7, 7);

            RectTransform progressHeader = CreateRect("ProgressHeader", progressCard);
            HorizontalLayoutGroup progressHeaderLayout = progressHeader.gameObject.AddComponent<HorizontalLayoutGroup>();
            progressHeaderLayout.spacing = 8f;
            progressHeaderLayout.childControlWidth = true;
            progressHeaderLayout.childControlHeight = true;
            progressHeaderLayout.childForceExpandHeight = false;
            progressHeaderLayout.childForceExpandWidth = false;

            CreateSoftChip(progressHeader, "다음 확장", new Color(0.98f, 0.88f, 0.55f, 1f), new Color(0.50f, 0.35f, 0.12f, 1f), 68f, 18f, 9);
            progressMetaText = CreateText("ProgressMeta", progressHeader, string.Empty, 10, FontStyle.Bold, TextMuted);
            LayoutElement progressMetaLayout = progressMetaText.gameObject.AddComponent<LayoutElement>();
            progressMetaLayout.flexibleWidth = 1f;
            progressMetaText.alignment = TextAnchor.MiddleRight;

            progressText = CreateText("ProgressText", progressCard, string.Empty, 12, FontStyle.Bold, TextDark);
            progressText.horizontalOverflow = HorizontalWrapMode.Wrap;
            progressText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform progressBar = CreateRect("ProgressBar", progressCard);
            LayoutElement progressBarLayout = progressBar.gameObject.AddComponent<LayoutElement>();
            progressBarLayout.preferredHeight = 12f;
            Image progressBg = progressBar.gameObject.AddComponent<Image>();
            progressBg.sprite = pillSprite;
            progressBg.type = Image.Type.Sliced;
            progressBg.color = new Color(0.86f, 0.82f, 0.69f, 1f);

            RectTransform fillRoot = CreateRect("Fill", progressBar);
            fillRoot.anchorMin = new Vector2(0f, 0f);
            fillRoot.anchorMax = new Vector2(0f, 1f);
            fillRoot.pivot = new Vector2(0f, 0.5f);
            fillRoot.anchoredPosition = Vector2.zero;
            fillRoot.sizeDelta = new Vector2(0f, 0f);
            progressFill = fillRoot.gameObject.AddComponent<Image>();
            progressFill.sprite = pillSprite;
            progressFill.type = Image.Type.Sliced;
            progressFill.color = ProgressBlue;
            fillRoot.gameObject.AddComponent<RectMask2D>();

            progressFillShine = CreateRect("FillShine", fillRoot);
            progressFillShine.anchorMin = new Vector2(0f, 0f);
            progressFillShine.anchorMax = new Vector2(0f, 1f);
            progressFillShine.pivot = new Vector2(0f, 0.5f);
            progressFillShine.anchoredPosition = Vector2.zero;
            progressFillShine.sizeDelta = new Vector2(52f, 0f);
            Image progressShineImage = progressFillShine.gameObject.AddComponent<Image>();
            progressShineImage.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
            progressShineImage.type = Image.Type.Sliced;
            progressShineImage.color = new Color(1f, 1f, 1f, 0.16f);
            progressShineImage.raycastTarget = false;

            eventText = CreateText("EventText", parent, string.Empty, 11, FontStyle.Normal, TextMuted);
            LayoutElement eventLayout = eventText.gameObject.AddComponent<LayoutElement>();
            eventLayout.preferredHeight = 16f;
            autosaveText = CreateText("AutoSaveText", parent, "자동 저장 준비", 10, FontStyle.Normal, new Color(0.39f, 0.46f, 0.37f, 1f));
            LayoutElement autosaveLayout = autosaveText.gameObject.AddComponent<LayoutElement>();
            autosaveLayout.preferredHeight = 0f;
            autosaveText.gameObject.SetActive(false);
        }

        private void BuildSummaryTile(Transform parent, string key, string title)
        {
            Color accent = GetSummaryAccent(key);
            RectTransform card = CreatePanel(title + "Tile", parent, new Color(1f, 1f, 1f, 0.80f), new Color(accent.r * 0.84f, accent.g * 0.84f, accent.b * 0.84f, 0.52f), 6, 4, 6, 4);
            LayoutElement layout = card.gameObject.AddComponent<LayoutElement>();
            layout.flexibleWidth = 1f;
            layout.preferredHeight = 60f;

            VerticalLayoutGroup cardLayout = card.gameObject.AddComponent<VerticalLayoutGroup>();
            cardLayout.spacing = 3f;
            cardLayout.childControlWidth = true;
            cardLayout.childControlHeight = true;
            cardLayout.childForceExpandHeight = false;
            cardLayout.childForceExpandWidth = true;
            cardLayout.padding = new RectOffset(8, 8, 7, 6);

            Image accentBar = CreateImage("AccentBar", card, accent);
            LayoutElement accentLayout = accentBar.gameObject.AddComponent<LayoutElement>();
            accentLayout.preferredHeight = 4f;
            accentBar.sprite = pillSprite;
            accentBar.type = Image.Type.Sliced;

            RectTransform body = CreateRect("Body", card);
            HorizontalLayoutGroup bodyLayout = body.gameObject.AddComponent<HorizontalLayoutGroup>();
            bodyLayout.spacing = 8f;
            bodyLayout.childControlWidth = true;
            bodyLayout.childControlHeight = true;
            bodyLayout.childForceExpandHeight = false;
            bodyLayout.childForceExpandWidth = false;

            RectTransform iconPlate = CreateRect("IconPlate", body);
            LayoutElement iconPlateLayout = iconPlate.gameObject.AddComponent<LayoutElement>();
            iconPlateLayout.preferredWidth = 34f;
            iconPlateLayout.preferredHeight = 34f;
            Image iconPlateBg = iconPlate.gameObject.AddComponent<Image>();
            iconPlateBg.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
            iconPlateBg.type = Image.Type.Sliced;
            iconPlateBg.color = new Color(
                Mathf.Lerp(1f, accent.r, 0.16f),
                Mathf.Lerp(1f, accent.g, 0.16f),
                Mathf.Lerp(1f, accent.b, 0.16f),
                0.95f);

            RectTransform iconInset = CreateRect("IconInset", iconPlate);
            Stretch(iconInset, 4f, 4f, 4f, 4f);
            Image iconImage = iconInset.gameObject.AddComponent<Image>();
            iconImage.sprite = GetZoneIconSprite(GetSummaryZoneId(key));
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
            iconImage.color = Color.white;

            RectTransform textStack = CreateRect("TextStack", body);
            LayoutElement textStackLayout = textStack.gameObject.AddComponent<LayoutElement>();
            textStackLayout.flexibleWidth = 1f;
            VerticalLayoutGroup textStackGroup = textStack.gameObject.AddComponent<VerticalLayoutGroup>();
            textStackGroup.spacing = 0f;
            textStackGroup.childControlWidth = true;
            textStackGroup.childControlHeight = true;
            textStackGroup.childForceExpandHeight = false;
            textStackGroup.childForceExpandWidth = true;

            Text caption = CreateText("Caption", textStack, title, 10, FontStyle.Bold, new Color(0.57f, 0.47f, 0.27f, 1f));
            LayoutElement captionLayout = caption.gameObject.AddComponent<LayoutElement>();
            captionLayout.preferredHeight = 12f;

            Text value = CreateText("Value", textStack, string.Empty, 15, FontStyle.Bold, TextDark);
            LayoutElement valueLayout = value.gameObject.AddComponent<LayoutElement>();
            valueLayout.flexibleWidth = 1f;
            value.horizontalOverflow = HorizontalWrapMode.Wrap;
            value.verticalOverflow = VerticalWrapMode.Overflow;
            summaryValueTexts[key] = value;

            Text meta = CreateText("Meta", textStack, string.Empty, 9, FontStyle.Normal, TextMuted);
            meta.horizontalOverflow = HorizontalWrapMode.Wrap;
            meta.verticalOverflow = VerticalWrapMode.Overflow;
            LayoutElement metaLayout = meta.gameObject.AddComponent<LayoutElement>();
            metaLayout.preferredHeight = 0f;
            meta.gameObject.SetActive(false);
            summaryMetaTexts[key] = meta;
        }

        private void BuildMapPanel(RectTransform parent)
        {
            VerticalLayoutGroup layout = parent.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 6f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.padding = new RectOffset(8, 8, 8, 8);

            RectTransform headerRow = CreateRect("MapHeader", parent);
            LayoutElement headerLayout = headerRow.gameObject.AddComponent<LayoutElement>();
            headerLayout.preferredHeight = 32f;
            HorizontalLayoutGroup headerGroup = headerRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            headerGroup.spacing = 12f;
            headerGroup.childControlWidth = true;
            headerGroup.childControlHeight = true;
            headerGroup.childForceExpandWidth = false;
            headerGroup.childForceExpandHeight = false;

            RectTransform titleStack = CreateRect("MapTitleStack", headerRow);
            LayoutElement titleStackLayout = titleStack.gameObject.AddComponent<LayoutElement>();
            titleStackLayout.flexibleWidth = 1f;
            VerticalLayoutGroup titleStackGroup = titleStack.gameObject.AddComponent<VerticalLayoutGroup>();
            titleStackGroup.spacing = 2f;
            titleStackGroup.childControlWidth = true;
            titleStackGroup.childControlHeight = true;
            titleStackGroup.childForceExpandHeight = false;

            CreateText("MapTitle", titleStack, "쥬라기 목장 지도", 20, FontStyle.Bold, TextDark);
            CreateText("MapHint", titleStack, "드래그 이동 · 휠 확대 · 탭으로 구역 전환", 10, FontStyle.Normal, TextMuted);

            RectTransform zoomRow = CreateRect("ZoomRow", headerRow);
            HorizontalLayoutGroup zoomRowLayout = zoomRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            zoomRowLayout.spacing = 6f;
            zoomRowLayout.childControlHeight = true;
            zoomRowLayout.childControlWidth = true;
            zoomRowLayout.childForceExpandHeight = false;
            zoomRowLayout.childForceExpandWidth = false;

            CreateActionButton(zoomRow, "전체", new Color(0.82f, 0.90f, 0.72f, 1f), delegate
            {
                ShowWholeMap();
            }, 52f, 26f, 11);
            CreateActionButton(zoomRow, "-", new Color(1f, 1f, 1f, 0.95f), delegate
            {
                SetMapZoom(mapZoom - 0.08f, false);
            }, 30f, 26f, 14, TextDark);
            CreateActionButton(zoomRow, "+", new Color(1f, 1f, 1f, 0.95f), delegate
            {
                SetMapZoom(mapZoom + 0.08f, false);
            }, 30f, 26f, 14, TextDark);

            RectTransform viewportFrame = CreatePanel("MapViewportFrame", parent, new Color(0.95f, 0.99f, 1f, 0.78f), new Color(0.42f, 0.62f, 0.40f, 0.48f), 6, 6, 6, 6);
            LayoutElement viewportLayout = viewportFrame.gameObject.AddComponent<LayoutElement>();
            viewportLayout.flexibleHeight = 1f;
            viewportLayout.flexibleWidth = 1f;

            RectTransform viewport = CreateRect("Viewport", viewportFrame);
            mapViewport = viewport;
            Stretch(viewport, 3f, 3f, 3f, 3f);
            Image viewportImage = viewport.gameObject.AddComponent<Image>();
            viewportImage.sprite = roundedPanelSprite;
            viewportImage.type = Image.Type.Sliced;
            viewportImage.color = new Color(0.84f, 0.94f, 0.99f, 0.50f);
            viewport.gameObject.AddComponent<RectMask2D>();
            MapViewportInput viewportInput = viewport.gameObject.AddComponent<MapViewportInput>();
            viewportInput.Initialize(HandleViewportScroll);

            mapScrollRect = viewport.gameObject.AddComponent<ScrollRect>();
            mapScrollRect.horizontal = true;
            mapScrollRect.vertical = true;
            mapScrollRect.movementType = ScrollRect.MovementType.Clamped;
            mapScrollRect.inertia = true;
            mapScrollRect.scrollSensitivity = 18f;
            mapScrollRect.viewport = viewport;

            mapContent = CreateRect("MapContent", viewport);
            mapContent.anchorMin = new Vector2(0f, 1f);
            mapContent.anchorMax = new Vector2(0f, 1f);
            mapContent.pivot = new Vector2(0f, 1f);
            mapContent.anchoredPosition = Vector2.zero;
            mapScrollRect.content = mapContent;

            mapImage = CreateImage("MapImage", mapContent, Color.white);
            mapImage.sprite = mapSprite;
            mapImage.type = Image.Type.Simple;
            mapImage.preserveAspect = false;
            mapImage.raycastTarget = false;

            tokenLayer = CreateRect("TokenLayer", mapContent);
            tokenLayer.anchorMin = new Vector2(0f, 1f);
            tokenLayer.anchorMax = new Vector2(0f, 1f);
            tokenLayer.pivot = new Vector2(0f, 1f);
            tokenLayer.anchoredPosition = Vector2.zero;

            BuildZoneButtons();
            SetMapZoom(DefaultZoom, true);
        }

        private void CreateSectionChip(Transform parent, string title, string sectionId, float width)
        {
            Button chip = CreateActionButton(parent, title, zoneAccents[sectionId], delegate
            {
                SelectSection(sectionId);
            }, width, 24f, 11, Color.white);
            Image chipImage = chip.GetComponent<Image>();
            if (chipImage != null)
            {
                chipImage.raycastTarget = true;
            }
        }

        private void BuildInspectorPanel(RectTransform parent)
        {
            VerticalLayoutGroup layout = parent.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 7f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.padding = new RectOffset(10, 10, 10, 10);

            inspectorTitleText = CreateText("InspectorTitle", parent, "메인 연구소", 22, FontStyle.Bold, TextDark);
            inspectorHintText = CreateText("InspectorHint", parent, string.Empty, 12, FontStyle.Normal, TextMuted);
            inspectorHintText.horizontalOverflow = HorizontalWrapMode.Wrap;
            inspectorHintText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform previewCard = CreatePanel("InspectorPreviewCard", parent, new Color(1f, 1f, 1f, 0.74f), new Color(0.62f, 0.50f, 0.27f, 0.34f), 8, 8, 8, 8);
            inspectorPreviewCardImage = previewCard.GetComponent<Image>();
            LayoutElement previewLayout = previewCard.gameObject.AddComponent<LayoutElement>();
            previewLayout.preferredHeight = 146f;
            previewLayout.flexibleHeight = 0f;

            RectTransform previewInset = CreateRect("PreviewInset", previewCard);
            Stretch(previewInset, 8f, 8f, 8f, 8f);
            inspectorPreviewBackdropImage = previewInset.gameObject.AddComponent<Image>();
            inspectorPreviewBackdropImage.sprite = roundedPanelSprite;
            inspectorPreviewBackdropImage.type = Image.Type.Sliced;
            inspectorPreviewBackdropImage.color = new Color(1f, 1f, 1f, 0.12f);

            RectTransform previewAura = CreateRect("PreviewAura", previewInset);
            previewAura.anchorMin = new Vector2(0.18f, 0.16f);
            previewAura.anchorMax = new Vector2(0.82f, 0.84f);
            previewAura.offsetMin = Vector2.zero;
            previewAura.offsetMax = Vector2.zero;
            inspectorPreviewAuraImage = previewAura.gameObject.AddComponent<Image>();
            inspectorPreviewAuraImage.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
            inspectorPreviewAuraImage.type = Image.Type.Sliced;
            inspectorPreviewAuraImage.color = new Color(1f, 0.94f, 0.72f, 0.18f);
            inspectorPreviewAuraImage.raycastTarget = false;

            RectTransform previewArt = CreateRect("PreviewArt", previewInset);
            inspectorPreviewArtRoot = previewArt;
            Stretch(previewArt, 10f, 10f, 10f, 10f);
            inspectorPreviewImage = previewArt.gameObject.AddComponent<Image>();
            inspectorPreviewImage.preserveAspect = true;
            inspectorPreviewImage.raycastTarget = false;
            inspectorPreviewImage.color = Color.white;

            RectTransform scrollRoot = CreatePanel("InspectorScrollRoot", parent, new Color(1f, 1f, 1f, 0.56f), new Color(0.62f, 0.50f, 0.27f, 0.34f), 8, 8, 8, 8);
            LayoutElement scrollLayout = scrollRoot.gameObject.AddComponent<LayoutElement>();
            scrollLayout.flexibleHeight = 1f;

            RectTransform viewport = CreateRect("Viewport", scrollRoot);
            Stretch(viewport, 8f, 8f, 8f, 8f);
            Image viewportImage = viewport.gameObject.AddComponent<Image>();
            viewportImage.sprite = roundedPanelSprite;
            viewportImage.type = Image.Type.Sliced;
            viewportImage.color = new Color(1f, 1f, 1f, 0.14f);
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform watermarkRect = CreateRect("Watermark", viewport);
            watermarkRect.anchorMin = new Vector2(1f, 0f);
            watermarkRect.anchorMax = new Vector2(1f, 0f);
            watermarkRect.pivot = new Vector2(1f, 0f);
            watermarkRect.anchoredPosition = new Vector2(-12f, 12f);
            watermarkRect.sizeDelta = new Vector2(124f, 124f);
            inspectorWatermark = watermarkRect.gameObject.AddComponent<Image>();
            inspectorWatermark.preserveAspect = true;
            inspectorWatermark.raycastTarget = false;
            inspectorWatermark.color = new Color(1f, 1f, 1f, 0.09f);

            inspectorScrollRect = viewport.gameObject.AddComponent<ScrollRect>();
            inspectorScrollRect.horizontal = false;
            inspectorScrollRect.vertical = true;
            inspectorScrollRect.movementType = ScrollRect.MovementType.Clamped;
            inspectorScrollRect.viewport = viewport;
            inspectorScrollRect.scrollSensitivity = 18f;

            inspectorContent = CreateRect("InspectorContent", viewport);
            inspectorContent.anchorMin = new Vector2(0f, 1f);
            inspectorContent.anchorMax = new Vector2(1f, 1f);
            inspectorContent.pivot = new Vector2(0.5f, 1f);
            inspectorContent.anchoredPosition = Vector2.zero;
            inspectorContent.sizeDelta = new Vector2(0f, 0f);
            inspectorScrollRect.content = inspectorContent;

            VerticalLayoutGroup contentLayout = inspectorContent.gameObject.AddComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 10f;
            contentLayout.childControlHeight = true;
            contentLayout.childControlWidth = true;
            contentLayout.childForceExpandHeight = false;
            contentLayout.childForceExpandWidth = true;
            contentLayout.padding = new RectOffset(6, 6, 8, 10);
            ContentSizeFitter fitter = inspectorContent.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private void BuildToast(Transform parent)
        {
            RectTransform toastRoot = CreateRect("Toast", parent);
            toastRoot.anchorMin = new Vector2(1f, 1f);
            toastRoot.anchorMax = new Vector2(1f, 1f);
            toastRoot.pivot = new Vector2(1f, 1f);
            toastRoot.anchoredPosition = new Vector2(-16f, -86f);
            toastRoot.sizeDelta = new Vector2(320f, 42f);

            Image toastBg = toastRoot.gameObject.AddComponent<Image>();
            toastBackground = toastBg;
            toastBg.sprite = pillSprite;
            toastBg.type = Image.Type.Sliced;
            toastBg.color = new Color(0.10f, 0.26f, 0.16f, 0f);
            Shadow shadow = toastRoot.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.24f);
            shadow.effectDistance = new Vector2(0f, -6f);

            toastText = CreateText("ToastText", toastRoot, string.Empty, 12, FontStyle.Bold, Color.white);
            Stretch(toastText.rectTransform, 18f, 10f, 18f, 10f);
            toastText.alignment = TextAnchor.MiddleCenter;
            Color toastColor = toastText.color;
            toastColor.a = 0f;
            toastText.color = toastColor;
        }

        private void BuildZoneButtons()
        {
            foreach (KeyValuePair<string, Rect> entry in zoneBaseRects)
            {
                string sectionId = entry.Key;
                Rect baseRect = entry.Value;
                Color accent = zoneAccents[sectionId];

                RectTransform root = CreateRect(sectionId, mapContent);
                root.anchorMin = new Vector2(0f, 1f);
                root.anchorMax = new Vector2(0f, 1f);
                root.pivot = new Vector2(0f, 1f);

                Image hitImage = root.gameObject.AddComponent<Image>();
                hitImage.sprite = whiteSprite;
                hitImage.color = new Color(accent.r, accent.g, accent.b, 0.002f);
                hitImage.raycastTarget = true;

                MapZoneButton zoneButton = root.gameObject.AddComponent<MapZoneButton>();
                zoneButton.Initialize(mapScrollRect, sectionId, SelectSection);

                RectTransform highlightRect = CreateRect("Highlight", root);
                Stretch(highlightRect, 0f, 0f, 0f, 0f);
                Image highlightImage = highlightRect.gameObject.AddComponent<Image>();
                highlightImage.sprite = roundedPanelSprite;
                highlightImage.type = Image.Type.Sliced;
                highlightImage.color = new Color(accent.r, accent.g, accent.b, 0f);
                highlightImage.raycastTarget = false;
                Outline highlightOutline = highlightRect.gameObject.AddComponent<Outline>();
                highlightOutline.effectColor = accent;
                highlightOutline.effectDistance = new Vector2(3f, -3f);
                Shadow highlightShadow = highlightRect.gameObject.AddComponent<Shadow>();
                highlightShadow.effectColor = new Color(accent.r * 0.35f, accent.g * 0.35f, accent.b * 0.35f, 0.18f);
                highlightShadow.effectDistance = new Vector2(0f, -7f);

                RectTransform badgeRect = CreateRect("Badge", root);
                badgeRect.anchorMin = new Vector2(0f, 1f);
                badgeRect.anchorMax = new Vector2(0f, 1f);
                badgeRect.pivot = new Vector2(0f, 1f);
                badgeRect.anchoredPosition = new Vector2(8f, -8f);
                badgeRect.sizeDelta = new Vector2(92f, 20f);
                Image badgeBg = badgeRect.gameObject.AddComponent<Image>();
                badgeBg.sprite = pillSprite;
                badgeBg.type = Image.Type.Sliced;
                badgeBg.color = accent;
                badgeBg.raycastTarget = false;
                Outline badgeOutline = badgeRect.gameObject.AddComponent<Outline>();
                badgeOutline.effectColor = new Color(accent.r * 0.6f, accent.g * 0.6f, accent.b * 0.6f, 1f);
                badgeOutline.effectDistance = new Vector2(1f, -1f);
                badgeRect.gameObject.SetActive(false);

                Text badgeLabel = CreateText("Label", badgeRect, GetZoneBadgeTitle(sectionId), 10, FontStyle.Bold, Color.white);
                Stretch(badgeLabel.rectTransform, 4f, 0f, 4f, 0f);
                badgeLabel.alignment = TextAnchor.MiddleCenter;
                badgeLabel.raycastTarget = false;

                RectTransform chipRect = CreateRect("Chip", root);
                chipRect.anchorMin = new Vector2(1f, 1f);
                chipRect.anchorMax = new Vector2(1f, 1f);
                chipRect.pivot = new Vector2(1f, 1f);
                chipRect.anchoredPosition = new Vector2(-8f, -8f);
                chipRect.sizeDelta = new Vector2(64f, 20f);
                Image chipBg = chipRect.gameObject.AddComponent<Image>();
                chipBg.sprite = pillSprite;
                chipBg.type = Image.Type.Sliced;
                chipBg.color = new Color(accent.r, accent.g, accent.b, 0.88f);
                chipBg.raycastTarget = false;
                chipRect.gameObject.SetActive(false);

                Text chipLabel = CreateText("ChipText", chipRect, string.Empty, 9, FontStyle.Bold, Color.white);
                Stretch(chipLabel.rectTransform, 4f, 0f, 4f, 0f);
                chipLabel.alignment = TextAnchor.MiddleCenter;
                chipLabel.raycastTarget = false;

                RectTransform iconRoot = CreateRect("ZoneIcon", root);
                iconRoot.anchorMin = new Vector2(0.5f, 0.5f);
                iconRoot.anchorMax = new Vector2(0.5f, 0.5f);
                iconRoot.pivot = new Vector2(0.5f, 0.5f);
                iconRoot.anchoredPosition = new Vector2(0f, 2f);
                iconRoot.sizeDelta = new Vector2(46f, 46f);

                Image iconImage = iconRoot.gameObject.AddComponent<Image>();
                iconImage.sprite = GetZoneIconSprite(sectionId);
                iconImage.preserveAspect = true;
                iconImage.color = new Color(1f, 1f, 1f, 0.94f);
                iconImage.raycastTarget = false;

                Outline iconOutline = iconRoot.gameObject.AddComponent<Outline>();
                iconOutline.effectColor = new Color(1f, 1f, 1f, 0.35f);
                iconOutline.effectDistance = new Vector2(1f, -1f);

                Shadow iconShadow = iconRoot.gameObject.AddComponent<Shadow>();
                iconShadow.effectColor = new Color(0f, 0f, 0f, 0.16f);
                iconShadow.effectDistance = new Vector2(0f, -4f);

                zones[sectionId] = new ZoneView
                {
                    Id = sectionId,
                    BaseRect = baseRect,
                    Root = root,
                    HitImage = hitImage,
                    Highlight = highlightImage,
                    Badge = badgeBg,
                    BadgeLabel = badgeLabel,
                    Chip = chipBg,
                    ChipLabel = chipLabel,
                    IconRoot = iconRoot,
                    IconImage = iconImage,
                    Accent = accent
                };
            }
        }

        private void HandleNotification(string message)
        {
            toastMessage = message;
            toastTimer = 2.2f;
            if (toastText != null)
            {
                toastText.text = message;
                toastText.color = Color.white;
            }
            if (toastBackground != null)
            {
                Color background = toastBackground.color;
                background.a = 0.9f;
                toastBackground.color = background;
            }
        }

        private void HandleResult(OperationResult result)
        {
            if (!result.Success && !string.IsNullOrEmpty(result.Message))
            {
                HandleNotification(result.Message);
                return;
            }

            RefreshAllViews();
        }

        private void ResetState()
        {
            state = simulator.CreateDefaultState();
            selectedSection = "main_lab";
            mapZoom = DefaultZoom;
            RefreshAllViews();
            ShowWholeMap();
        }

        private void RefreshAllViews()
        {
            RefreshTopPanel();
            RefreshMapZones();
            RefreshDinoTokens();
            RefreshInspector();
        }

        private void RefreshTopPanel()
        {
            int occupied = simulator.CountOccupied(state);
            int uniqueSpecies = simulator.CountUniqueSpecies(state);
            BattleStageDefinition currentBattle = simulator.GetCurrentBattleStage(state);
            int battleProgress = Mathf.Max(0, state.BattleStage - 1);
            LevelDefinition nextLevel = simulator.GetNextLevel(state);

            titleText.text = "Dino Frontier Ranch";
            subtitleText.text = "메인 연구소 Lv." + state.Level + " · Day " + state.Day + " · 농장 " + state.FarmCount + "개 · 동물원 " + state.ZooCount + "개 · 공룡 " + occupied + "마리 · 도감 " + uniqueSpecies + "종";

            summaryValueTexts["research"].text = "메인 " + state.Level + " / 초식 " + state.HerbivoreLabLevel + " / 육식 " + state.CarnivoreLabLevel;
            summaryValueTexts["resources"].text = "채소 " + state.Vegetables + " / 고기 " + state.Meat;
            summaryValueTexts["habitats"].text = "농장 " + state.FarmCount + "·Lv." + state.FarmLevel + " / 동물원 " + state.ZooCount + "·Lv." + state.ZooLevel;
            summaryValueTexts["missions"].text = "배틀 " + battleProgress + "/" + simulator.BattleStages.Count + " / 도감 " + uniqueSpecies + "종";
            summaryMetaTexts["research"].text = nextLevel != null
                ? "다음 Lv." + nextLevel.Level + " · 채소 " + nextLevel.VegetableCost + " / 고기 " + nextLevel.MeatCost
                : "메인 연구소 최고 단계";
            summaryMetaTexts["resources"].text = "10초 생산 · 채소 +" + simulator.GetFarmProductionPerTick(state) + " / 고기 +" + simulator.GetZooProductionPerTick(state);
            summaryMetaTexts["habitats"].text = "사육 " + occupied + "마리 · 최대 건물 " + simulator.GetMaxDistrictCount(state) + "개";
            summaryMetaTexts["missions"].text = currentBattle != null
                ? currentBattle.Title + " · 필요 전투력 " + currentBattle.EnemyPower
                : "모든 배틀 단계 정복 완료";

            progressText.text = simulator.GetNextUnlockText(state);
            progressFill.rectTransform.anchorMax = new Vector2(simulator.GetLevelProgress(state), 1f);
            progressFill.rectTransform.offsetMin = Vector2.zero;
            progressFill.rectTransform.offsetMax = Vector2.zero;
            if (progressMetaText != null)
            {
                progressMetaText.text = nextLevel != null ? "Lv." + nextLevel.Level + " 해금 준비" : "MAX";
            }

            if (state.Log.Count > 0)
            {
                LogEntry latest = state.Log[0];
                eventText.text = latest.Stamp + " · " + latest.Message;
            }
            else
            {
                eventText.text = "운영 로그가 준비 중입니다.";
            }
        }

        private void RefreshMapZones()
        {
            ApplyMapZoom();

            foreach (KeyValuePair<string, ZoneView> entry in zones)
            {
                string sectionId = entry.Key;
                ZoneView zone = entry.Value;
                bool selected = sectionId == selectedSection;

                string chipText = string.Empty;
                if (sectionId == "herbivore_lab")
                {
                    chipText = state.HerbivoreLabLevel > 0 ? "Lv." + state.HerbivoreLabLevel : (simulator.GetHerbivoreLabCap(state) > 0 ? "건설" : "잠김");
                }
                else if (sectionId == "pterosaur_lab")
                {
                    chipText = "절벽 기지";
                }
                else if (sectionId == "carnivore_lab")
                {
                    chipText = state.CarnivoreLabLevel > 0 ? "Lv." + state.CarnivoreLabLevel : (simulator.GetCarnivoreLabCap(state) > 0 ? "건설" : "잠김");
                }
                else if (sectionId == "herbivore_pen")
                {
                    chipText = BuildDinoViewModels(false).Count + "마리";
                }
                else if (sectionId == "carnivore_pen")
                {
                    chipText = BuildDinoViewModels(true).Count + "마리";
                }
                else if (sectionId == "farm_district")
                {
                    chipText = state.FarmCount + "개 · Lv." + state.FarmLevel;
                }
                else if (sectionId == "zoo_district")
                {
                    chipText = state.ZooCount + "개 · Lv." + state.ZooLevel;
                }
                else if (sectionId == "marine_lab")
                {
                    chipText = "해상 기지";
                }
                else if (sectionId == "main_lab")
                {
                    chipText = "Lv." + state.Level;
                }
                else if (sectionId == "battle_gate")
                {
                    chipText = "단계 " + state.BattleStage;
                }

                zone.ChipLabel.text = chipText;
            }

            UpdateZoneSelectionVisuals();
        }

        private void UpdateZoneSelectionVisuals()
        {
            if (zones.Count == 0)
            {
                return;
            }

            bool wholeMapView = mapViewport != null
                && mapZoom <= Mathf.Clamp(GetZoomToFit() * 1.03f, MinZoom, MaxZoom) + 0.001f;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.2f);
            float bob = Mathf.Sin(Time.unscaledTime * 3.2f + 0.85f);

            foreach (KeyValuePair<string, ZoneView> entry in zones)
            {
                string sectionId = entry.Key;
                ZoneView zone = entry.Value;
                bool selected = sectionId == selectedSection;

                if (selected)
                {
                    zone.Root.SetAsLastSibling();
                }

                float highlightAlpha = selected
                    ? (wholeMapView ? Mathf.Lerp(0.06f, 0.11f, pulse) : Mathf.Lerp(0.11f, 0.19f, pulse))
                    : 0f;
                zone.Highlight.color = new Color(zone.Accent.r, zone.Accent.g, zone.Accent.b, highlightAlpha);
                zone.Highlight.rectTransform.localScale = selected
                    ? new Vector3(Mathf.Lerp(1.008f, 1.03f, pulse), Mathf.Lerp(1.008f, 1.03f, pulse), 1f)
                    : Vector3.one;

                zone.Badge.color = selected
                    ? new Color(
                        Mathf.Clamp01(zone.Accent.r * 1.10f),
                        Mathf.Clamp01(zone.Accent.g * 1.10f),
                        Mathf.Clamp01(zone.Accent.b * 1.10f),
                        1f)
                    : zone.Accent;
                zone.Badge.rectTransform.gameObject.SetActive(selected);
                zone.Badge.rectTransform.localScale = selected
                    ? new Vector3(
                        wholeMapView ? Mathf.Lerp(0.96f, 1.00f, pulse) : Mathf.Lerp(1.04f, 1.08f, pulse),
                        wholeMapView ? Mathf.Lerp(0.96f, 1.00f, pulse) : Mathf.Lerp(1.04f, 1.08f, pulse),
                        1f)
                    : Vector3.one;

                zone.IconRoot.gameObject.SetActive(selected);
                zone.IconRoot.anchoredPosition = selected
                    ? new Vector2(0f, 2f + bob * (wholeMapView ? 2.5f : 3.5f))
                    : new Vector2(0f, 2f);
                zone.IconRoot.localScale = selected
                    ? new Vector3(
                        wholeMapView ? Mathf.Lerp(0.94f, 1.00f, pulse) : Mathf.Lerp(1.06f, 1.14f, pulse),
                        wholeMapView ? Mathf.Lerp(0.94f, 1.00f, pulse) : Mathf.Lerp(1.06f, 1.14f, pulse),
                        1f)
                    : Vector3.one;
                zone.IconImage.color = selected ? Color.white : new Color(1f, 1f, 1f, 0.78f);

                bool showChip = selected && !string.IsNullOrEmpty(zone.ChipLabel.text);
                zone.Chip.gameObject.SetActive(showChip);
                zone.Chip.rectTransform.localScale = showChip
                    ? new Vector3(
                        wholeMapView ? Mathf.Lerp(0.94f, 0.99f, pulse) : Mathf.Lerp(1.02f, 1.06f, pulse),
                        wholeMapView ? Mathf.Lerp(0.94f, 0.99f, pulse) : Mathf.Lerp(1.02f, 1.06f, pulse),
                        1f)
                    : Vector3.one;
            }
        }

        private void RefreshDinoTokens()
        {
            animatedTokens.Clear();
            for (int i = tokenLayer.childCount - 1; i >= 0; i -= 1)
            {
                Destroy(tokenLayer.GetChild(i).gameObject);
            }

            List<DinoViewModel> herbivores = BuildDinoViewModels(false);
            List<DinoViewModel> carnivores = BuildDinoViewModels(true);

            BuildTokenSeries(herbivores, herbivoreTokenAnchors, herbivoreDinoSprite, new Color(0.34f, 0.66f, 0.29f, 1f));
            BuildTokenSeries(carnivores, carnivoreTokenAnchors, carnivoreDinoSprite, new Color(0.74f, 0.42f, 0.28f, 1f));

            if (herbivores.Count == 0)
            {
                BuildAmbientToken(new Vector2(448f, 556f), herbivoreDinoSprite, string.Empty, new Color(0.46f, 0.79f, 0.33f, 1f), false, 0.9f);
            }

            if (carnivores.Count == 0)
            {
                BuildAmbientToken(new Vector2(1490f, 556f), carnivoreDinoSprite, string.Empty, new Color(0.83f, 0.52f, 0.36f, 1f), false, 0.9f);
            }
        }

        private void BuildTokenSeries(List<DinoViewModel> dinos, List<Vector2> anchors, Sprite familySprite, Color accent)
        {
            int count = Mathf.Min(dinos.Count, anchors.Count);
            for (int index = 0; index < count; index += 1)
            {
                DinoViewModel dino = dinos[index];
                float spriteScale = Mathf.Clamp(1.04f + (dino.Species.GuiScale - 1f) * 0.55f, 0.96f, 1.28f);
                BuildAmbientToken(anchors[index], familySprite, string.Empty, accent, true, spriteScale);
            }
        }

        private void BuildAmbientToken(Vector2 basePosition, Sprite dinoSprite, string shortMark, Color accent, bool pulse, float spriteScale)
        {
            RectTransform root = CreateRect("Token", tokenLayer);
            root.anchorMin = new Vector2(0f, 1f);
            root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0.5f, 0.5f);
            float width = 98f * mapZoom;
            float height = 78f * mapZoom;
            root.sizeDelta = new Vector2(width, height);
            root.anchoredPosition = ToAnchored(basePosition * mapZoom);

            RectTransform glowRect = CreateRect("Glow", root);
            glowRect.anchorMin = new Vector2(0.5f, 0.5f);
            glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            glowRect.pivot = new Vector2(0.5f, 0.5f);
            glowRect.sizeDelta = new Vector2(74f * mapZoom, 54f * mapZoom);
            glowRect.anchoredPosition = new Vector2(0f, -2f * mapZoom);
            Image glow = glowRect.gameObject.AddComponent<Image>();
            glow.sprite = pillSprite != null ? pillSprite : whiteSprite;
            glow.type = Image.Type.Sliced;
            glow.color = new Color(accent.r, accent.g, accent.b, 0.13f);
            glow.raycastTarget = false;

            RectTransform shadowRect = CreateRect("Shadow", root);
            shadowRect.anchorMin = new Vector2(0.5f, 1f);
            shadowRect.anchorMax = new Vector2(0.5f, 1f);
            shadowRect.pivot = new Vector2(0.5f, 1f);
            shadowRect.sizeDelta = new Vector2(44f * mapZoom, 10f * mapZoom);
            shadowRect.anchoredPosition = new Vector2(0f, -height + (12f * mapZoom));
            Image shadowBase = shadowRect.gameObject.AddComponent<Image>();
            shadowBase.sprite = pillSprite != null ? pillSprite : whiteSprite;
            shadowBase.type = Image.Type.Sliced;
            shadowBase.color = new Color(0f, 0f, 0f, 0.10f);
            shadowBase.raycastTarget = false;

            if (dinoSprite != null)
            {
                RectTransform spriteRect = CreateRect("Sprite", root);
                spriteRect.anchorMin = new Vector2(0.5f, 0.5f);
                spriteRect.anchorMax = new Vector2(0.5f, 0.5f);
                spriteRect.pivot = new Vector2(0.5f, 0.5f);
                spriteRect.sizeDelta = new Vector2(104f * mapZoom * spriteScale, 78f * mapZoom * spriteScale);
                spriteRect.anchoredPosition = new Vector2(0f, -2f * mapZoom);
                Image spriteImage = spriteRect.gameObject.AddComponent<Image>();
                spriteImage.sprite = dinoSprite;
                spriteImage.preserveAspect = true;
                spriteImage.color = Color.white;
                spriteImage.raycastTarget = false;
                Shadow spriteShadow = spriteRect.gameObject.AddComponent<Shadow>();
                spriteShadow.effectColor = new Color(0f, 0f, 0f, 0.16f);
                spriteShadow.effectDistance = new Vector2(0f, -3f);
            }
            else
            {
                Image circle = root.gameObject.AddComponent<Image>();
                circle.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
                circle.type = Image.Type.Sliced;
                circle.color = accent;
                circle.raycastTarget = false;
                Outline outline = root.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(1f, 1f, 1f, 0.6f);
                outline.effectDistance = new Vector2(2f, -2f);

                if (!string.IsNullOrEmpty(shortMark))
                {
                    Text label = CreateText("Label", root, shortMark, Mathf.RoundToInt(14f * mapZoom), FontStyle.Bold, Color.white);
                    Stretch(label.rectTransform, 0f, 0f, 0f, 0f);
                    label.alignment = TextAnchor.MiddleCenter;
                    label.raycastTarget = false;
                }
            }

            animatedTokens.Add(new AnimatedToken
            {
                Root = root,
                BasePosition = root.anchoredPosition,
                BaseScale = Vector3.one,
                Phase = UnityEngine.Random.value * 6.28f,
                Speed = 1.25f + UnityEngine.Random.value * 0.35f,
                BobAmplitude = 6.5f * mapZoom,
                Pulse = pulse
            });
        }

        private void UpdateAnimatedTokens()
        {
            if (animatedTokens.Count == 0)
            {
                return;
            }

            float time = Time.time;
            for (int index = 0; index < animatedTokens.Count; index += 1)
            {
                AnimatedToken token = animatedTokens[index];
                if (token.Root == null)
                {
                    continue;
                }

                float wave = Mathf.Sin(time * token.Speed + token.Phase);
                token.Root.anchoredPosition = token.BasePosition + new Vector2(0f, wave * token.BobAmplitude);
                if (token.Pulse)
                {
                    float scale = 1f + wave * 0.05f;
                    token.Root.localScale = token.BaseScale * scale;
                }
            }
        }

        private void RefreshInspector()
        {
            inspectorTitleText.text = zoneTitles[selectedSection];
            inspectorHintText.text = GetInspectorHint(selectedSection);
            UpdateInspectorWatermark();
            UpdateInspectorPreview();

            ClearChildren(inspectorContent);

            if (selectedSection == "main_lab")
            {
                BuildMainLabInspector();
            }
            else if (selectedSection == "herbivore_lab")
            {
                BuildLabInspector(false);
            }
            else if (selectedSection == "pterosaur_lab")
            {
                BuildPterosaurLabInspector();
            }
            else if (selectedSection == "carnivore_lab")
            {
                BuildLabInspector(true);
            }
            else if (selectedSection == "herbivore_pen")
            {
                BuildPenInspector(false);
            }
            else if (selectedSection == "carnivore_pen")
            {
                BuildPenInspector(true);
            }
            else if (selectedSection == "farm_district")
            {
                BuildFeedInspector();
            }
            else if (selectedSection == "zoo_district")
            {
                BuildFinanceInspector();
            }
            else if (selectedSection == "marine_lab")
            {
                BuildMarineLabInspector();
            }
            else if (selectedSection == "battle_gate")
            {
                BuildMissionInspector();
            }

            BuildLogInspector();
            LayoutRebuilder.ForceRebuildLayoutImmediate(inspectorContent);
            inspectorScrollRect.verticalNormalizedPosition = 1f;
        }

        private void UpdateInspectorWatermark()
        {
            if (inspectorWatermark == null)
            {
                return;
            }

            inspectorWatermark.sprite = GetZoneIconSprite(selectedSection);
            Color accent = zoneAccents[selectedSection];
            inspectorWatermark.color = new Color(accent.r, accent.g, accent.b, 0.08f);
        }

        private void UpdateInspectorPreview()
        {
            if (inspectorPreviewImage == null)
            {
                return;
            }

            inspectorPreviewImage.sprite = GetZoneIconSprite(selectedSection);
            Color accent = zoneAccents[selectedSection];
            if (inspectorPreviewCardImage != null)
            {
                inspectorPreviewCardImage.color = new Color(
                    Mathf.Lerp(1f, accent.r, 0.08f),
                    Mathf.Lerp(1f, accent.g, 0.08f),
                    Mathf.Lerp(1f, accent.b, 0.08f),
                    0.82f);
            }

            if (inspectorPreviewBackdropImage != null)
            {
                inspectorPreviewBackdropImage.color = new Color(
                    Mathf.Lerp(1f, accent.r, 0.12f),
                    Mathf.Lerp(1f, accent.g, 0.12f),
                    Mathf.Lerp(1f, accent.b, 0.12f),
                    0.18f);
            }

            if (inspectorPreviewAuraImage != null)
            {
                inspectorPreviewAuraImage.color = new Color(accent.r, accent.g, accent.b, 0.16f);
            }
        }

        private void BuildMainLabInspector()
        {
            LevelDefinition currentLevel = simulator.GetCurrentLevel(state);
            LevelDefinition nextLevel = simulator.GetNextLevel(state);

            RectTransform overview = CreateInspectorCard("연구 현황", "메인 연구소가 모든 확장 상한을 결정합니다.", zoneAccents["main_lab"]);
            AddCardMetric(overview, "레벨", "Lv." + state.Level);
            AddCardMetric(overview, "건물 상한", currentLevel.BuildingCap + "개");
            AddCardMetric(overview, "연구 상한", "초식 " + currentLevel.HerbivoreLabCap + " / 육식 " + currentLevel.CarnivoreLabCap);

            if (nextLevel != null)
            {
                AddCardMetric(overview, "다음 비용", "채소 " + nextLevel.VegetableCost + " / 고기 " + nextLevel.MeatCost);
            }
            else
            {
                AddMutedLine(overview, "메인 연구소가 최고 레벨에 도달했습니다.");
            }

            RectTransform actions = CreateInspectorCard("빠른 조작", "확장 루프를 빠르게 진행합니다.", zoneAccents["main_lab"]);
            RectTransform row = CreateButtonRow(actions);
            CreateActionButton(row, "연구소↑", CreditGold, delegate
            {
                HandleResult(simulator.UpgradeMainLab(state));
            }, 82f, 32f, 13);
            CreateActionButton(row, "농장+", FeedMint, delegate
            {
                HandleResult(simulator.BuildFarmDistrict(state));
            }, 82f, 32f, 13);
            CreateActionButton(row, "동물원+", ProgressBlue, delegate
            {
                HandleResult(simulator.BuildZooDistrict(state));
            }, 82f, 32f, 13);

            RectTransform production = CreateInspectorCard("현재 생산", "자원 루프와 전투 진행도를 한눈에 봅니다.", zoneAccents["main_lab"]);
            AddCardMetric(production, "10초 채소", "+" + simulator.GetFarmProductionPerTick(state));
            AddCardMetric(production, "10초 고기", "+" + simulator.GetZooProductionPerTick(state));
            AddCardMetric(production, "사육 공룡", simulator.CountOccupied(state) + "마리");
            AddCardMetric(production, "배틀 단계", "현재 " + state.BattleStage + " / " + simulator.BattleStages.Count);

            RectTransform target = CreateInspectorCard("다음 목표", "지금 단계에서 가장 가까운 해금 목표입니다.", zoneAccents["main_lab"]);
            AddMutedLine(target, simulator.GetNextUnlockText(state));
        }

        private void BuildLabInspector(bool carnivore)
        {
            string sectionId = carnivore ? "carnivore_lab" : "herbivore_lab";
            int currentLevel = carnivore ? state.CarnivoreLabLevel : state.HerbivoreLabLevel;
            int cap = carnivore ? simulator.GetCarnivoreLabCap(state) : simulator.GetHerbivoreLabCap(state);
            List<DinoSpeciesDefinition> unlocked = GetUnlockedSpecies(carnivore);
            List<DinoSpeciesDefinition> locked = GetLockedSpecies(carnivore);

            RectTransform description = CreateInspectorCard(
                carnivore ? "육식 연구소" : "초식 연구소",
                carnivore ? "포식 공룡을 제작해 전투 라인을 키웁니다." : "초식 공룡을 제작해 자원과 전투 기반을 만듭니다.",
                zoneAccents[sectionId]);

            AddCardMetric(description, "현재 레벨", currentLevel > 0 ? "Lv." + currentLevel : "미건설");
            AddCardMetric(description, "현재 상한", "Lv." + cap);

            if (cap == 0)
            {
                AddMutedLine(description, carnivore ? "메인 연구소 Lv.10부터 육식 연구소를 지을 수 있습니다." : "메인 연구소 Lv.5부터 초식 연구소를 지을 수 있습니다.");
                return;
            }

            RectTransform upgradeCard = CreateInspectorCard("연구소 확장", "레벨이 오를수록 새로운 종을 열 수 있습니다.", zoneAccents[sectionId]);
            int targetLevel = currentLevel + 1;
            if (targetLevel <= cap)
            {
                AddCardMetric(upgradeCard, "다음 비용", "채소 " + simulator.GetLabUpgradeVegetableCost(carnivore, targetLevel) + " / 고기 " + simulator.GetLabUpgradeMeatCost(carnivore, targetLevel));
                RectTransform upgradeRow = CreateButtonRow(upgradeCard);
                CreateActionButton(upgradeRow, currentLevel == 0 ? "건설" : "Lv." + targetLevel, zoneAccents[sectionId], delegate
                {
                    HandleResult(carnivore ? simulator.UpgradeCarnivoreLab(state) : simulator.UpgradeHerbivoreLab(state));
                }, 96f, 34f, 13);
            }
            else
            {
                AddMutedLine(upgradeCard, "현재 메인 연구소 단계에서 가능한 최대 레벨입니다.");
            }

            if (unlocked.Count > 0)
            {
                RectTransform market = CreateInspectorCard("부화 가능 공룡", "원하는 종을 선택해 서식지에 바로 배치합니다.", zoneAccents[sectionId]);
                for (int index = 0; index < unlocked.Count; index += 1)
                {
                    CreateSpeciesRow(market, unlocked[index], true);
                }
            }

            if (locked.Count > 0)
            {
                RectTransform lockedCard = CreateInspectorCard("다음 해금 예정", "레벨이 오르면 새로운 종이 들어옵니다.", zoneAccents[sectionId]);
                for (int index = 0; index < locked.Count; index += 1)
                {
                    CreateSpeciesRow(lockedCard, locked[index], false);
                }
            }
        }

        private void BuildPterosaurLabInspector()
        {
            BuildExpansionLabInspector(
                "pterosaur_lab",
                "익룡 외곽 연구소",
                "절벽과 활공 브리지를 활용하는 비행 계열 확장 연구 거점입니다.",
                "서쪽 외해 절벽",
                "활공 데크 · 공중 케이지 · 착륙 퍼치",
                "익룡 계열",
                "초식 연구소 보기",
                "herbivore_lab",
                "현재는 맵 탐색과 배치 검토를 위한 확장 섹션입니다.");
        }

        private void BuildMarineLabInspector()
        {
            BuildExpansionLabInspector(
                "marine_lab",
                "해양 외곽 연구소",
                "부두와 순환 수조를 활용하는 해양 계열 확장 연구 거점입니다.",
                "동쪽 외해 플랫폼",
                "해상 부두 · 관측 돔 · 순환 수조",
                "어룡 · 수장룡 계열",
                "동물원 보기",
                "zoo_district",
                "현재는 맵 탐색과 배치 검토를 위한 확장 섹션입니다.");
        }

        private void BuildExpansionLabInspector(
            string sectionId,
            string title,
            string description,
            string location,
            string specialty,
            string habitatPlan,
            string relatedNavTitle,
            string relatedSectionId,
            string statusLine)
        {
            RectTransform summary = CreateInspectorCard(title, description, zoneAccents[sectionId]);
            AddCardMetric(summary, "시설 상태", "확장 탐색 가능");
            AddCardMetric(summary, "입지", location);
            AddCardMetric(summary, "예정 서식", habitatPlan);

            RectTransform concept = CreateInspectorCard("연구 컨셉", "맵 외곽 해역을 활용하는 차세대 연구 구역입니다.", zoneAccents[sectionId]);
            AddCardMetric(concept, "핵심 시설", specialty);
            AddCardMetric(concept, "연계 구역", zoneTitles[relatedSectionId]);
            AddMutedLine(concept, statusLine);

            RectTransform actions = CreateInspectorCard("빠른 이동", "관련 구역과 전체 지도를 빠르게 확인합니다.", zoneAccents[sectionId]);
            RectTransform row = CreateButtonRow(actions);
            CreateActionButton(row, relatedNavTitle, zoneAccents[relatedSectionId], delegate
            {
                SelectSection(relatedSectionId);
            }, 96f, 32f, 12);
            CreateActionButton(row, "메인 보기", CreditGold, delegate
            {
                SelectSection("main_lab");
            }, 82f, 32f, 12);
            CreateActionButton(row, "전체 보기", FeedMint, delegate
            {
                ShowWholeMap();
            }, 82f, 32f, 12);
        }

        private void BuildPenInspector(bool carnivore)
        {
            string sectionId = carnivore ? "carnivore_pen" : "herbivore_pen";
            List<DinoViewModel> dinos = BuildDinoViewModels(carnivore);

            RectTransform summary = CreateInspectorCard(
                carnivore ? "육식 우리 관리" : "초식 우리 관리",
                carnivore ? "판매와 전투용 육식 공룡을 강화합니다." : "판매와 전투용 초식 공룡을 강화합니다.",
                zoneAccents[sectionId]);

            AddCardMetric(summary, "사육 수", dinos.Count + "마리");
            AddCardMetric(summary, "총 전투력", dinos.Sum(entry => entry.Power).ToString());

            if (dinos.Count == 0)
            {
                AddMutedLine(summary, "아직 배치된 공룡이 없습니다. 연구소에서 부화하세요.");
                return;
            }

            for (int index = 0; index < dinos.Count; index += 1)
            {
                DinoViewModel dinoView = dinos[index];
                RectTransform card = CreateInspectorCard(
                    dinoView.Species.DisplayName,
                    dinoView.Species.Title + " · Lv." + dinoView.Instance.Level,
                    dinoView.Species.AccentColor);

                AddCardMetric(card, "공격", dinoView.Instance.Attack.ToString());
                AddCardMetric(card, "방어", dinoView.Instance.Defense.ToString());
                AddCardMetric(card, "판매 가치", "채소 " + simulator.GetSellVegetables(dinoView.Species, dinoView.Instance.Level) + " / 고기 " + simulator.GetSellMeat(dinoView.Species, dinoView.Instance.Level));

                RectTransform buttonRow = CreateButtonRow(card);
                CreateActionButton(buttonRow, "강화", FeedMint, delegate
                {
                    HandleResult(simulator.LevelUpDino(state, dinoView.Instance.Id));
                }, 76f, 32f, 13);
                CreateActionButton(buttonRow, "판매", ProgressBlue, delegate
                {
                    HandleResult(simulator.SellDino(state, dinoView.Instance.Id));
                }, 76f, 32f, 13);
            }
        }

        private void BuildFeedInspector()
        {
            RectTransform summary = CreateInspectorCard("채소 농장 지구", "채소는 메인 연구소와 초식 계열 성장의 기본 자원입니다.", zoneAccents["farm_district"]);
            AddCardMetric(summary, "보유 채소", state.Vegetables.ToString());
            AddCardMetric(summary, "농장 수", state.FarmCount + " / " + simulator.GetMaxDistrictCount(state));
            AddCardMetric(summary, "농장 레벨", "Lv." + state.FarmLevel);
            AddCardMetric(summary, "10초 생산", simulator.GetFarmProductionPerTick(state).ToString());

            RectTransform actions = CreateInspectorCard("농장 운영", "새 농장을 짓거나 전체 농장 레벨을 올립니다.", zoneAccents["farm_district"]);
            RectTransform row = CreateButtonRow(actions);
            CreateActionButton(row, "농장 추가", CreditGold, delegate
            {
                HandleResult(simulator.BuildFarmDistrict(state));
            }, 94f, 34f, 13);
            CreateActionButton(row, "농장 강화", FeedMint, delegate
            {
                HandleResult(simulator.UpgradeFarmDistrict(state));
            }, 94f, 34f, 13);

            AddMutedLine(actions, "농장 레벨이 오를수록 10초마다 얻는 채소가 늘어납니다.");
        }

        private void BuildFinanceInspector()
        {
            RectTransform summary = CreateInspectorCard("고기 동물원 지구", "고기는 메인 연구소와 육식 공룡 제작의 핵심 자원입니다.", zoneAccents["zoo_district"]);
            AddCardMetric(summary, "보유 고기", state.Meat.ToString());
            AddCardMetric(summary, "동물원 수", state.ZooCount + " / " + simulator.GetMaxDistrictCount(state));
            AddCardMetric(summary, "동물원 레벨", "Lv." + state.ZooLevel);
            AddCardMetric(summary, "10초 생산", simulator.GetZooProductionPerTick(state).ToString());

            RectTransform actions = CreateInspectorCard("동물원 운영", "새 동물원을 짓거나 전체 레벨을 올립니다.", zoneAccents["zoo_district"]);
            RectTransform row = CreateButtonRow(actions);
            CreateActionButton(row, "동물원 추가", ProgressBlue, delegate
            {
                HandleResult(simulator.BuildZooDistrict(state));
            }, 94f, 34f, 13);
            CreateActionButton(row, "동물원 강화", CreditGold, delegate
            {
                HandleResult(simulator.UpgradeZooDistrict(state));
            }, 94f, 34f, 13);

            AddMutedLine(actions, "동물원 레벨이 오를수록 10초마다 얻는 고기가 늘어납니다.");
        }

        private void BuildMissionInspector()
        {
            BattleStageDefinition currentBattle = simulator.GetCurrentBattleStage(state);

            RectTransform summary = CreateInspectorCard("배틀 게이트", "공룡 전체 전투력을 모아 악당 공룡 단계에 도전합니다.", zoneAccents["battle_gate"]);
            AddCardMetric(summary, "현재 단계", currentBattle != null ? currentBattle.Title : "정복 완료");
            AddCardMetric(summary, "전투력", simulator.GetTotalBattlePower(state).ToString());

            if (currentBattle == null)
            {
                AddMutedLine(summary, "모든 배틀 단계를 돌파했습니다.");
                return;
            }

            RectTransform stageCard = CreateInspectorCard(currentBattle.Title, currentBattle.EnemyName, zoneAccents["battle_gate"]);
            AddCardMetric(stageCard, "필요 전투력", currentBattle.EnemyPower.ToString());
            AddCardMetric(stageCard, "승리 보상", "채소 " + currentBattle.RewardVegetables + " / 고기 " + currentBattle.RewardMeat);

            RectTransform row = CreateButtonRow(stageCard);
            CreateActionButton(row, "도전", DangerRed, delegate
            {
                HandleResult(simulator.ChallengeBattle(state));
            }, 84f, 34f, 13);
        }

        private void BuildLogInspector()
        {
            RectTransform logs = CreateInspectorCard("최근 운영 로그", "자동으로 기록된 최근 이벤트입니다.", new Color(0.38f, 0.58f, 0.34f, 1f));
            for (int index = 0; index < state.Log.Count; index += 1)
            {
                LogEntry entry = state.Log[index];
                AddMutedLine(logs, entry.Stamp + " · " + entry.Message);
            }
        }

        private void CreateSpeciesRow(RectTransform parent, DinoSpeciesDefinition species, bool enabled)
        {
            RectTransform row = CreateRowCard(parent, species.AccentColor);
            HorizontalLayoutGroup rowLayout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            rowLayout.spacing = 8f;
            rowLayout.childControlHeight = true;
            rowLayout.childControlWidth = true;
            rowLayout.childForceExpandHeight = false;
            rowLayout.childForceExpandWidth = false;

            RectTransform badge = CreateRect("Badge", row);
            LayoutElement badgeLayout = badge.gameObject.AddComponent<LayoutElement>();
            badgeLayout.preferredWidth = 48f;
            badgeLayout.preferredHeight = 48f;
            Image badgeBg = badge.gameObject.AddComponent<Image>();
            badgeBg.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
            badgeBg.type = Image.Type.Sliced;
            badgeBg.color = species.AccentColor;
            Text badgeText = CreateText("BadgeText", badge, species.ShortMark, 16, FontStyle.Bold, Color.white);
            Stretch(badgeText.rectTransform, 0f, 0f, 0f, 0f);
            badgeText.alignment = TextAnchor.MiddleCenter;

            RectTransform body = CreateRect("Body", row);
            LayoutElement bodyLayout = body.gameObject.AddComponent<LayoutElement>();
            bodyLayout.flexibleWidth = 1f;
            VerticalLayoutGroup bodyGroup = body.gameObject.AddComponent<VerticalLayoutGroup>();
            bodyGroup.spacing = 1f;
            bodyGroup.childControlHeight = true;
            bodyGroup.childControlWidth = true;
            bodyGroup.childForceExpandHeight = false;
            bodyGroup.childForceExpandWidth = true;

            CreateText("Name", body, species.DisplayName, 16, FontStyle.Bold, TextDark);
            CreateText("Meta", body, species.Title + " · 채소 " + species.VegetableCost + " / 고기 " + species.MeatCost, 13, FontStyle.Normal, TextMuted);

            if (enabled)
            {
                CreateActionButton(row, "부화", species.AccentColor, delegate
                {
                    HandleResult(simulator.HatchDino(state, species.Id));
                }, 64f, 34f, 13, Color.white);
            }
            else
            {
                RectTransform lockChip = CreateRect("Locked", row);
                LayoutElement lockLayout = lockChip.gameObject.AddComponent<LayoutElement>();
                lockLayout.preferredWidth = 74f;
                lockLayout.preferredHeight = 34f;
                Image lockBg = lockChip.gameObject.AddComponent<Image>();
                lockBg.sprite = pillSprite != null ? pillSprite : whiteSprite;
                lockBg.type = Image.Type.Sliced;
                lockBg.color = new Color(0.77f, 0.77f, 0.74f, 1f);
                Text lockText = CreateText("LockedText", lockChip, "연구 " + species.ResearchLevel, 13, FontStyle.Bold, TextMuted);
                Stretch(lockText.rectTransform, 0f, 0f, 0f, 0f);
                lockText.alignment = TextAnchor.MiddleCenter;
            }
        }

        private RectTransform CreateInspectorCard(string title, string description, Color accent)
        {
            RectTransform card = CreatePanel(title + "Card", inspectorContent, new Color(1f, 1f, 1f, 0.82f), new Color(accent.r * 0.72f, accent.g * 0.72f, accent.b * 0.72f, 0.72f), 10, 8, 10, 8);
            VerticalLayoutGroup layout = card.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 7f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.padding = new RectOffset(12, 12, 10, 12);
            ContentSizeFitter fitter = card.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            Image ribbon = CreateImage("Ribbon", card, accent);
            ribbon.sprite = pillSprite != null ? pillSprite : whiteSprite;
            ribbon.type = Image.Type.Sliced;
            LayoutElement ribbonLayout = ribbon.gameObject.AddComponent<LayoutElement>();
            ribbonLayout.preferredHeight = 6f;

            RectTransform headerRow = CreateRect("HeaderRow", card);
            HorizontalLayoutGroup headerLayout = headerRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            headerLayout.spacing = 10f;
            headerLayout.childControlHeight = true;
            headerLayout.childControlWidth = true;
            headerLayout.childForceExpandHeight = false;
            headerLayout.childForceExpandWidth = false;

            RectTransform iconTile = CreateRect("IconTile", headerRow);
            LayoutElement iconTileLayout = iconTile.gameObject.AddComponent<LayoutElement>();
            iconTileLayout.preferredWidth = 56f;
            iconTileLayout.preferredHeight = 56f;
            Image iconTileBg = iconTile.gameObject.AddComponent<Image>();
            iconTileBg.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
            iconTileBg.type = Image.Type.Sliced;
            iconTileBg.color = new Color(
                Mathf.Lerp(1f, accent.r, 0.20f),
                Mathf.Lerp(1f, accent.g, 0.20f),
                Mathf.Lerp(1f, accent.b, 0.20f),
                0.92f);

            RectTransform iconInset = CreateRect("IconInset", iconTile);
            Stretch(iconInset, 6f, 6f, 6f, 6f);
            Image iconImage = iconInset.gameObject.AddComponent<Image>();
            iconImage.sprite = GetZoneIconSprite(selectedSection);
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
            iconImage.color = Color.white;

            RectTransform textStack = CreateRect("TextStack", headerRow);
            LayoutElement textStackLayout = textStack.gameObject.AddComponent<LayoutElement>();
            textStackLayout.flexibleWidth = 1f;
            VerticalLayoutGroup textStackGroup = textStack.gameObject.AddComponent<VerticalLayoutGroup>();
            textStackGroup.spacing = 2f;
            textStackGroup.childControlHeight = true;
            textStackGroup.childControlWidth = true;
            textStackGroup.childForceExpandHeight = false;
            textStackGroup.childForceExpandWidth = true;

            Text titleLabel = CreateText("Title", textStack, title, 16, FontStyle.Bold, accent * 0.82f);
            titleLabel.color = new Color(titleLabel.color.r, titleLabel.color.g, titleLabel.color.b, 1f);
            Text descLabel = CreateText("Description", textStack, description, 12, FontStyle.Normal, TextMuted);
            descLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            descLabel.verticalOverflow = VerticalWrapMode.Overflow;
            return card;
        }

        private RectTransform CreateRowCard(Transform parent, Color accent)
        {
            RectTransform row = CreatePanel("RowCard", parent, new Color(1f, 1f, 1f, 0.78f), new Color(accent.r * 0.75f, accent.g * 0.75f, accent.b * 0.75f, 0.42f), 8, 6, 8, 6);
            ContentSizeFitter fitter = row.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return row;
        }

        private void AddCardMetric(RectTransform parent, string label, string value)
        {
            RectTransform row = CreateRect("MetricRow", parent);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;
            layout.padding = new RectOffset(0, 0, 0, 0);

            Text left = CreateText("Label", row, label, 12, FontStyle.Bold, TextMuted);
            LayoutElement leftLayout = left.gameObject.AddComponent<LayoutElement>();
            leftLayout.preferredWidth = 68f;
            leftLayout.preferredHeight = 18f;

            Text right = CreateText("Value", row, value, 13, FontStyle.Bold, TextDark);
            LayoutElement rightLayout = right.gameObject.AddComponent<LayoutElement>();
            rightLayout.flexibleWidth = 1f;
        }

        private void AddMutedLine(RectTransform parent, string line)
        {
            Text label = CreateText("Line", parent, line, 11, FontStyle.Normal, TextMuted);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
        }

        private RectTransform CreateButtonRow(Transform parent)
        {
            RectTransform row = CreateRect("ButtonRow", parent);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;
            return row;
        }

        private void SelectSection(string sectionId)
        {
            selectedSection = sectionId;
            if (mapZoom < FocusZoom)
            {
                SetMapZoom(FocusZoom, false);
            }
            else
            {
                FocusOnZone(sectionId);
            }
            RefreshMapZones();
            RefreshInspector();
        }

        private void HandleViewportScroll(float delta)
        {
            SetMapZoom(mapZoom + delta * 0.06f, false);
        }

        private void ShowWholeMap()
        {
            mapZoom = Mathf.Clamp(GetZoomToFit() * 0.995f, MinZoom, MaxZoom);
            ApplyMapZoom();
            RefreshDinoTokens();

            Canvas.ForceUpdateCanvases();
            if (mapScrollRect != null)
            {
                mapScrollRect.horizontalNormalizedPosition = 0.5f;
                mapScrollRect.verticalNormalizedPosition = 0.5f;
            }

            RefreshMapZones();
        }

        private void FocusOnZone(string sectionId)
        {
            ZoneView zone;
            if (!zones.TryGetValue(sectionId, out zone) || mapScrollRect == null)
            {
                return;
            }

            Canvas.ForceUpdateCanvases();

            Rect viewportRect = mapViewport.rect;
            Rect contentRect = mapContent.rect;
            Rect scaled = ScaleRect(zone.BaseRect, mapZoom);
            float zoneLeft = currentMapImageOffset.x + scaled.x;
            float zoneTop = -currentMapImageOffset.y + scaled.y;

            float maxX = Mathf.Max(0f, contentRect.width - viewportRect.width);
            float maxY = Mathf.Max(0f, contentRect.height - viewportRect.height);
            float targetX = Mathf.Clamp(zoneLeft + scaled.width * 0.5f - viewportRect.width * 0.5f, 0f, maxX);
            float targetY = Mathf.Clamp(zoneTop + scaled.height * 0.5f - viewportRect.height * 0.5f, 0f, maxY);

            mapScrollRect.horizontalNormalizedPosition = maxX > 0f ? targetX / maxX : 0.5f;
            mapScrollRect.verticalNormalizedPosition = maxY > 0f ? 1f - (targetY / maxY) : 0.5f;
        }

        private void SetMapZoom(float targetZoom, bool keepCenter)
        {
            float clamped = Mathf.Clamp(targetZoom, MinZoom, MaxZoom);
            float horizontal = mapScrollRect != null ? mapScrollRect.horizontalNormalizedPosition : 0f;
            float vertical = mapScrollRect != null ? mapScrollRect.verticalNormalizedPosition : 1f;

            mapZoom = clamped;
            ApplyMapZoom();
            RefreshDinoTokens();

            Canvas.ForceUpdateCanvases();
            if (mapScrollRect != null)
            {
                if (keepCenter)
                {
                    mapScrollRect.horizontalNormalizedPosition = horizontal;
                    mapScrollRect.verticalNormalizedPosition = vertical;
                }
                else
                {
                    FocusOnZone(selectedSection);
                }
            }
        }

        private float GetZoomToFit()
        {
            if (mapViewport == null)
            {
                return 1f;
            }

            Canvas.ForceUpdateCanvases();
            float fitX = mapViewport.rect.width / MapBaseSize.x;
            float fitY = mapViewport.rect.height / MapBaseSize.y;
            return Mathf.Clamp(Mathf.Min(fitX, fitY), MinZoom, MaxZoom);
        }

        private void ApplyMapZoom()
        {
            if (mapContent == null || mapImage == null)
            {
                return;
            }

            Vector2 scaled = MapBaseSize * mapZoom;
            Vector2 bias = MapVisualBias * mapZoom;
            Vector2 contentSize = scaled;
            Vector2 imageOffset = Vector2.zero;
            if (mapViewport != null)
            {
                contentSize = new Vector2(
                    Mathf.Max(scaled.x + Mathf.Abs(bias.x) * 2f, mapViewport.rect.width),
                    Mathf.Max(scaled.y + Mathf.Abs(bias.y) * 2f, mapViewport.rect.height));
                imageOffset = new Vector2(
                    (contentSize.x - scaled.x) * 0.5f + bias.x,
                    -((contentSize.y - scaled.y) * 0.5f + bias.y));
            }

            mapContent.sizeDelta = contentSize;
            mapContent.anchoredPosition = Vector2.zero;
            currentMapImageOffset = imageOffset;

            mapImage.rectTransform.anchorMin = new Vector2(0f, 1f);
            mapImage.rectTransform.anchorMax = new Vector2(0f, 1f);
            mapImage.rectTransform.pivot = new Vector2(0f, 1f);
            mapImage.rectTransform.anchoredPosition = imageOffset;
            mapImage.rectTransform.sizeDelta = scaled;
            tokenLayer.anchorMin = new Vector2(0f, 1f);
            tokenLayer.anchorMax = new Vector2(0f, 1f);
            tokenLayer.pivot = new Vector2(0f, 1f);
            tokenLayer.anchoredPosition = imageOffset;
            tokenLayer.sizeDelta = scaled;

            foreach (KeyValuePair<string, ZoneView> entry in zones)
            {
                ZoneView zone = entry.Value;
                ApplyScaledRect(zone.Root, zone.BaseRect, mapZoom);
            }
        }

        private void ApplyScaledRect(RectTransform rectTransform, Rect baseRect, float zoom)
        {
            rectTransform.anchoredPosition = new Vector2(baseRect.x * zoom, -baseRect.y * zoom);
            rectTransform.sizeDelta = new Vector2(baseRect.width * zoom, baseRect.height * zoom);
        }

        private Rect ScaleRect(Rect baseRect, float zoom)
        {
            return new Rect(baseRect.x * zoom, baseRect.y * zoom, baseRect.width * zoom, baseRect.height * zoom);
        }

        private Vector2 ToAnchored(Vector2 mapPoint)
        {
            return new Vector2(mapPoint.x, -mapPoint.y);
        }

        private List<DinoViewModel> BuildDinoViewModels(bool carnivore)
        {
            List<DinoViewModel> result = new List<DinoViewModel>();
            for (int index = 0; index < state.Paddocks.Count; index += 1)
            {
                DinoInstance dino = state.Paddocks[index];
                if (dino == null)
                {
                    continue;
                }

                DinoSpeciesDefinition species = simulator.GetSpecies(dino.SpeciesId);
                if (IsCarnivore(species) != carnivore)
                {
                    continue;
                }

                result.Add(new DinoViewModel
                {
                    Instance = dino,
                    Species = species,
                    Power = dino.Attack + dino.Defense + dino.Level * 6
                });
            }

            return result;
        }

        private List<DinoSpeciesDefinition> GetUnlockedSpecies(bool carnivore)
        {
            return simulator.Species
                .Where(definition => IsCarnivore(definition) == carnivore && definition.ResearchLevel <= (carnivore ? state.CarnivoreLabLevel : state.HerbivoreLabLevel))
                .OrderBy(definition => definition.ResearchLevel)
                .ToList();
        }

        private List<DinoSpeciesDefinition> GetLockedSpecies(bool carnivore)
        {
            return simulator.Species
                .Where(definition => IsCarnivore(definition) == carnivore && definition.ResearchLevel > (carnivore ? state.CarnivoreLabLevel : state.HerbivoreLabLevel))
                .OrderBy(definition => definition.ResearchLevel)
                .Take(3)
                .ToList();
        }

        private bool IsCarnivore(DinoSpeciesDefinition definition)
        {
            return definition.Family == DinoFamily.Carnivore;
        }

        private string GetInspectorHint(string sectionId)
        {
            if (sectionId == "main_lab")
            {
                return "메인 연구소 레벨과 건물/연구 상한을 관리합니다.";
            }

            if (sectionId == "herbivore_lab" || sectionId == "carnivore_lab")
            {
                return "연구소 레벨을 올려 새로운 공룡 종을 해금하고 제작합니다.";
            }

            if (sectionId == "pterosaur_lab")
            {
                return "익룡 비행 계열을 위한 절벽형 외곽 연구소입니다.";
            }

            if (sectionId == "herbivore_pen" || sectionId == "carnivore_pen")
            {
                return "우리 안 공룡을 강화하거나 판매해 자원과 전투력을 관리합니다.";
            }

            if (sectionId == "farm_district")
            {
                return "채소를 자동 생산하는 지구입니다.";
            }

            if (sectionId == "zoo_district")
            {
                return "고기를 자동 생산하는 지구입니다.";
            }

            if (sectionId == "marine_lab")
            {
                return "어룡·수장룡 해양 계열을 위한 해상 연구 플랫폼입니다.";
            }

            return "악당 공룡 단계에 도전하는 전투 게이트입니다.";
        }

        private string GetZoneBadgeTitle(string sectionId)
        {
            if (sectionId == "main_lab")
            {
                return "메인";
            }

            if (sectionId == "herbivore_lab")
            {
                return "초식 연구";
            }

            if (sectionId == "pterosaur_lab")
            {
                return "익룡 연구";
            }

            if (sectionId == "carnivore_lab")
            {
                return "육식 연구";
            }

            if (sectionId == "herbivore_pen")
            {
                return "초식 우리";
            }

            if (sectionId == "carnivore_pen")
            {
                return "육식 우리";
            }

            if (sectionId == "farm_district")
            {
                return "채소";
            }

            if (sectionId == "zoo_district")
            {
                return "고기";
            }

            if (sectionId == "marine_lab")
            {
                return "해양 연구";
            }

            return "배틀";
        }

        private string GetSummaryZoneId(string key)
        {
            if (key == "research")
            {
                return "main_lab";
            }

            if (key == "resources")
            {
                return "farm_district";
            }

            if (key == "habitats")
            {
                return "zoo_district";
            }

            return "battle_gate";
        }

        private Color GetSummaryAccent(string key)
        {
            if (key == "research")
            {
                return CreditGold;
            }

            if (key == "resources")
            {
                return FeedMint;
            }

            if (key == "habitats")
            {
                return ProgressBlue;
            }

            return DangerRed;
        }

        private void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            Type inputSystemType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemType != null)
            {
                eventSystem.AddComponent(inputSystemType);
            }
            else
            {
                eventSystem.AddComponent<StandaloneInputModule>();
            }

            DontDestroyOnLoad(eventSystem);
        }

        private Canvas CreateCanvas()
        {
            GameObject canvasGo = new GameObject("RuntimeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            if (captureVerificationScreenshot)
            {
                verificationScreenshotCamera = CreateVerificationScreenshotCamera();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = verificationScreenshotCamera;
                canvas.planeDistance = 100f;
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private Camera CreateVerificationScreenshotCamera()
        {
            GameObject cameraRoot = new GameObject("VerificationScreenshotCamera", typeof(Camera));
            cameraRoot.transform.SetParent(transform, false);

            Camera camera = cameraRoot.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = CanvasSky;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 500f;
            camera.depth = 100f;
            camera.enabled = true;
            return camera;
        }

        private void LoadZoneIcons()
        {
            zoneIconSprites.Clear();
            foreach (KeyValuePair<string, string> entry in zoneIconResources)
            {
                Sprite sprite = LoadResourceSprite(entry.Value);
                if (sprite == null)
                {
                    continue;
                }

                zoneIconSprites[entry.Key] = sprite;
            }
        }

        private void LoadDinoSprites()
        {
            herbivoreDinoSprite = LoadResourceSprite("Art/Dinos/herbivore_hatchling");
            carnivoreDinoSprite = LoadResourceSprite("Art/Dinos/carnivore_hatchling");
        }

        private Sprite GetZoneIconSprite(string sectionId)
        {
            Sprite sprite;
            if (zoneIconSprites.TryGetValue(sectionId, out sprite))
            {
                return sprite;
            }

            return whiteSprite;
        }

        private Sprite BuildWhiteSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.name = "RuntimeWhite";
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }

        private Sprite BuildRoundedSprite(string name, int size, int radius)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = name;

            float max = size - 1f;
            float corner = Mathf.Clamp(radius - 0.5f, 1f, size * 0.5f);

            for (int y = 0; y < size; y += 1)
            {
                for (int x = 0; x < size; x += 1)
                {
                    float sampleX = x;
                    float sampleY = y;
                    float alpha = 1f;

                    if (sampleX < corner && sampleY < corner)
                    {
                        alpha = GetCornerAlpha(sampleX, sampleY, corner, corner, corner);
                    }
                    else if (sampleX > max - corner && sampleY < corner)
                    {
                        alpha = GetCornerAlpha(sampleX, sampleY, max - corner, corner, corner);
                    }
                    else if (sampleX < corner && sampleY > max - corner)
                    {
                        alpha = GetCornerAlpha(sampleX, sampleY, corner, max - corner, corner);
                    }
                    else if (sampleX > max - corner && sampleY > max - corner)
                    {
                        alpha = GetCornerAlpha(sampleX, sampleY, max - corner, max - corner, corner);
                    }

                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0u,
                SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
        }

        private float GetCornerAlpha(float sampleX, float sampleY, float centerX, float centerY, float radius)
        {
            float distance = Vector2.Distance(new Vector2(sampleX, sampleY), new Vector2(centerX, centerY));
            if (distance <= radius - 1f)
            {
                return 1f;
            }

            return Mathf.Clamp01(radius + 0.25f - distance);
        }

        private Sprite LoadMapSprite()
        {
            Texture2D texture = Resources.Load<Texture2D>("Art/Maps/ranch_island_map_final");
            if (texture == null)
            {
                texture = Resources.Load<Texture2D>("Art/Maps/ranch_island_map_production_v3");
            }

            if (texture == null)
            {
                texture = Resources.Load<Texture2D>("Art/Maps/ranch_island_map_production_v2");
            }

            if (texture == null)
            {
                texture = Resources.Load<Texture2D>("Art/Maps/ranch_island_map_production_v1");
            }

            if (texture == null)
            {
                texture = Resources.Load<Texture2D>("Art/Maps/ranch_island_map_tinyfarm");
            }

            if (texture == null)
            {
                texture = Resources.Load<Texture2D>("Art/Maps/ranch_island_map");
            }

            if (texture == null)
            {
                Texture2D fallback = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                fallback.SetPixels(new[]
                {
                    PageTint, PageTint,
                    new Color(0.62f, 0.82f, 0.52f, 1f), new Color(0.62f, 0.82f, 0.52f, 1f)
                });
                fallback.Apply();
                texture = fallback;
            }

            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
        }

        private Sprite LoadResourceSprite(string resourcePath)
        {
            Sprite sprite = Resources.Load<Sprite>(resourcePath);
            if (sprite != null)
            {
                return sprite;
            }

            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                return null;
            }

            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
        }

        private RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private Image CreateImage(string name, Transform parent, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = whiteSprite;
            image.type = Image.Type.Simple;
            image.color = color;
            return image;
        }

        private Text CreateText(string name, Transform parent, string value, int size, FontStyle style, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            Text text = rect.gameObject.AddComponent<Text>();
            text.font = uiFont;
            text.text = value;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.alignment = TextAnchor.UpperLeft;
            return text;
        }

        private RectTransform CreatePanel(string name, Transform parent, Color bg, Color outlineColor, int padLeft, int padTop, int padRight, int padBottom)
        {
            RectTransform rect = CreateRect(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
            image.type = Image.Type.Sliced;
            image.color = bg;

            Outline outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = outlineColor;
            outline.effectDistance = new Vector2(1f, -1f);

            Shadow shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = ShadowBrown;
            shadow.effectDistance = new Vector2(0f, -8f);

            Image shine = CreateImage("Shine", rect, GlowCream);
            shine.sprite = roundedPanelSprite != null ? roundedPanelSprite : whiteSprite;
            shine.type = Image.Type.Sliced;
            shine.raycastTarget = false;
            AddIgnoredLayoutDecoration(shine.gameObject);
            shine.rectTransform.anchorMin = new Vector2(0f, 0.48f);
            shine.rectTransform.anchorMax = new Vector2(1f, 1f);
            shine.rectTransform.offsetMin = new Vector2(2f, -2f);
            shine.rectTransform.offsetMax = new Vector2(-2f, -2f);

            return rect;
        }

        private Button CreateActionButton(Transform parent, string title, Color fill, Action onClick, float width = 88f, float height = 34f, int fontSize = 13, Color? fontColor = null)
        {
            RectTransform rect = CreateRect(title + "Button", parent);
            LayoutElement layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.preferredHeight = height;

            Image bg = rect.gameObject.AddComponent<Image>();
            bg.sprite = pillSprite != null ? pillSprite : whiteSprite;
            bg.type = Image.Type.Sliced;
            bg.color = fill;

            Outline outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(fill.r * 0.6f, fill.g * 0.6f, fill.b * 0.6f, 0.92f);
            outline.effectDistance = new Vector2(1f, -1f);

            Shadow shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(fill.r * 0.25f, fill.g * 0.25f, fill.b * 0.25f, 0.20f);
            shadow.effectDistance = new Vector2(0f, -4f);

            Image shine = CreateImage("ButtonShine", rect, new Color(1f, 1f, 1f, 0.16f));
            shine.sprite = pillSprite != null ? pillSprite : whiteSprite;
            shine.type = Image.Type.Sliced;
            shine.raycastTarget = false;
            AddIgnoredLayoutDecoration(shine.gameObject);
            shine.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            shine.rectTransform.anchorMax = new Vector2(1f, 1f);
            shine.rectTransform.offsetMin = new Vector2(2f, -2f);
            shine.rectTransform.offsetMax = new Vector2(-2f, -2f);

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.92f);
            colors.pressedColor = new Color(0.88f, 0.88f, 0.88f, 0.95f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.transition = Selectable.Transition.ColorTint;
            button.onClick.AddListener(delegate
            {
                if (onClick != null)
                {
                    onClick();
                }
            });

            Text label = CreateText("Label", rect, title, fontSize, FontStyle.Bold, fontColor ?? Color.white);
            Stretch(label.rectTransform, 0f, 0f, 0f, 0f);
            label.alignment = TextAnchor.MiddleCenter;
            return button;
        }

        private void UpdateAmbientUiMotion()
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 1.85f);
            float bob = Mathf.Sin(Time.unscaledTime * 1.6f);

            if (inspectorPreviewArtRoot != null)
            {
                inspectorPreviewArtRoot.anchoredPosition = new Vector2(0f, bob * 3f);
                inspectorPreviewArtRoot.localScale = new Vector3(
                    Mathf.Lerp(0.985f, 1.02f, pulse),
                    Mathf.Lerp(0.985f, 1.02f, pulse),
                    1f);
            }

            if (progressFillShine != null && progressFill != null)
            {
                float fillWidth = progressFill.rectTransform.rect.width;
                bool showShine = fillWidth > 26f;
                progressFillShine.gameObject.SetActive(showShine);
                if (showShine)
                {
                    float shineWidth = Mathf.Clamp(fillWidth * 0.34f, 34f, 92f);
                    float travel = fillWidth + shineWidth;
                    progressFillShine.sizeDelta = new Vector2(shineWidth, 0f);
                    progressFillShine.anchoredPosition = new Vector2(Mathf.Repeat(Time.unscaledTime * 48f, travel) - shineWidth, 0f);
                }
            }
        }

        private RectTransform CreateSoftChip(Transform parent, string title, Color fill, Color textColor, float width, float height, int fontSize)
        {
            RectTransform rect = CreateRect(title + "Chip", parent);
            LayoutElement layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.preferredHeight = height;

            Image bg = rect.gameObject.AddComponent<Image>();
            bg.sprite = pillSprite != null ? pillSprite : whiteSprite;
            bg.type = Image.Type.Sliced;
            bg.color = fill;

            Outline outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(fill.r * 0.72f, fill.g * 0.72f, fill.b * 0.72f, 0.92f);
            outline.effectDistance = new Vector2(1f, -1f);

            Text label = CreateText("Label", rect, title, fontSize, FontStyle.Bold, textColor);
            Stretch(label.rectTransform, 0f, 0f, 0f, 0f);
            label.alignment = TextAnchor.MiddleCenter;
            return rect;
        }

        private void AddIgnoredLayoutDecoration(GameObject target)
        {
            LayoutElement layout = target.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = target.AddComponent<LayoutElement>();
            }

            layout.ignoreLayout = true;
        }

        private void Stretch(RectTransform rect, float left, float top, float right, float bottom)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private void ClearChildren(Transform target)
        {
            for (int index = target.childCount - 1; index >= 0; index -= 1)
            {
                Destroy(target.GetChild(index).gameObject);
            }
        }

        private sealed class DinoViewModel
        {
            public DinoInstance Instance;
            public DinoSpeciesDefinition Species;
            public int Power;
        }
    }
}
