using TMPro;
using UnityEngine;

public class WinScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI bestScoreText;
    [SerializeField] string bestScoreFormat = "Best score: {0}";

    void Start()
    {
        Time.timeScale = 1f;
        SaveSystem.Save();
        Sfx.Play(SoundEvent.Win);
        if (bestScoreText != null)
            bestScoreText.text = Loc.Format("lbl_best_score", bestScoreFormat, SaveSystem.Data.bestScore);
    }

    public void ToMenu() => LevelFlow.ToMenu();

    public void PlayAgain() => LevelFlow.StartLevel(SaveData.FIRST_LEVEL);
}
