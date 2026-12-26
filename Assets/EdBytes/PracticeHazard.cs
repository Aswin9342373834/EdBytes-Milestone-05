using UnityEngine;

public class PracticeHazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null)
            return;

        PracticePlayer p = other.GetComponent<PracticePlayer>();
        if (p != null && !p.won)
        {
            p.Respawn();
        }
    }
}
