using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

namespace CetaceanVR.UI
{
    public class AnimalInfoPanel3D : MonoBehaviour
    {
        [Header("References")]
        public Transform viewer;

        [Header("Content")]
        public string animalName = "CACHALOTE";

        [TextArea(4, 10)]
        public string animalInfo =
            "El cachalote es el mayor odontoceto del planeta.\n\n" +
            "Puede bucear a gran profundidad para alimentarse de calamares.\n\n" +
            "Usa clicks para ecolocalización y codas para comunicación social.";

        [Header("Placement")]
        public float distanceFromViewer = 2.2f;
        public float heightOffset = 0.05f;

        [Header("Behaviour")]
        public bool showOnStart = true;
        public float autoHideAfterSeconds = 12f;

        GameObject panelRoot;
        TextMeshProUGUI titleText;
        TextMeshProUGUI bodyText;

        bool visible;
        float hideTime;
        bool previousLeftPrimaryButtonState;

        void Awake()
        {
            BuildPanel();
        }

        void Start()
        {
            SetVisible(showOnStart);
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
                Toggle();

            if (QuestTogglePressed())
                Toggle();

            if (!visible)
                return;

            FaceViewer();

            if (autoHideAfterSeconds > 0f && Time.time >= hideTime)
                SetVisible(false);
        }

        public void Toggle()
        {
            SetVisible(!visible);
        }

        public void SetVisible(bool value)
        {
            visible = value;

            if (panelRoot != null)
                panelRoot.SetActive(visible);

            if (visible)
            {
                UpdateText();
                PlaceInFrontOfViewer();
                FaceViewer();
                hideTime = Time.time + autoHideAfterSeconds;
            }
        }

        bool QuestTogglePressed()
        {
            UnityEngine.XR.InputDevice leftHand =
                UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.LeftHand);

            if (!leftHand.isValid)
                return false;

            bool pressed;

            if (!leftHand.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out pressed))
                return false;

            bool pressedThisFrame = pressed && !previousLeftPrimaryButtonState;
            previousLeftPrimaryButtonState = pressed;

            return pressedThisFrame;
        }

        void BuildPanel()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            panelRoot = new GameObject("RuntimeWorldSpaceCanvas");
            panelRoot.transform.SetParent(transform, false);

            Canvas canvas = panelRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = panelRoot.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 20f;

            panelRoot.AddComponent<GraphicRaycaster>();

            RectTransform canvasRect = panelRoot.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(900f, 520f);
            canvasRect.localScale = Vector3.one * 0.0022f;
            canvasRect.localPosition = Vector3.zero;
            canvasRect.localRotation = Quaternion.identity;

            Image background = CreateImage(
                "Background",
                panelRoot.transform,
                new Color(0.02f, 0.12f, 0.20f, 0.78f)
            );

            RectTransform bgRect = background.rectTransform;
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            titleText = CreateText(
                "Title",
                panelRoot.transform,
                animalName,
                56,
                FontStyles.Bold,
                TextAlignmentOptions.Center,
                new Vector2(0f, 175f),
                new Vector2(820f, 95f)
            );

            bodyText = CreateText(
                "Body",
                panelRoot.transform,
                animalInfo,
                34,
                FontStyles.Normal,
                TextAlignmentOptions.Center,
                new Vector2(0f, -65f),
                new Vector2(760f, 310f)
            );

            UpdateText();
        }

        Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            Image img = go.AddComponent<Image>();
            img.color = color;

            return img;
        }

        TextMeshProUGUI CreateText(
            string name,
            Transform parent,
            string text,
            int fontSize,
            FontStyles style,
            TextAlignmentOptions alignment,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = alignment;
            tmp.color = new Color(0.90f, 0.98f, 1f, 1f);
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Truncate;

            RectTransform rect = tmp.rectTransform;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            return tmp;
        }

        void UpdateText()
        {
            if (titleText != null)
                titleText.text = animalName;

            if (bodyText != null)
                bodyText.text = animalInfo;
        }

        void PlaceInFrontOfViewer()
        {
            if (viewer == null)
                return;

            Vector3 forward = viewer.forward;
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.001f)
                forward = viewer.forward;

            forward.Normalize();

            transform.position =
                viewer.position +
                forward * distanceFromViewer +
                Vector3.up * heightOffset;
        }

        void FaceViewer()
        {
            if (viewer == null)
                return;

            Vector3 direction = transform.position - viewer.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
    }
}