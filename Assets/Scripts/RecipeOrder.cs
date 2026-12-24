using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Recipe mode: the order card at the top. The veggies have to be sliced in this order, then the dish is ready.
public class RecipeOrder : MonoBehaviour
{
    [SerializeField] private RecipeSlot[] slots;
    [SerializeField] private Image dishImage;
    [SerializeField] private Sprite[] dishes;
    [SerializeField] private string[] dishNames;

    private readonly List<Veggie> order = new List<Veggie>();
    private RectTransform rectTransform;
    private float shownY;
    private int nextIndex;
    private int dishIndex;

    public Veggie NextVeggie => order[nextIndex];
    public IReadOnlyList<Veggie> Order => order;
    public string DishName => dishNames[dishIndex];

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
        shownY = rectTransform.anchoredPosition.y;
    }

    // Picks random veggies for a new order and drops the card in from above
    public void NewOrder(Veggie[] veggies, int length)
    {
        gameObject.SetActive(true);
        order.Clear();
        nextIndex = 0;
        while (order.Count < length)
        {
            Veggie veggie = veggies[Random.Range(0, veggies.Length)];
            if (!order.Contains(veggie)) order.Add(veggie);
        }
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < length) slots[i].Show(order[i].Icon);
            else slots[i].Hide();
        }
        slots[0].SetNext();

        rectTransform.DOKill();
        rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, shownY + 320f);
        rectTransform.DOAnchorPosY(shownY, 0.5f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    // True when the sliced veggie is the next one on the card
    public bool TrySlice(Veggie veggie)
    {
        if (veggie.Icon != NextVeggie.Icon)
        {
            rectTransform.DOKill();
            rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, shownY);
            rectTransform.DOShakeAnchorPos(0.35f, new Vector2(30f, 0f), 25).SetLink(gameObject);
            return false;
        }
        slots[nextIndex].SetDone();
        nextIndex++;
        if (nextIndex < order.Count) slots[nextIndex].SetNext();
        return true;
    }

    public bool IsComplete => nextIndex >= order.Count;

    // The finished dish pops up in the middle of the screen
    public void ServeDish()
    {
        dishIndex = Random.Range(0, dishes.Length);
        dishImage.gameObject.SetActive(true);
        dishImage.sprite = dishes[dishIndex];
        dishImage.color = Color.white;
        dishImage.DOKill();
        dishImage.transform.DOKill();
        dishImage.transform.localScale = Vector3.zero;
        dishImage.transform.DOScale(1f, 0.45f).SetEase(Ease.OutBack).SetLink(dishImage.gameObject);
        dishImage.DOFade(0f, 0.35f).SetDelay(1.1f).SetLink(dishImage.gameObject)
            .OnComplete(() => dishImage.gameObject.SetActive(false));
    }
}
