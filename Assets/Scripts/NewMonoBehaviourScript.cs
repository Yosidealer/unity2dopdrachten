using System;
using TMPro;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour

{
    [SerializeField] private int _CoinWorth;
    [SerializeField] private TMP_Text _coinText;
    private int score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public int GetScoreWorth()
    {
        return _CoinWorth;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            score += _CoinWorth = GetScoreWorth();
            print(collision.gameObject);
            Destroy(collision.gameObject);
            print("Score: " + score);
            _coinText.text = score.ToString();
        }
    }
}