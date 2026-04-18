using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class BuildFullGame
{
    public static void Execute()
    {
        Sprite squareSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/WhiteSquare.png");
        Sprite circleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Circle256.png");

        if (squareSprite == null || circleSprite == null)
        {
            Debug.LogError("Missing sprites! Ensure WhiteSquare.png and Circle256.png are in Assets/Sprites/");
            return;
        }

        // ========================================
        // 1. CAMERA SETUP
        // ========================================
        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0, 1, -10);
        cam.orthographicSize = 6;
        cam.backgroundColor = new Color(0.25f, 0.5f, 0.85f);
        EditorUtility.SetDirty(cam.gameObject);

        // ========================================
        // 2. BACKGROUNDS — MARITIME THEME
        // ========================================
        // Sky gradient (upper)
        var sky = MakeSprite("Sky", squareSprite, new Color(0.45f, 0.75f, 0.95f),
            new Vector3(0, 5, 5), new Vector3(30, 10, 1), -10);
        // Sky lower band (horizon glow)
        MakeSprite("HorizonGlow", squareSprite, new Color(0.85f, 0.7f, 0.5f),
            new Vector3(0, 0.5f, 5), new Vector3(30, 1.5f, 1), -9);
        // Ocean deep
        var ocean = MakeSprite("Ocean", squareSprite, new Color(0.05f, 0.25f, 0.55f),
            new Vector3(0, -3.5f, 5), new Vector3(30, 6, 1), -8);
        // Ocean surface wave band
        MakeSprite("OceanSurface", squareSprite, new Color(0.1f, 0.4f, 0.7f),
            new Vector3(0, -0.3f, 4.9f), new Vector3(30, 1.2f, 1), -7);
        // Wave crests (decorative)
        for (int w = 0; w < 8; w++)
        {
            float wx = -10f + w * 3.2f;
            MakeSprite("Wave" + w, circleSprite, new Color(0.35f, 0.6f, 0.85f, 0.6f),
                new Vector3(wx, 0.15f, 4.8f), new Vector3(2.5f, 0.3f, 1), -6);
        }
        // Foam line at water surface
        MakeSprite("FoamLine", squareSprite, new Color(0.85f, 0.92f, 0.97f, 0.5f),
            new Vector3(0, 0.25f, 4.7f), new Vector3(30, 0.12f, 1), -5);

        // ========================================
        // 2b. SUN (left side)
        // ========================================
        // Sun glow
        MakeSprite("SunGlow", circleSprite, new Color(1f, 0.9f, 0.4f, 0.25f),
            new Vector3(-8f, 6.5f, 5), new Vector3(5f, 5f, 1), -9);
        // Sun body
        MakeSprite("Sun", circleSprite, new Color(1f, 0.85f, 0.2f),
            new Vector3(-8f, 6.5f, 4.5f), new Vector3(2.2f, 2.2f, 1), -4);
        // Sun center
        MakeSprite("SunCenter", circleSprite, new Color(1f, 0.95f, 0.6f),
            new Vector3(-8f, 6.5f, 4.4f), new Vector3(1.4f, 1.4f, 1), -3);
        // Sun rays (small stretched circles)
        for (int r = 0; r < 8; r++)
        {
            float angle = r * 45f * Mathf.Deg2Rad;
            float dist = 1.6f;
            MakeSprite("SunRay" + r, squareSprite, new Color(1f, 0.9f, 0.3f, 0.35f),
                new Vector3(-8f + Mathf.Cos(angle) * dist, 6.5f + Mathf.Sin(angle) * dist, 4.6f),
                new Vector3(0.15f, 0.8f, 1), -4)
                .transform.rotation = Quaternion.Euler(0, 0, r * 45f);
        }

        // Distant clouds
        MakeSprite("Cloud1", circleSprite, new Color(1f, 1f, 1f, 0.6f),
            new Vector3(-3f, 5.5f, 4.9f), new Vector3(3f, 0.8f, 1), -5);
        MakeSprite("Cloud2", circleSprite, new Color(1f, 1f, 1f, 0.5f),
            new Vector3(4f, 6f, 4.9f), new Vector3(2.5f, 0.6f, 1), -5);
        MakeSprite("Cloud3", circleSprite, new Color(1f, 1f, 1f, 0.4f),
            new Vector3(8f, 5f, 4.9f), new Vector3(2f, 0.5f, 1), -5);

        // ========================================
        // 3. DIANA (TARGET) — FLOATING ON BUOY
        // ========================================
        GameObject diana = new GameObject("Diana");
        diana.tag = "Target";
        diana.transform.position = new Vector3(6, 2.2f, 0);

        // Rings: outer to inner
        float[] sizes = { 3.5f, 2.8f, 2.1f, 1.4f, 0.7f, 0.3f };
        Color[] colors = {
            new Color(0.9f, 0.85f, 0.75f),   // beige border
            new Color(0.85f, 0.1f, 0.1f),     // red
            Color.white,                        // white
            new Color(0.85f, 0.1f, 0.1f),     // red
            Color.white,                        // white
            new Color(1f, 0.85f, 0f)           // yellow center
        };

        for (int i = 0; i < sizes.Length; i++)
        {
            var ring = MakeChildSprite(diana, "Ring" + i, circleSprite, colors[i],
                Vector3.zero, new Vector3(sizes[i], sizes[i], 1), i);
        }

        // Short mast connecting diana to buoy
        MakeChildSprite(diana, "Mast", squareSprite, new Color(0.55f, 0.35f, 0.15f),
            new Vector3(0, -2.0f, 0.1f), new Vector3(0.12f, 2.2f, 1), -1);

        // Flotation buoy/ring (orange life preserver style)
        MakeChildSprite(diana, "BuoyOuter", circleSprite, new Color(0.95f, 0.4f, 0.05f),
            new Vector3(0, -3.1f, 0.05f), new Vector3(1.4f, 0.7f, 1), -1);
        MakeChildSprite(diana, "BuoyInner", circleSprite, new Color(1f, 0.55f, 0.1f),
            new Vector3(0, -3.1f, 0.04f), new Vector3(1.0f, 0.5f, 1), 0);
        // White stripes on buoy
        MakeChildSprite(diana, "BuoyStripeL", squareSprite, Color.white,
            new Vector3(-0.28f, -3.1f, 0.03f), new Vector3(0.18f, 0.45f, 1), 1);
        MakeChildSprite(diana, "BuoyStripeR", squareSprite, Color.white,
            new Vector3(0.28f, -3.1f, 0.03f), new Vector3(0.18f, 0.45f, 1), 1);

        // Water platform (blue splash beneath buoy)
        MakeChildSprite(diana, "WaterSplash", circleSprite, new Color(0.2f, 0.5f, 0.8f, 0.5f),
            new Vector3(0, -3.4f, 0.1f), new Vector3(2.0f, 0.35f, 1), -2);
        // Foam around buoy
        MakeChildSprite(diana, "BuoyFoam", circleSprite, new Color(0.85f, 0.92f, 0.97f, 0.4f),
            new Vector3(0, -3.3f, 0.09f), new Vector3(1.8f, 0.25f, 1), -2);

        // Rigidbody2D (Kinematic) for trigger detection with moving diana
        var dianaRb = diana.AddComponent<Rigidbody2D>();
        dianaRb.bodyType = RigidbodyType2D.Kinematic;

        // CircleCollider2D trigger covering the full visual diana
        var col = diana.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 1.75f;  // covers outermost ring (3.5 scale * 0.5)
        col.offset = Vector2.zero;

        // Movement script
        var tm = diana.AddComponent<TargetMovement>();
        tm.speed = 3.2f;
        tm.leftLimit = 2f;
        tm.rightLimit = 9f;

        EditorUtility.SetDirty(diana);

        // ========================================
        // 4. BOAT / LANCHA MARINA (replaces archer)
        // ========================================
        GameObject boat = new GameObject("Boat");
        boat.transform.position = new Vector3(-7.5f, -0.3f, 0);

        // Hull bottom (dark)
        MakeChildSprite(boat, "HullBottom", squareSprite, new Color(0.2f, 0.12f, 0.08f),
            new Vector3(0, -0.35f, 0), new Vector3(3.0f, 0.5f, 1), 2);
        // Hull main (navy blue)
        MakeChildSprite(boat, "HullMain", squareSprite, new Color(0.15f, 0.25f, 0.5f),
            new Vector3(0, 0.0f, 0), new Vector3(3.2f, 0.55f, 1), 3);
        // Hull stripe (white waterline)
        MakeChildSprite(boat, "HullStripe", squareSprite, new Color(0.9f, 0.9f, 0.95f),
            new Vector3(0, -0.12f, -0.01f), new Vector3(3.1f, 0.08f, 1), 4);
        // Bow (front of boat) — angled piece
        MakeChildSprite(boat, "BowUpper", circleSprite, new Color(0.15f, 0.25f, 0.5f),
            new Vector3(1.55f, 0.05f, 0), new Vector3(0.5f, 0.5f, 1), 3);
        MakeChildSprite(boat, "BowLower", circleSprite, new Color(0.2f, 0.12f, 0.08f),
            new Vector3(1.55f, -0.3f, 0), new Vector3(0.5f, 0.4f, 1), 2);
        // Stern (back)
        MakeChildSprite(boat, "Stern", squareSprite, new Color(0.15f, 0.25f, 0.5f),
            new Vector3(-1.6f, 0.15f, 0), new Vector3(0.2f, 0.7f, 1), 3);

        // Deck (wooden)
        MakeChildSprite(boat, "Deck", squareSprite, new Color(0.6f, 0.42f, 0.2f),
            new Vector3(0, 0.3f, 0), new Vector3(2.8f, 0.12f, 1), 5);

        // Cabin/wheelhouse
        MakeChildSprite(boat, "CabinWall", squareSprite, new Color(0.85f, 0.85f, 0.88f),
            new Vector3(-0.8f, 0.75f, 0), new Vector3(0.9f, 0.7f, 1), 5);
        MakeChildSprite(boat, "CabinRoof", squareSprite, new Color(0.3f, 0.3f, 0.35f),
            new Vector3(-0.8f, 1.15f, 0), new Vector3(1.1f, 0.12f, 1), 6);
        // Cabin window
        MakeChildSprite(boat, "CabinWindow", squareSprite, new Color(0.5f, 0.8f, 0.95f),
            new Vector3(-0.8f, 0.8f, -0.01f), new Vector3(0.55f, 0.25f, 1), 6);

        // Flag mast
        MakeChildSprite(boat, "FlagMast", squareSprite, new Color(0.5f, 0.5f, 0.52f),
            new Vector3(-0.8f, 1.7f, 0), new Vector3(0.04f, 1.0f, 1), 5);
        // Flag
        MakeChildSprite(boat, "Flag", squareSprite, new Color(0.9f, 0.15f, 0.1f),
            new Vector3(-0.65f, 2.1f, 0), new Vector3(0.35f, 0.2f, 1), 6);

        // Railing posts
        for (int rp = 0; rp < 5; rp++)
        {
            float rx = -0.2f + rp * 0.4f;
            MakeChildSprite(boat, "RailPost" + rp, squareSprite, new Color(0.7f, 0.7f, 0.72f),
                new Vector3(rx, 0.5f, 0), new Vector3(0.03f, 0.35f, 1), 4);
        }
        // Railing bar
        MakeChildSprite(boat, "RailBar", squareSprite, new Color(0.7f, 0.7f, 0.72f),
            new Vector3(0.5f, 0.65f, 0), new Vector3(2.0f, 0.025f, 1), 5);

        // Sailor/archer on deck
        MakeChildSprite(boat, "Torso", squareSprite, new Color(0.9f, 0.9f, 0.95f),
            new Vector3(0.6f, 0.7f, 0), new Vector3(0.45f, 0.7f, 1), 7);
        MakeChildSprite(boat, "Head", circleSprite, new Color(0.95f, 0.78f, 0.6f),
            new Vector3(0.6f, 1.3f, 0), new Vector3(0.38f, 0.38f, 1), 8);
        // Sailor cap
        MakeChildSprite(boat, "Cap", circleSprite, new Color(0.1f, 0.15f, 0.35f),
            new Vector3(0.6f, 1.42f, 0), new Vector3(0.42f, 0.2f, 1), 9);
        MakeChildSprite(boat, "CapBrim", squareSprite, new Color(0.1f, 0.15f, 0.35f),
            new Vector3(0.6f, 1.35f, 0), new Vector3(0.5f, 0.05f, 1), 9);
        // Legs
        MakeChildSprite(boat, "LegL", squareSprite, new Color(0.15f, 0.2f, 0.4f),
            new Vector3(0.5f, 0.1f, 0), new Vector3(0.16f, 0.5f, 1), 6);
        MakeChildSprite(boat, "LegR", squareSprite, new Color(0.15f, 0.2f, 0.4f),
            new Vector3(0.7f, 0.1f, 0), new Vector3(0.16f, 0.5f, 1), 6);
        // Arm holding bow
        MakeChildSprite(boat, "ArmFront", squareSprite, new Color(0.95f, 0.78f, 0.6f),
            new Vector3(0.95f, 0.85f, 0), new Vector3(0.5f, 0.1f, 1), 10);
        // Bow
        MakeChildSprite(boat, "BowLimb", circleSprite, new Color(0.6f, 0.3f, 0.05f),
            new Vector3(1.2f, 0.85f, 0), new Vector3(0.12f, 0.9f, 1), 11);
        MakeChildSprite(boat, "BowString", squareSprite, new Color(0.9f, 0.88f, 0.8f),
            new Vector3(1.15f, 0.85f, 0), new Vector3(0.015f, 0.85f, 1), 12);
        // Arrow in hand
        MakeChildSprite(boat, "ArrowResting", squareSprite, new Color(0.5f, 0.28f, 0.08f),
            new Vector3(1.4f, 0.85f, 0), new Vector3(0.55f, 0.035f, 1), 13);
        MakeChildSprite(boat, "ArrowRestTip", circleSprite, new Color(0.75f, 0.75f, 0.78f),
            new Vector3(1.68f, 0.85f, 0), new Vector3(0.06f, 0.06f, 1), 14);
        MakeChildSprite(boat, "ArrowRestFletch", circleSprite, new Color(0.9f, 0.2f, 0.2f),
            new Vector3(1.14f, 0.85f, 0), new Vector3(0.05f, 0.1f, 1), 14);

        // Water splash around hull
        MakeChildSprite(boat, "WakeFoamL", circleSprite, new Color(0.85f, 0.92f, 0.97f, 0.45f),
            new Vector3(-1.2f, -0.5f, 0.1f), new Vector3(1.2f, 0.25f, 1), 1);
        MakeChildSprite(boat, "WakeFoamR", circleSprite, new Color(0.85f, 0.92f, 0.97f, 0.45f),
            new Vector3(1.2f, -0.4f, 0.1f), new Vector3(1.0f, 0.2f, 1), 1);

        // ========================================
        // 5. ARROW PREFAB
        // ========================================
        GameObject arrowObj = new GameObject("Arrow");

        var arrowShaft = MakeChildSprite(arrowObj, "Shaft", squareSprite, new Color(0.5f, 0.28f, 0.08f),
            Vector3.zero, new Vector3(0.6f, 0.04f, 1), 15);
        MakeChildSprite(arrowObj, "Tip", circleSprite, new Color(0.7f, 0.7f, 0.73f),
            new Vector3(0.32f, 0, 0), new Vector3(0.08f, 0.06f, 1), 16);
        MakeChildSprite(arrowObj, "Fletching", circleSprite, new Color(0.9f, 0.2f, 0.15f),
            new Vector3(-0.28f, 0, 0), new Vector3(0.06f, 0.1f, 1), 16);

        var arrowRb = arrowObj.AddComponent<Rigidbody2D>();
        arrowRb.gravityScale = 0.6f;
        arrowRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var arrowCol = arrowObj.AddComponent<CircleCollider2D>();
        arrowCol.isTrigger = true;
        arrowCol.radius = 0.15f;
        arrowCol.offset = new Vector2(0.45f, 0f);

        var ac = arrowObj.AddComponent<ArrowController>();
        ac.centerRadius = 0.5f;
        ac.middleRadius = 1.05f;
        ac.outerRadius = 1.75f;

        string prefabPath = "Assets/Prefabs/Arrow.prefab";
        PrefabUtility.SaveAsPrefabAsset(arrowObj, prefabPath);
        Object.DestroyImmediate(arrowObj);

        // ========================================
        // 6. SHOOT POINT
        // ========================================
        GameObject shootPoint = new GameObject("ShootPoint");
        shootPoint.transform.position = new Vector3(-5.8f, 0.6f, 0);

        var sc = shootPoint.AddComponent<ShootingController>();
        sc.arrowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        sc.shootPoint = shootPoint.transform;
        sc.target = diana.transform;
        sc.maxForce = 55f;
        sc.chargeSpeed = 20f;
        sc.minAngle = 5f;
        sc.maxAngle = 70f;
        EditorUtility.SetDirty(shootPoint);

        // ========================================
        // 7. GAME MANAGER
        // ========================================
        GameObject gmObj = new GameObject("GameManager");
        var gm = gmObj.AddComponent<GameManager>();

        // ========================================
        // 8. UI CANVAS — MODERN REDESIGN
        // ========================================
        GameObject canvas = new GameObject("Canvas");
        var c = canvas.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvas.AddComponent<GraphicRaycaster>();

        // ---- SCORE PANEL (top center) ----
        GameObject scorePanel = new GameObject("ScorePanel");
        scorePanel.transform.SetParent(canvas.transform, false);
        var spRect = scorePanel.AddComponent<RectTransform>();
        spRect.anchorMin = new Vector2(0.5f, 1);
        spRect.anchorMax = new Vector2(0.5f, 1);
        spRect.pivot = new Vector2(0.5f, 1);
        spRect.anchoredPosition = new Vector2(0, -10);
        spRect.sizeDelta = new Vector2(260, 90);
        var spImg = scorePanel.AddComponent<Image>();
        spImg.color = new Color(0.05f, 0.05f, 0.12f, 0.75f);

        // Score label "PUNTOS"
        var scoreLabelObj = MakeUIText(scorePanel, "ScoreLabel", "PUNTOS", 18,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
            new Vector2(0, -8), new Vector2(0, 22));
        var scoreLabelTMP = scoreLabelObj.GetComponent<TextMeshProUGUI>();
        scoreLabelTMP.alignment = TextAlignmentOptions.Center;
        scoreLabelTMP.color = new Color(0.55f, 0.75f, 0.95f);
        scoreLabelTMP.characterSpacing = 8;
        var scoreLabelRect = scoreLabelObj.GetComponent<RectTransform>();
        scoreLabelRect.anchorMin = new Vector2(0, 1);
        scoreLabelRect.anchorMax = new Vector2(1, 1);

        // Score number (big)
        var scoreObj = MakeUIText(scorePanel, "ScoreText", "0", 48,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            new Vector2(0, -6), Vector2.zero);
        var scoreTMP = scoreObj.GetComponent<TextMeshProUGUI>();
        scoreTMP.fontStyle = FontStyles.Bold;
        scoreTMP.alignment = TextAlignmentOptions.Center;
        scoreTMP.color = Color.white;
        var scoreRect = scoreObj.GetComponent<RectTransform>();
        scoreRect.anchorMin = Vector2.zero;
        scoreRect.anchorMax = Vector2.one;
        scoreRect.offsetMin = new Vector2(10, 5);
        scoreRect.offsetMax = new Vector2(-10, -28);

        // Score accent line
        GameObject scoreLine = new GameObject("ScoreLine");
        scoreLine.transform.SetParent(scorePanel.transform, false);
        var slRect = scoreLine.AddComponent<RectTransform>();
        slRect.anchorMin = new Vector2(0.2f, 0);
        slRect.anchorMax = new Vector2(0.8f, 0);
        slRect.pivot = new Vector2(0.5f, 0);
        slRect.anchoredPosition = new Vector2(0, 4);
        slRect.sizeDelta = new Vector2(0, 2);
        var slImg = scoreLine.AddComponent<Image>();
        slImg.color = new Color(0.3f, 0.6f, 1f, 0.6f);

        // ---- MESSAGE TEXT (center screen, large) ----
        var msgObj = MakeUIText(canvas, "MessageText", "", 52,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0, 80), new Vector2(700, 75));
        var msgTMP = msgObj.GetComponent<TextMeshProUGUI>();
        msgTMP.fontStyle = FontStyles.Bold;
        msgTMP.alignment = TextAlignmentOptions.Center;
        msgTMP.color = new Color(1f, 0.95f, 0.4f);
        msgTMP.characterSpacing = 3;
        msgTMP.enableAutoSizing = true;
        msgTMP.fontSizeMin = 28;
        msgTMP.fontSizeMax = 52;

        // ---- POWER HUD (bottom-right, vertical slim bar) ----
        GameObject powerHud = new GameObject("PowerHud");
        powerHud.transform.SetParent(canvas.transform, false);
        var phRect = powerHud.AddComponent<RectTransform>();
        phRect.anchorMin = new Vector2(1, 0);
        phRect.anchorMax = new Vector2(1, 0);
        phRect.pivot = new Vector2(1, 0);
        phRect.anchoredPosition = new Vector2(-30, 30);
        phRect.sizeDelta = new Vector2(50, 320);

        // Power bar track (dark bg)
        GameObject barTrack = new GameObject("PowerBarBG");
        barTrack.transform.SetParent(powerHud.transform, false);
        var btRect = barTrack.AddComponent<RectTransform>();
        btRect.anchorMin = Vector2.zero;
        btRect.anchorMax = Vector2.one;
        btRect.offsetMin = Vector2.zero;
        btRect.offsetMax = Vector2.zero;
        var bgImage = barTrack.AddComponent<Image>();
        bgImage.color = new Color(0.08f, 0.08f, 0.15f, 0.8f);

        // Power bar fill (vertical, bottom to top)
        GameObject barFill = new GameObject("PowerBarFill");
        barFill.transform.SetParent(barTrack.transform, false);
        var fillRect = barFill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(4, 4);
        fillRect.offsetMax = new Vector2(-4, -4);
        var fillImg = barFill.AddComponent<Image>();
        fillImg.color = new Color(0.1f, 0.9f, 0.4f, 1f);
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Vertical;
        fillImg.fillOrigin = 0; // bottom
        fillImg.fillAmount = 0f;

        // Power bar glow edge
        GameObject barGlow = new GameObject("PowerBarGlow");
        barGlow.transform.SetParent(barTrack.transform, false);
        var glowRect = barGlow.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.offsetMin = new Vector2(-2, -2);
        glowRect.offsetMax = new Vector2(2, 2);
        glowRect.SetAsFirstSibling();
        var glowImg = barGlow.AddComponent<Image>();
        glowImg.color = new Color(0.2f, 0.5f, 1f, 0.25f);

        // Percent text (above bar)
        var pctObj = MakeUIText(powerHud, "PowerPercentText", "0%", 22,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 0),
            new Vector2(0, 6), new Vector2(0, 28));
        var pctTMP = pctObj.GetComponent<TextMeshProUGUI>();
        pctTMP.alignment = TextAlignmentOptions.Center;
        pctTMP.fontStyle = FontStyles.Bold;
        pctTMP.color = new Color(0.85f, 0.9f, 1f);
        var pctRect = pctObj.GetComponent<RectTransform>();
        pctRect.anchorMin = new Vector2(0, 1);
        pctRect.anchorMax = new Vector2(1, 1);

        // "FZA" label (below bar)
        var fzaObj = MakeUIText(powerHud, "ForceLabel", "FZA", 14,
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 1),
            new Vector2(0, -4), new Vector2(0, 18));
        var fzaTMP = fzaObj.GetComponent<TextMeshProUGUI>();
        fzaTMP.alignment = TextAlignmentOptions.Center;
        fzaTMP.color = new Color(0.5f, 0.6f, 0.75f);
        fzaTMP.characterSpacing = 4;
        var fzaRect = fzaObj.GetComponent<RectTransform>();
        fzaRect.anchorMin = new Vector2(0, 0);
        fzaRect.anchorMax = new Vector2(1, 0);

        // ---- ANGLE DISPLAY (bottom-right, next to power bar) ----
        GameObject anglePanel = new GameObject("AnglePanel");
        anglePanel.transform.SetParent(canvas.transform, false);
        var apRect = anglePanel.AddComponent<RectTransform>();
        apRect.anchorMin = new Vector2(1, 0);
        apRect.anchorMax = new Vector2(1, 0);
        apRect.pivot = new Vector2(1, 0);
        apRect.anchoredPosition = new Vector2(-95, 140);
        apRect.sizeDelta = new Vector2(80, 70);
        var apImg = anglePanel.AddComponent<Image>();
        apImg.color = new Color(0.05f, 0.05f, 0.12f, 0.65f);

        var angleLabelObj = MakeUIText(anglePanel, "AngleLabel", "ANG", 12,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
            new Vector2(0, -4), new Vector2(0, 16));
        var alTMP = angleLabelObj.GetComponent<TextMeshProUGUI>();
        alTMP.alignment = TextAlignmentOptions.Center;
        alTMP.color = new Color(0.5f, 0.6f, 0.75f);
        alTMP.characterSpacing = 4;
        var alRect = angleLabelObj.GetComponent<RectTransform>();
        alRect.anchorMin = new Vector2(0, 1);
        alRect.anchorMax = new Vector2(1, 1);

        var angleObj = MakeUIText(anglePanel, "AngleText", "25\u00B0", 30,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            new Vector2(0, -4), Vector2.zero);
        var angleTMP = angleObj.GetComponent<TextMeshProUGUI>();
        angleTMP.alignment = TextAlignmentOptions.Center;
        angleTMP.fontStyle = FontStyles.Bold;
        angleTMP.color = new Color(1f, 0.85f, 0.35f);
        var angRect = angleObj.GetComponent<RectTransform>();
        angRect.anchorMin = Vector2.zero;
        angRect.anchorMax = Vector2.one;
        angRect.offsetMin = new Vector2(4, 4);
        angRect.offsetMax = new Vector2(-4, -20);

        // ---- INSTRUCTIONS (bottom-left, subtle) ----
        var instrObj = MakeUIText(canvas, "InstructionsText",
            "MOUSE \u2192 Apuntar    ESPACIO \u2192 Cargar y Disparar", 16,
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(20, 20), new Vector2(520, 28));
        var instrTMP = instrObj.GetComponent<TextMeshProUGUI>();
        instrTMP.alignment = TextAlignmentOptions.BottomLeft;
        instrTMP.color = new Color(0.7f, 0.75f, 0.85f, 0.6f);
        instrTMP.characterSpacing = 1;

        // ========================================
        // 9. WIRE ALL REFERENCES
        // ========================================
        sc.powerBarFill = fillImg;
        sc.powerPercentText = pctTMP;
        sc.powerBarBG = bgImage;
        sc.angleText = angleTMP;
        gm.scoreText = scoreTMP;
        gm.messageText = msgTMP;

        EditorUtility.SetDirty(shootPoint);
        EditorUtility.SetDirty(gmObj);
        EditorUtility.SetDirty(canvas);

        // ========================================
        // SAVE
        // ========================================
        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        Debug.Log("FULL GAME BUILT SUCCESSFULLY! Diana Marina en Movimiento is ready.");
    }

    static GameObject MakeSprite(string name, Sprite sprite, Color color,
        Vector3 pos, Vector3 scale, int sortOrder)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortOrder;
        return obj;
    }

    static GameObject MakeChildSprite(GameObject parent, string name, Sprite sprite, Color color,
        Vector3 localPos, Vector3 localScale, int sortOrder)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = localScale;
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortOrder;
        return obj;
    }

    static GameObject MakeUIText(GameObject parent, string name, string text, float fontSize,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPos, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent.transform, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;
        var tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        return obj;
    }
}
