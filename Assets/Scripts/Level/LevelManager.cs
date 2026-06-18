using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private int _flipCount = 0;
    private Vector3 _respawnPoint;
    private GameObject _player;

    void Awake()
    {
        _player = GameObject.FindWithTag("Player");
        if (_player == null)
        {
            Debug.LogError("Player GameObject not found! Make sure it has the 'Player' tag.");
            return;
        }

        _respawnPoint = _player.transform.position;

        EventBus.OnGravityFlip += OnGravityFlip;
        EventBus.OnPlayerDeath += HandleDeath;
        EventBus.OnLevelComplete += HandleWin;
        EventBus.OnCheckpointReached += OnCheckpointReached;
    }

    void OnDestroy()
    {
        EventBus.OnGravityFlip -= OnGravityFlip;
        EventBus.OnPlayerDeath -= HandleDeath;
        EventBus.OnLevelComplete -= HandleWin;
        EventBus.OnCheckpointReached -= OnCheckpointReached;
    }

    private void OnGravityFlip(bool flipped) => _flipCount++;

    private void OnCheckpointReached(Vector3 pos) => _respawnPoint = pos;

    private void HandleDeath()
    {
        if (_player == null) return;

        Physics2D.gravity = new Vector2(0, -20f);
        _player.transform.position = _respawnPoint;
        _player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        Debug.Log("Respawned at checkpoint");
    }

    private void HandleWin()
    {
        Debug.Log($"Level complete! Flips used: {_flipCount}");

     
        //try
        //{
        //    SceneManager.LoadScene("Level_02");
        //}
        //catch (System.Exception e)
        //{
        //    Debug.LogWarning($"Could not load Level_02: {e.Message}. Make sure it's added to Build Profiles.");
        //}
    }
}
