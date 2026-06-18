using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI flipCountText;
    [SerializeField] private GameObject winPanel;

    private int _flips = 0;
    void OnEnable()
    {
        EventBus.OnGravityFlip += OnFlip;
        EventBus.OnLevelComplete += OnWin;
    }

    void OnDisable()
    {
        EventBus.OnGravityFlip -= OnFlip;
        EventBus.OnLevelComplete -= OnWin;
    }

    void OnFlip(bool _)
    {
        _flips++;
        if (flipCountText) flipCountText.text = $"Flips: {_flips}";
    }

    void OnWin()
    {
        if (winPanel) winPanel.SetActive(true);
    }
}
