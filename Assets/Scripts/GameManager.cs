using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
	[SerializeField] TMP_Text scoreText;
	[SerializeField] GameObject gameOverText;
	int skor;

	public void AddScore(int poin)
	{
		skor += poin;
		scoreText.text = "Skor: " + skor;
	}

	public void ShowGameOver()
	{
		if(gameOverText != null)
		{
			gameOverText.SetActive(true);
		}
	}
}
