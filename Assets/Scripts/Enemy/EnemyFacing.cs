using UnityEngine;

public class EnemyFacing : MonoBehaviour
{
    [Tooltip("The child transform that holds the sprite and the attack box, rotating 180 degrees on the Y axis when the facing changes (e.g. InfantryModel/ArcherModel).")]
    [SerializeField] private Transform model;

    public bool IsFacingLeft { get; private set; }

    public void SetFacing(bool faceLeft)
    {
        if (model == null || IsFacingLeft == faceLeft) return;

        IsFacingLeft = faceLeft;
        model.localRotation = Quaternion.Euler(0f, faceLeft ? 180f : 0f, 0f);
    }
}
