using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int coins = 0;
    public int maxHp = 5;
    public int hp = 5;
    public float iFrames = 1;
    [SerializeField]private bool canDamage = true;
    public Image[] hearts;
    public GameObject lPanel;
    public GameObject wPanel;
    public Sprite heartOn, heartOff;
    public TextMeshProUGUI coinText;
    void Start()
    {
        Time.timeScale = 1;
        hp = maxHp;
        UpdateUI();
        lPanel.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void TrueRestart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
    void UpdateUI()
    {
        coinText.text = coins.ToString();
    }
    public void CoinCount()
    {
        coins++;
        UpdateUI();
        Debug.Log("coin¹" + coins);
    }
    public void HpCount(int value)
    {
        if (value <= 0)
        {
            if (canDamage)
            {
                hp += value;
                canDamage = false;
                StartCoroutine(IframesDr());
            }
        }
        else
        {
            hp += value;
        }
        DrawHearts();
        if (hp <= 0)
        {
            GameOver();
        }
    }
    private void DrawHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hp > i)
            {
                hearts[i].sprite = heartOn;
            }
            else
            {
                hearts[i].sprite = heartOff;
            }
        }
    }
    IEnumerator IframesDr()
    {
        yield return new WaitForSeconds(iFrames);
        canDamage = true;
    }
    public void GameOver()
    {
        lPanel.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
    public void NextLvl()
    {
        int curentLvl = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(curentLvl + 1);
    }
}