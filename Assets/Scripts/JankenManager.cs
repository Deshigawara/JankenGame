using NUnit.Framework;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class JankenManager : MonoBehaviour
{
    [SerializeField] Text text;

    // 勝ち、負け、あいこのテキスト
    [SerializeField] Text winText;
    [SerializeField] Text loseText;
    [SerializeField] Text drawText;

    // スプライト
    [SerializeField] Image playerHandImage;
    [SerializeField] Image enemyHandImage;

    // 
    [SerializeField] Sprite RockSprite;
    [SerializeField] Sprite PaperSprite;
    [SerializeField] Sprite ScissorsSprite;

    Difficulty currentDifficulty;

    int winCount, loseCount, drawCount;
    int minRand = 0, maxRand = 100;
    int minSubRand = 0, maxSubRand = 2,maxNormalRand = 3;
    int rollingTheDice = 75,studyTheDice = 80;

    int countZero = 0;

    // グー、チョキ、パーのカウンターを作成する
    int rockCount = 0, scissorsCount = 0, paperCount = 0;

    public enum Hand
    {
        None,
        Rock,
        Paper,
        Scissors,

        Numbers
    }

    // Q学習に必要な成績表
    // 0:なし 1:グー 2:パー 3:チョキ
    float[,] Quality = new float[4, 4];

    Hand playerHand, enemyHand;
    public List<Hand> battleList = new List<Hand>();



    private void Start()
    {
        currentDifficulty = Difficulty_Select.selectedDifficulty;
    }


    public void Easy()
    {
        int random = Random.Range(minRand, maxRand);
        // プレイヤーがグーを出したとき
        if (random < rollingTheDice)
        {
            enemyHand = GetLosingHand(playerHand);
        }
        else
        {
            enemyHand = GetWinningHand(playerHand);
        }
    }

    public void Normal()
    {
        int random = Random.Range(minRand, maxNormalRand);
        switch (random)
        {
            case (int)Rand.False:
                enemyHand = Hand.Rock;
                break;

            case (int)Rand.True:
                enemyHand = Hand.Paper;
                break;

            default:
                enemyHand = Hand.Scissors;
                break;
        }
    }

    public void Hard()
    {
        if (battleList.Count == countZero)
        {
            Normal();
            return;
        }

        int random = Random.Range(minRand,maxRand);
        // ここから学習データを書いていく
        Hand lastPlayerHand = battleList[battleList.Count - 1];
        float rockScore = Quality[(int)lastPlayerHand, (int)Hand.Rock];
        float paperScore = Quality[(int)lastPlayerHand, (int)Hand.Paper];
        float scissorScore = Quality[(int)lastPlayerHand, (int)Hand.Scissors];
        float totalRockScore = 0, totalPaperScore = 0, totalScissorScore = 0;
        foreach (Hand hand in battleList)
        {
            totalRockScore += Quality[(int)hand, (int)Hand.Rock];
            totalPaperScore += Quality[(int)hand, (int)Hand.Paper];
            totalScissorScore += Quality[(int)hand, (int)Hand.Scissors];
        }
        if (random < studyTheDice)
        {
            if (totalRockScore > totalPaperScore && totalRockScore > totalScissorScore)
            {
                enemyHand = Hand.Rock;
            }
            else if (totalPaperScore > totalRockScore && totalPaperScore > totalScissorScore)
            {
                enemyHand = Hand.Paper;
            }
            else if (totalScissorScore > totalRockScore && totalScissorScore > totalPaperScore)
            {
                enemyHand = Hand.Scissors;
            }
            else
            {
                Normal();
            }
        }
        else
        {
            Normal();
        }
    }


    // プレイヤーの手のボタン用関数
    // グー
    public void OnRockButton()
    {
        playerHand = Hand.Rock;
        Debug.Log("プレイヤーはグーを出しました");
        PlayJanken();
    }

    // パー
    public void OnPaperButton()
    {
        playerHand = Hand.Paper;
        Debug.Log("プレイヤーはパーを出しました");
        PlayJanken();
    }

    // チョキ
    public void OnScissorsButton()
    {
        playerHand = Hand.Scissors;
        Debug.Log("プレイヤーはチョキを出しました");
        PlayJanken();
    }

    public void PlayJanken()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                Debug.Log("イージーが選択されました");
                Easy();
                break;

            case Difficulty.Normal:
                Debug.Log("ノーマルが選択されました");
                Normal();
                break;

            case Difficulty.Hard:
                Debug.Log("ハードが選択されました");
                Hard();
                break;
        }

        text.text = "プレイヤーは" + HandName(playerHand) + "を出しました\n";
        text.text += "エネミーは" + HandName(enemyHand) + "を出しました\n";

        playerHandImage.sprite = GetHandSprite(playerHand);
        enemyHandImage.sprite = GetHandSprite(enemyHand);

        switch(playerHand)
        {
            case Hand.Rock:
                rockCount++;
                Debug.Log("rockCount : " + rockCount);
                break;

            case Hand.Scissors:
                scissorsCount++;
                Debug.Log("scissorsCount : " + scissorsCount);
                break;

            case Hand.Paper:
                paperCount++;
                Debug.Log("paperCount : " + paperCount);
                break;
        }


        // 勝敗判定
        // あいこだったら
        if (playerHand == enemyHand)
        {
            Debug.Log("あいこです");
            text.text += "あいこです\n";
            drawCount++;
            drawText.text = "あいこ数" + drawCount;
        }
        // もしプレイヤーが敵に勝ったとき
        else if (playerHand == Hand.Rock && enemyHand == Hand.Scissors ||
            playerHand == Hand.Scissors && enemyHand == Hand.Paper ||
            playerHand == Hand.Paper && enemyHand == Hand.Rock)
        {
            Debug.Log("プレイヤーの勝利です！");
            text.text += "プレイヤーの勝利です！\n";
            winCount++;
            if (battleList.Count > countZero)
            {
                Hand lastPlayerHand = battleList[battleList.Count - 1];
                Quality[(int)lastPlayerHand, (int)enemyHand] -= 1;
            }
            winText.text = "勝ち数" + winCount;
        }
        // もしプレイヤーが敵に負けたとき
        else
        {
            Debug.Log("エネミーの勝利です！");
            text.text += "エネミーの勝利です！\n";
            loseCount++;
            if (battleList.Count > countZero)
            {
                Hand lastPlayerHand = battleList[battleList.Count - 1];
                Quality[(int)lastPlayerHand, (int)enemyHand] += 1;
            }
            loseText.text = "負け数" + loseCount;
        }
        // プレイヤーの出した履歴を追加する
        battleList.Add(playerHand);

        int battleListMaxCount = 5;
        if (battleList.Count > battleListMaxCount)
        {
            // 一番最後のデータを消す
            battleList.RemoveAt(countZero);
        }

    }

    // 勝ちを返す
    Hand GetWinningHand(Hand hand)
    {
        switch(hand)
        {
            case Hand.Rock:
                return Hand.Paper;

                case Hand.Scissors:
                return Hand.Rock;

                case Hand.Paper:
                return Hand.Scissors;

            default:
                return Hand.None;
        }
    }

    Hand GetLosingHand(Hand hand)
    {
        switch(hand)
        {
            case Hand.Rock:
                return Hand.Scissors;

                case Hand.Scissors:
                return Hand.Paper;

                case Hand.Paper:
                return Hand.Rock;

            default:
                return Hand.None;
        }
    }

    Sprite GetHandSprite(Hand hand)
    {
        switch (hand)
        {
            case Hand.Rock:
                 return RockSprite;

            case Hand.Paper:
                return PaperSprite;

            case Hand.Scissors:
                return ScissorsSprite;

            default:
                return null;
        }
    }

    string HandName(Hand hand)
    {
        switch(hand)
        {
            case Hand.Rock:
                return "グー";

            case Hand.Scissors:
              return "チョキ";

            case Hand.Paper:
                return "パー";

            default:
                return "";
        }
    }
}
