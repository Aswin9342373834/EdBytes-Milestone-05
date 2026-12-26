using UnityEngine;
using UnityEngine.SceneManagement;

public class PracticeGoal : MonoBehaviour
{
    PracticePlayer player;
    bool triggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || other == null)
            return;

        PracticePlayer hitPlayer = other.GetComponent<PracticePlayer>();
        if (hitPlayer == null || hitPlayer.won)
            return;

        if (PracticeCoin.count < 3)
            return;

        triggered = true;
        player = hitPlayer;
        player.won = true;
    }

    void OnGUI()
    {
        if (player == null || !player.won)
            return;

        GUI.Box(new Rect(15, 45, 260, 115), GUIContent.none);
        var labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        labelStyle.normal.textColor = Color.white;

        GUI.Label(new Rect(25, 52, 240, 40), "Level completed", labelStyle);
        if (GUI.Button(new Rect(25, 100, 150, 45), "Play again"))
        {
            Replay();
        }
    }

    public void Replay()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
