using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace ChaseGame.Match
{
    /// <summary>
    /// End-of-match UI:
    /// Stage 1 (~1.7s, unscaled time): animated ROUND OVER! diagonal banner (dark strip + side bars + title).
    /// Stage 2: Result card (BẠN THẮNG / BẠN THUA) with Chơi lại & Về Menu buttons.
    /// </summary>
    public sealed class MatchEndView : MonoBehaviour
    {
        [Header("Root Overlay")]
        [SerializeField] private GameObject panel;
        [SerializeField] private Image backdropScrim;

        [Header("Stage 1: Round Over Banner")]
        [SerializeField] private GameObject roundOverGroup;
        [SerializeField] private RectTransform bannerStrip;
        [SerializeField] private RectTransform leftBars;
        [SerializeField] private RectTransform rightBars;
        [SerializeField] private RectTransform roundOverTitle;
        [SerializeField] private float roundOverHoldSeconds = 1.75f;

        [Header("Stage 2: Result Card")]
        [SerializeField] private GameObject resultCard;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private TMP_Text resultSubText;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Color winColor = new Color(0.22f, 0.90f, 0.45f);
        [SerializeField] private Color loseColor = new Color(1f, 0.35f, 0.32f);

        public event Action ReplayClicked;
        public event Action MenuClicked;

        private Sequence activeSequence;
        private Vector2 leftBarsRestPos;
        private Vector2 rightBarsRestPos;
        private bool cachedRestPositions;

        private void Awake()
        {
            if (replayButton != null) replayButton.onClick.AddListener(() => ReplayClicked?.Invoke());
            if (quitButton != null) quitButton.onClick.AddListener(() => MenuClicked?.Invoke());
            CacheRestPositions();
            Hide();
        }

        private void OnDestroy()
        {
            KillSequence();
        }

        private void CacheRestPositions()
        {
            if (cachedRestPositions) return;
            cachedRestPositions = true;
            if (leftBars != null) leftBarsRestPos = leftBars.anchoredPosition;
            if (rightBars != null) rightBarsRestPos = rightBars.anchoredPosition;
        }

        public void Show(PlayerOutcome outcome)
        {
            CacheRestPositions();
            KillSequence();

            if (resultText != null)
            {
                bool won = outcome == PlayerOutcome.Win;
                resultText.text = won ? "BẠN THẮNG!" : "BẠN THUA!";
                resultText.color = won ? winColor : loseColor;
            }

            if (resultSubText != null)
            {
                resultSubText.text = outcome == PlayerOutcome.Win
                    ? "Xuất sắc! Sẵn sàng cho trận tiếp theo?"
                    : "Thử lại nhé! Bạn có thể làm tốt hơn.";
            }

            if (panel != null) panel.SetActive(true);

            // If no round-over banner is wired, show the result card immediately.
            if (roundOverGroup == null)
            {
                ShowResultCardImmediate();
                return;
            }

            if (resultCard != null) resultCard.SetActive(false);
            roundOverGroup.SetActive(true);

            if (backdropScrim != null)
            {
                var c = backdropScrim.color;
                backdropScrim.color = new Color(c.r, c.g, c.b, 0f);
            }

            if (bannerStrip != null) bannerStrip.localScale = new Vector3(1.1f, 0f, 1f);
            if (leftBars != null) leftBars.anchoredPosition = leftBarsRestPos + new Vector2(-500f, 0f);
            if (rightBars != null) rightBars.anchoredPosition = rightBarsRestPos + new Vector2(500f, 0f);
            if (roundOverTitle != null) roundOverTitle.localScale = Vector3.zero;

            activeSequence = DOTween.Sequence().SetUpdate(true);

            if (backdropScrim != null)
            {
                activeSequence.Insert(0f, backdropScrim.DOFade(0.55f, 0.25f));
            }

            if (bannerStrip != null)
            {
                activeSequence.Insert(0.05f, bannerStrip.DOScale(Vector3.one, 0.30f).SetEase(Ease.OutBack));
            }

            if (leftBars != null)
            {
                activeSequence.Insert(0.15f, leftBars.DOAnchorPos(leftBarsRestPos, 0.32f).SetEase(Ease.OutCubic));
            }

            if (rightBars != null)
            {
                activeSequence.Insert(0.15f, rightBars.DOAnchorPos(rightBarsRestPos, 0.32f).SetEase(Ease.OutCubic));
            }

            if (roundOverTitle != null)
            {
                activeSequence.Insert(0.22f, roundOverTitle.DOScale(Vector3.one, 0.38f).SetEase(Ease.OutBack));
            }

            float holdTime = Mathf.Max(0.5f, roundOverHoldSeconds);
            activeSequence.AppendInterval(holdTime);
            activeSequence.AppendCallback(TransitionToResultCard);
        }

        private void TransitionToResultCard()
        {
            if (roundOverGroup != null) roundOverGroup.SetActive(false);
            ShowResultCardImmediate();
        }

        private void ShowResultCardImmediate()
        {
            if (backdropScrim != null)
            {
                var c = backdropScrim.color;
                backdropScrim.color = new Color(c.r, c.g, c.b, 0.65f);
            }

            if (resultCard != null)
            {
                resultCard.SetActive(true);
                Transform t = resultCard.transform;
                t.DOKill();
                t.localScale = Vector3.one * 0.85f;
                t.DOScale(Vector3.one, 0.32f).SetEase(Ease.OutBack).SetUpdate(true);
            }
        }

        public void Hide()
        {
            KillSequence();
            if (roundOverGroup != null) roundOverGroup.SetActive(false);
            if (resultCard != null) resultCard.SetActive(false);
            if (panel != null) panel.SetActive(false);
        }

        private void KillSequence()
        {
            if (activeSequence != null)
            {
                activeSequence.Kill();
                activeSequence = null;
            }

            if (resultCard != null) resultCard.transform.DOKill();
        }
    }
}
