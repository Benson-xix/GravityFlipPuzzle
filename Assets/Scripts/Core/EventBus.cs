using System;
using UnityEngine;


public static class EventBus
{
    public static Action<bool> OnGravityFlip;
    public static Action OnPlayerDeath;
    public static Action OnLevelComplete;
    public static Action<Vector3> OnCheckpointReached;

  
    public static void GravityFlip(bool isFlipped)
    {
        try
        {
            OnGravityFlip?.Invoke(isFlipped);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in OnGravityFlip: {e.Message}");
        }
    }

    
    public static void PlayerDeath()
    {
        try
        {
            OnPlayerDeath?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in OnPlayerDeath: {e.Message}");
        }
    }

  
    public static void LevelComplete()
    {
        try
        {
            OnLevelComplete?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in OnLevelComplete: {e.Message}");
        }
    }

    
    public static void CheckpointReached(Vector3 checkpointPosition)
    {
        try
        {
            OnCheckpointReached?.Invoke(checkpointPosition);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in OnCheckpointReached: {e.Message}");
        }
    }
}