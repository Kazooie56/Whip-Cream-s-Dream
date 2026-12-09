using TMPro;
using UnityEngine;

public class TastinessManager : MonoBehaviour
{
    public static TastinessManager Instance;

    public TMP_Text scoreText;
    public int SugarCount;              // keeps track of how much sugar you put in before it gets too sweet
    public int sugarSweetSpot = 30;     // how much sugar you put in to make it perfectly sweet
    public int Score;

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
        // if you add sugar past the sugarsweetspot, it subtracts a point
        Score += SugarCount <= sugarSweetSpot ? 1 : -1;
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreText != null)
            scoreText.text = "Tasty Value: " + Score + " / 100";
    }
}