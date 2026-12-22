using UnityEngine;

public class MenuButtonHelper : MonoBehaviour
{
    public void ClickStartGame() => StartManager.Instance.StartGame();
    public void ClickBestScore() => StartManager.Instance.StartBestScore();
    public void ClickEasy() => StartManager.Instance.SetEasy();
    public void ClickMedium() => StartManager.Instance.SetMedium();
    public void ClickHard() => StartManager.Instance.SetHard();
}
