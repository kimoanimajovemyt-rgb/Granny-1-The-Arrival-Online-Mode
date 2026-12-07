using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Builds a tiny original test environment at runtime.
/// Add this component to an empty GameObject in a Unity scene and press Play.
/// This is a greybox prototype, not the final Granny: The Arrival map.
/// </summary>
public sealed class PrototypeSceneBuilder : MonoBehaviour
{
    [Header("Environment")]
    [SerializeField] private Vector3 roomSize = new Vector3(12f, 3.2f, 12f);
    [SerializeField] private float wallThickness = 0.25f;
    [SerializeField] private bool buildOnStart = true;

    private Material floorMaterial;
    private Material wallMaterial;
    private Material trimMaterial;

    private void Start()
    {
        if (buildOnStart) Build();
    }

    [ContextMenu("Build Prototype")]
    public void Build()
    {
        floorMaterial = MakeMaterial(new Color(0.19f, 0.18f, 0.17f));
        wallMaterial = MakeMaterial(new Color(0.29f, 0.28f, 0.26f));
        trimMaterial = MakeMaterial(new Color(0.10f, 0.10f, 0.11f));

        CreateBlock("Floor", new Vector3(0f, -0.15f, 0f),
            new Vector3(roomSize.x, 0.3f, roomSize.z), floorMaterial);

        float halfX = roomSize.x * 0.5f;
        float halfZ = roomSize.z * 0.5f;
        float wallHeight = roomSize.y;

        CreateBlock("Back Wall", new Vector3(0f, wallHeight * 0.5f, halfZ),
            new Vector3(roomSize.x, wallHeight, wallThickness), wallMaterial);
        CreateBlock("Left Wall", new Vector3(-halfX, wallHeight * 0.5f, 0f),
            new Vector3(wallThickness, wallHeight, roomSize.z), wallMaterial);
        CreateBlock("Right Wall", new Vector3(halfX, wallHeight * 0.5f, 0f),
            new Vector3(wallThickness, wallHeight, roomSize.z), wallMaterial);

        // Front wall is split to leave a doorway in the middle.
        float sideWidth = (roomSize.x - 1.8f) * 0.5f;
        CreateBlock("Front Wall Left", new Vector3(-(0.9f + sideWidth * 0.5f), wallHeight * 0.5f, -halfZ),
            new Vector3(sideWidth, wallHeight, wallThickness), wallMaterial);
        CreateBlock("Front Wall Right", new Vector3(0.9f + sideWidth * 0.5f, wallHeight * 0.5f, -halfZ),
            new Vector3(sideWidth, wallHeight, wallThickness), wallMaterial);
        CreateBlock("Door Header", new Vector3(0f, wallHeight - 0.35f, -halfZ),
            new Vector3(1.8f, 0.7f, wallThickness), wallMaterial);

        // Simple furniture silhouettes for scale and navigation tests.
        CreateBlock("Old Table", new Vector3(-2.4f, 0.85f, 1.2f),
            new Vector3(2.2f, 0.18f, 1.2f), trimMaterial);
        CreateBlock("Cabinet", new Vector3(3.7f, 1.1f, 2.8f),
            new Vector3(1.2f, 2.2f, 0.8f), trimMaterial);
        CreateBlock("Storage Crate", new Vector3(2.6f, 0.45f, -2.2f),
            new Vector3(0.9f, 0.9f, 0.9f), trimMaterial);

        CreateLighting();
        CreatePlayerAndHud();
    }

    private void CreateLighting()
    {
        GameObject lightObject = new GameObject("Prototype Light");
        Light point = lightObject.AddComponent<Light>();
        point.type = LightType.Point;
        point.range = 18f;
        point.intensity = 1.1f;
        point.color = new Color(0.78f, 0.82f, 1f);
        lightObject.transform.position = new Vector3(0f, roomSize.y - 0.35f, 0f);

        RenderSettings.ambientLight = new Color(0.16f, 0.17f, 0.20f);
    }

    private void CreatePlayerAndHud()
    {
        GameObject player = new GameObject("Prototype Player");
        player.transform.position = new Vector3(0f, 0.15f, -3.7f);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.7f;
        controller.radius = 0.32f;
        controller.center = new Vector3(0f, 0.85f, 0f);

        GameObject pivot = new GameObject("Camera Pivot");
        pivot.transform.SetParent(player.transform, false);
        pivot.transform.localPosition = new Vector3(0f, 1.55f, 0f);
        Camera camera = pivot.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.fieldOfView = 75f;
        pivot.AddComponent<AudioListener>();

        MobilePlayerMotor motor = player.AddComponent<MobilePlayerMotor>();
        motor.SetCameraTransform(pivot.transform);

        CreateHud(motor, pivot.transform);
    }

    private void CreateHud(MobilePlayerMotor motor, Transform cameraPivot)
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObject = new GameObject("Mobile HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasObject.AddComponent<GraphicRaycaster>();

        MobileJoystick joystick = CreateJoystick(canvas.transform);
        motor.SetJoystick(joystick);

        GameObject lookArea = CreatePanel("Look Area", canvas.transform,
            new Vector2(0.42f, 0.12f), new Vector2(0.98f, 0.88f),
            new Color(1f, 1f, 1f, 0.015f));
        lookArea.AddComponent<TouchLook>().SetCameraPivot(cameraPivot);

        Button runButton = CreateButton(canvas.transform, "CORRER",
            new Vector2(0.82f, 0.06f), new Vector2(0.97f, 0.20f));
        EventTrigger trigger = runButton.gameObject.AddComponent<EventTrigger>();
        AddPointerEvent(trigger, EventTriggerType.PointerDown, () => motor.SetRunHeld(true));
        AddPointerEvent(trigger, EventTriggerType.PointerUp, () => motor.SetRunHeld(false));
    }

    private MobileJoystick CreateJoystick(Transform parent)
    {
        GameObject baseObject = CreatePanel("Joystick Base", parent,
            new Vector2(0.04f, 0.06f), new Vector2(0.25f, 0.36f),
            new Color(0.08f, 0.08f, 0.08f, 0.45f));
        Image baseImage = baseObject.GetComponent<Image>();
        baseImage.raycastTarget = true;

        GameObject handle = CreatePanel("Joystick Handle", baseObject.transform,
            new Vector2(0.28f, 0.28f), new Vector2(0.72f, 0.72f),
            new Color(0.75f, 0.75f, 0.75f, 0.65f));

        MobileJoystick joystick = baseObject.AddComponent<MobileJoystick>();
        joystick.SetParts(baseObject.GetComponent<RectTransform>(), handle.GetComponent<RectTransform>());
        return joystick;
    }

    private GameObject CreatePanel(string objectName, Transform parent, Vector2 anchorMin,
        Vector2 anchorMax, Color color)
    {
        GameObject panel = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = color;
        return panel;
    }

    private Button CreateButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject buttonObject = CreatePanel(label + " Button", parent, anchorMin, anchorMax,
            new Color(0.12f, 0.12f, 0.14f, 0.75f));
        Button button = buttonObject.AddComponent<Button>();
        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.resizeTextForBestFit = true;
        return button;
    }

    private void AddPointerEvent(EventTrigger trigger, EventTriggerType eventType, UnityEngine.Events.UnityAction action)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = eventType };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private void CreateBlock(string objectName, Vector3 position, Vector3 scale, Material material)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = objectName;
        block.transform.position = position;
        block.transform.localScale = scale;
        block.GetComponent<Renderer>().sharedMaterial = material;
    }

    private Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }
}
