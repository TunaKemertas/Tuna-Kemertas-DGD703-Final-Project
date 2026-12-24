using DG.Tweening;
using TMPro;
using UnityEngine;

// Mode select: three cards (60 Seconds, Endless, Recipe), each with its own best score.
public class ModeSelectPanel : PopupPanel
{
    [SerializeField] private MainMenuController menu;
    [SerializeField] private RectTransform[] cards;
    [SerializeField] private TMP_Text[] bestTexts;

    public override void Open()
    {
        base.Open();
        for (int i = 0; i < cards.Length; i++)
        {
            bestTexts[i].text = "Best: " + GameSession.GetBest((GameMode)i);
            // The cards pop in one after the other
            cards[i].DOKill();
            cards[i].localScale = Vector3.zero;
            cards[i].DOScale(1f, 0.35f).SetDelay(0.12f + i * 0.08f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        }
    }

    // Wired to the cards in the Inspector
    public void PlayTimed() { menu.StartGame(GameMode.Timed); }
    public void PlayEndless() { menu.StartGame(GameMode.Endless); }
    public void PlayRecipe() { menu.StartGame(GameMode.Recipe); }
}
