using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class WardrobeController : MonoBehaviour
{
    [SerializeField] private SpriteStateController spriteStateController;
    [SerializeField] private GameObject closedInteractionObject;
    [SerializeField] private GameObject openInteractionObject;
    [SerializeField] private int closedSortingOrder = 2;
    [SerializeField] private int openSortingOrder = 4;

    public bool IsOpen { get; private set; }

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        if (spriteStateController == null)
        {
            spriteStateController = GetComponentInChildren<SpriteStateController>();
        }
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        RefreshVisualState();
    }

    public void SetOpen(bool open)
    {
        IsOpen = open;

        if (spriteStateController != null)
        {
            spriteStateController.SetState(open ? 1 : 0);
        }

        if (closedInteractionObject != null)
        {
            closedInteractionObject.SetActive(!open);
        }

        if (openInteractionObject != null)
        {
            openInteractionObject.SetActive(open);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = open ? openSortingOrder : closedSortingOrder;
        }
    }

    public void Toggle()
    {
        SetOpen(!IsOpen);
    }

    private void RefreshVisualState()
    {
        SetOpen(IsOpen);
    }
}
