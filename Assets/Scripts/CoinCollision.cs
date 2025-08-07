using System.Collections;
using System.Collections.Generic;
using UnityEngine;


using UnityEngine;
using TMPro; 

public class CoinCollision : MonoBehaviour
{
    public int score = 0; 
    public TextMeshProUGUI scoreText; 

    void Start()
    {
        UpdateScoreText();
    }

    void OnCollisionEnter(Collision other)
    {
        
        if (other.gameObject.tag == "Coin")
        {
            score++; 
            Destroy(other.gameObject); 
            UpdateScoreText(); 
        }
    }

   
    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score.ToString();
    }
}

