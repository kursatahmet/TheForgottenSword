using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private float lookAheadX = 3f;
    [SerializeField] private float smoothSpeed = 3f;

    void Update()
    {
        float targetX = playerSprite.flipX ? -lookAheadX : lookAheadX;
        Vector3 targetLocalPos = new(targetX, transform.localPosition.y, transform.localPosition.z);

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetLocalPos,
            smoothSpeed * Time.deltaTime
        );
    }
}