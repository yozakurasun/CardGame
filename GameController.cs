using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine.UI;

public class GameController : SingletonMonoBehaviour<GameController>
{
    [SerializeField] private GameObject _teamSelectObject;
    private CardType[] _emperorTeams = {CardType.Emperor, CardType.Citizen, CardType.Citizen, CardType.Citizen, CardType.Citizen};
    private CardType[] _slaveTeams   = {CardType.Slave,   CardType.Citizen, CardType.Citizen, CardType.Citizen, CardType.Citizen};

    [SerializeField] private CanvasGroup _blockPanel;
    [SerializeField] private TextMeshProUGUI _blockText;
    [SerializeField] private TextMeshProUGUI _playerWinText;
    [SerializeField] private TextMeshProUGUI _enemyWinText;
    [SerializeField] private GameObject _resultObject;
    [SerializeField] private Image _playerSelectCard;
    [SerializeField] private Image _enemySelectCard;

    private CardType _playerSelect;
    private CardType _enemySelect;
    private int _playerWin;
    private int _enemyWin;
    [SerializeField] private int _battleIndex;
    private int _battleCount = 0;
    private bool _isPlayerEmperor;

    // Start is called before the first frame update
    void Start()
    {
        _playerWinText.text = "";
        _enemyWinText.text = "";
    }

    public async void SelectTeam(bool isEmperor)
    {
        if (isEmperor == true) 
        {
            PlayerManager.Instance.GetTeamCard(_emperorTeams);
            EnemyManager.Instance.GetTeamCard(_slaveTeams);
            _isPlayerEmperor = true;
        }
        else
        {
            PlayerManager.Instance.GetTeamCard(_slaveTeams);
            EnemyManager.Instance.GetTeamCard(_emperorTeams);
            _isPlayerEmperor = false;
        }
        _teamSelectObject.SetActive(false);
        _blockText.text = "Player1のターン";
        await SelectTurn(true);
    }

    private async UniTask SelectTurn(bool isPlayerTurn)
    {
        _blockPanel.alpha = 1;
        await UniTask.WaitUntil(() => Input.GetMouseButtonDown(0));
        _blockPanel.alpha = 0;
        if (isPlayerTurn)
        {
            PlayerManager.Instance.ViewDeck();
        }
        else 
        {
            EnemyManager.Instance.ViewDeck();
        }
    }

    public async UniTask SetSelectCard(CardType cardType, bool isPlayerSelect)
    {
        await UniTask.WaitForSeconds(1);

        if (isPlayerSelect == true) 
        {//プレイヤーが選び終わった次は敵のターン
            _playerSelect = cardType;
            _blockText.text = "Player2のターン";
            await SelectTurn(false);
        }
        else
        {//敵が選び終わったらバトル
            _enemySelect = cardType;
            await Battle();
        }
    }

    private async UniTask Battle()
    {
        _battleCount++;
        _blockText.text = "勝負!!";
        _blockPanel.alpha = 1;

        await UniTask.WaitUntil(() => Input.GetMouseButtonDown(0));

        _blockPanel.alpha = 0;

        await UniTask.WaitForSeconds(1);

        _resultObject.SetActive(true);
        _playerSelectCard.sprite = DataSetManager.GetCardSprite(_playerSelect).CardSprite;
        _enemySelectCard.sprite = DataSetManager.GetCardSprite(_enemySelect).CardSprite;
        bool isFinishRound = CheckBattleResult();

        await UniTask.WaitForSeconds(1);

        _playerWinText.text = $"Player1：Point {_playerWin}";
        _enemyWinText.text  = $"Player2：Point {_enemyWin}";

        await UniTask.WaitUntil(() => Input.GetMouseButtonDown(0));

        _resultObject.SetActive(false);

        await UniTask.WaitForSeconds(1);

        if (_battleCount == _battleIndex) 
        {
            await EndGame();
            return;
        }

        if (isFinishRound) 
        {
            PlayerManager.Instance.ResetDeck();
            EnemyManager.Instance.ResetDeck();
            SelectTeam(_isPlayerEmperor);
            return;
        }

        _blockText.text = "Player1のターン";
        await SelectTurn(true);
    }

    private bool CheckBattleResult()
    {
        if(_playerSelect == CardType.Emperor)
        {//プレイヤーのカードが皇帝の時
            if(_enemySelect == CardType.Citizen)
            {//敵が市民
                _playerWin++;
                return true;
            }
            else if(_enemySelect == CardType.Slave)
            {//敵が奴隷
                _enemyWin += 5;
                return true;
            }
        }
        else if(_playerSelect == CardType.Citizen)
        {//プレイヤーのカードが市民の時
            if(_enemySelect == CardType.Emperor)
            {//敵が皇帝
                _enemyWin++;
                return true;
            }
            else if (_enemySelect == CardType.Citizen)
            {//敵が市民
                return false;
            }
            else if (_enemySelect == CardType.Slave)
            {//敵が奴隷
                _playerWin++;
                return true;
            }
        }
        else if(_playerSelect == CardType.Slave)
        {//プレイヤーのカードが奴隷の時
            if (_enemySelect == CardType.Emperor)
            {//敵が皇帝
                _playerWin += 5;
                return true;
            }
            else if (_enemySelect == CardType.Citizen)
            {//敵が市民
                _enemyWin++;
                return true;
            }
        }
        return false;
    }

    private async UniTask EndGame()
    {
        await UniTask.WaitForSeconds(1);

        _playerWinText.text = "";
        _enemyWinText.text = "";

        _blockPanel.alpha = 1;
        if (_playerWin > _enemyWin) 
        {
            _blockText.text = "勝者　Player 1";
        }
        else if(_playerWin < _enemyWin)
        {
            _blockText.text = "勝者　Player 2";
        }
        else 
        {
            _blockText.text = "ドロー";
        }
    }
}
