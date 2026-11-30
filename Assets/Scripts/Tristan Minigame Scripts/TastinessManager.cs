using TMPro;
using UnityEngine;

public class TastinessManager : MonoBehaviour
{
    public static TastinessManager Instance;

    public TMP_Text scoreText;
    public int sugarSweetSpot = 30;   // any more sugar after this value will subtract instead

    public int Score;
    public int SugarCount;

    private void Awake()
    {
        Instance = this;
        UpdateText();
    }

    public void AddScore(int amount)
    {
        Score += amount;
        UpdateText();
    }

    public void AddSugar()
    {
        SugarCount++;
        Score += SugarCount <= sugarSweetSpot ? 1 : -1;
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreText != null)
            scoreText.text = "Tasty Value: " + Score + " / 100";
    }
}