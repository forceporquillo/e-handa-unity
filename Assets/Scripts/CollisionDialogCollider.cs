using UnityEngine;

public class CollisionDialogCollider : MonoBehaviour
{
    public NPCDialogTrigger npcDialog;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger " + collision.tag);
        if (!collision.CompareTag("Player")) return;

        // Trigger dialog sequence
        if (npcDialog != null)
        {
            npcDialog.TriggerCollisionDialog();
        }
    }
}
