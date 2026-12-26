using UnityEngine;

public class PracticeCoin : MonoBehaviour
{
    public static int count;
    bool collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || other == null || other.GetComponent<PracticePlayer>() == null)
            return;

        collected = true;
        count++;
        Destroy(gameObject);
    }
}
