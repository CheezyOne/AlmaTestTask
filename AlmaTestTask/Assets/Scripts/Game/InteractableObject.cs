using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [SerializeField] private float longPressDuration = 1f;
    [SerializeField] private float maxCursorMovement = 50f;

    public float LongPressDuration => longPressDuration;
    public float MaxCursorMovement => maxCursorMovement;

    public virtual void OnLongPress(Vector3 pressPosition)
    {

    }

    public virtual void OnShortPress(Vector3 pressPosition)
    {

    }
}