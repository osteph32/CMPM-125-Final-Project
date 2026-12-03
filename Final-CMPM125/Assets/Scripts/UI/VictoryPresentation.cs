using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// A quiet finish for the victory screen: the panel fades in once as a whole
// while a few pieces of confetti drift down. No stage, no camera move, no
// pulsing lights; the scene holds still so the result reads.
public class VictoryPresentation : MonoBehaviour
{
    [Header("Reveal")]
    [SerializeField] private float revealDuration = 0.8f;

    [Header("Confetti")]
    [SerializeField] private int confettiCount = 18;
    [SerializeField] private float confettiMinSpeed = 20f;
    [SerializeField] private float confettiMaxSpeed = 46f;

    private class Piece
    {
        public RectTransform rect;
        public Image image;
        public float x;
        public float y;
        public float fall;
        public float sway;
        public float swaySpeed;
        public float phase;
        public float spin;
        public float angle;
        public float scale;
        public float flip;
    }

    private CanvasGroup panelGroup;
    private float revealClock;

    private RectTransform confettiRoot;
    private readonly List<Piece> confetti = new List<Piece>();
    private static readonly Color[] ConfettiColors =
    {
        new Color(1f, 0.78f, 0.26f),
        new Color(1f, 0.87f, 0.5f),
        new Color(0.4f, 0.88f, 0.95f),
        new Color(0.3f, 0.72f, 0.7f),
        new Color(0.92f, 0.95f, 1f)
    };

    void Start()
    {
        BuildPanelFade();
        BuildConfetti();
    }

    private void BuildPanelFade()
    {
        GameObject panel = GameObject.Find("VictoryPanel");
        if (panel == null)
            return;

        panelGroup = panel.GetComponent<CanvasGroup>();
        if (panelGroup == null)
            panelGroup = panel.AddComponent<CanvasGroup>();

        panelGroup.alpha = 0f;
        revealClock = 0f;
    }

    private void BuildConfetti()
    {
        GameObject rootGo = GameObject.Find("Confetti");
        if (rootGo == null)
            return;

        confettiRoot = rootGo.GetComponent<RectTransform>();
        if (confettiRoot == null)
            return;

        Transform template = confettiRoot.Find("ConfettiTemplate");
        if (template == null)
            return;

        template.gameObject.SetActive(false);

        for (int i = 0; i < confettiCount; i++)
        {
            Transform clone;
            if (i == 0)
            {
                clone = template;
            }
            else
            {
                GameObject copy = Object.Instantiate(template.gameObject, confettiRoot);
                copy.name = "Confetti" + i;
                clone = copy.transform;
            }

            clone.gameObject.SetActive(true);
            Piece piece = new Piece();
            piece.rect = clone as RectTransform;
            piece.image = clone.GetComponent<Image>();
            piece.rect.localScale = Vector3.one;
            Spawn(piece, true);
            confetti.Add(piece);
        }
    }

    private void Spawn(Piece piece, bool anywhere)
    {
        Rect bounds = confettiRoot.rect;
        float halfWidth = bounds.width * 0.5f;
        float halfHeight = bounds.height * 0.5f;

        piece.x = Random.Range(-halfWidth, halfWidth);
        piece.y = anywhere ? Random.Range(-halfHeight, halfHeight) : halfHeight + Random.Range(20f, 120f);
        piece.fall = Random.Range(confettiMinSpeed, confettiMaxSpeed);
        piece.sway = Random.Range(5f, 16f);
        piece.swaySpeed = Random.Range(0.25f, 0.7f);
        piece.phase = Random.Range(0f, 6.28f);
        piece.spin = Random.Range(-45f, 45f);
        piece.angle = Random.Range(0f, 360f);
        piece.scale = Random.Range(0.4f, 0.72f);
        piece.flip = Random.Range(0.5f, 1.1f);

        Color color = ConfettiColors[Random.Range(0, ConfettiColors.Length)];
        color.a = Random.Range(0.45f, 0.72f);
        piece.image.color = color;
    }

    void Update()
    {
        // A big first-frame hitch (scene load, shader warmup) would otherwise
        // skip the fade entirely, so step the presentation at a sane maximum.
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        UpdateReveal(dt);
        UpdateConfetti(dt);
    }

    private void UpdateReveal(float dt)
    {
        if (panelGroup == null)
            return;

        revealClock += dt;
        float t = Mathf.Clamp01(revealClock / revealDuration);
        panelGroup.alpha = 1f - Mathf.Pow(1f - t, 2f);
    }

    private void UpdateConfetti(float dt)
    {
        if (confettiRoot == null || confetti.Count == 0)
            return;

        float halfHeight = confettiRoot.rect.height * 0.5f;
        float time = Time.unscaledTime;

        for (int i = 0; i < confetti.Count; i++)
        {
            Piece piece = confetti[i];
            piece.y -= piece.fall * dt;

            if (piece.y < -halfHeight - 30f)
                Spawn(piece, false);

            float sway = Mathf.Sin(time * piece.swaySpeed + piece.phase) * piece.sway;
            piece.angle += piece.spin * dt;

            if (piece.rect != null)
            {
                piece.rect.anchoredPosition = new Vector2(piece.x + sway, piece.y);
                piece.rect.localRotation = Quaternion.Euler(0f, 0f, piece.angle);

                float tumble = Mathf.Max(0.35f, Mathf.Abs(Mathf.Cos((piece.angle + piece.phase * 40f) * Mathf.Deg2Rad * piece.flip)));
                piece.rect.localScale = new Vector3(piece.scale * tumble, piece.scale, 1f);
            }
        }
    }
}
