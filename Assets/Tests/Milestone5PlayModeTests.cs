using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class Milestone5PlayModeTests
{
    [UnityTest]
    public IEnumerator Milestone5_FullFlow_WinStopMovementAndReplaySecondRun()
    {
        // 1. Load Practice scene
        SceneManager.LoadScene("Practice");
        yield return null;
        yield return new WaitForFixedUpdate();

        var player = Object.FindFirstObjectByType<PracticePlayer>();
        var goal = Object.FindFirstObjectByType<PracticeGoal>();
        var hazard = Object.FindFirstObjectByType<PracticeHazard>();
        var coins = Object.FindObjectsByType<PracticeCoin>(FindObjectsSortMode.None);

        Assert.IsNotNull(player, "PracticePlayer should exist in Practice scene.");
        Assert.IsNotNull(goal, "PracticeGoal should exist in Practice scene.");
        Assert.IsNotNull(hazard, "PracticeHazard should exist in Practice scene.");
        Assert.AreEqual(3, coins.Length, "Three PracticeCoin objects should exist initially.");
        Assert.IsFalse(player.won, "Player should not start in won state.");
        Assert.AreEqual(0, PracticeCoin.count, "Coin count should start at 0.");
        Assert.Greater(goal.transform.position.x, player.transform.position.x, "Goal should be ahead of player.");

        // 2. Collect 1 coin and verify Goal does not win before all 3 coins are collected
        player.transform.position = coins[0].transform.position;
        yield return new WaitForFixedUpdate();
        yield return null;
        Assert.AreEqual(1, PracticeCoin.count, "Collecting one coin should increment PracticeCoin.count to 1.");

        player.transform.position = goal.transform.position;
        yield return new WaitForFixedUpdate();
        Assert.IsFalse(player.won, "Goal should not trigger win when fewer than 3 coins are collected.");

        // 3. Collect remaining 2 coins
        player.transform.position = coins[1].transform.position;
        yield return new WaitForFixedUpdate();
        player.transform.position = coins[2].transform.position;
        yield return new WaitForFixedUpdate();
        yield return null;
        Assert.AreEqual(3, PracticeCoin.count, "Collecting all 3 coins should set PracticeCoin.count to 3.");

        // 4. Boundary/failure case: Hit hazard -> respawns to spawn
        player.transform.position = hazard.transform.position;
        yield return new WaitForFixedUpdate();
        yield return null;
        Assert.Less(Vector3.Distance(player.transform.position, player.spawn), 0.5f, "Hazard should respawn player to spawn.");
        Assert.IsFalse(player.won, "Hitting hazard should not trigger win.");

        // 5. Reach Goal with all 3 coins -> sets player.won = true
        var body = player.GetComponent<Rigidbody2D>();
        body.linearVelocity = new Vector2(4f, 0f);
        player.transform.position = goal.transform.position;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        Assert.IsTrue(player.won, "Reaching Goal with 3 coins should set player.won = true.");
        Assert.AreEqual(Vector2.zero, body.linearVelocity, "Player velocity should stop after winning.");

        // 6. Repeated trigger / non-player collider should not break win state
        var dummy = new GameObject("DummyCollider");
        dummy.AddComponent<BoxCollider2D>();
        dummy.transform.position = goal.transform.position;
        yield return new WaitForFixedUpdate();
        Assert.IsTrue(player.won, "Win state should remain true when another collider enters Goal.");
        Object.Destroy(dummy);

        // 7. Trigger Replay -> restarts Practice scene and resets state
        goal.Replay();
        yield return null;
        yield return new WaitForFixedUpdate();

        var player2 = Object.FindFirstObjectByType<PracticePlayer>();
        var goal2 = Object.FindFirstObjectByType<PracticeGoal>();
        var coins2 = Object.FindObjectsByType<PracticeCoin>(FindObjectsSortMode.None);

        Assert.IsNotNull(player2, "PracticePlayer should exist after Replay.");
        Assert.IsNotNull(goal2, "PracticeGoal should exist after Replay.");
        Assert.AreNotSame(player, player2, "Replay should reload scene with a fresh PracticePlayer.");
        Assert.IsFalse(player2.won, "Player won flag should reset to false after Replay.");
        Assert.AreEqual(0, PracticeCoin.count, "Coin count should reset to 0 after Replay.");
        Assert.AreEqual(3, coins2.Length, "All 3 coins should be restored after Replay.");
        Assert.Less(Vector3.Distance(player2.transform.position, player2.spawn), 0.5f, "Player should start at spawn after Replay.");

        // 8. Second run: collect all 3 coins and reach Goal again
        foreach (var c in coins2)
        {
            player2.transform.position = c.transform.position;
            yield return new WaitForFixedUpdate();
        }
        yield return null;
        Assert.AreEqual(3, PracticeCoin.count, "Second run should allow collecting all 3 coins.");

        player2.transform.position = goal2.transform.position;
        yield return new WaitForFixedUpdate();
        Assert.IsTrue(player2.won, "Second run should allow winning again.");
    }
}
