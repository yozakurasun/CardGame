using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : SingletonMonoBehaviour<EnemyManager>
{
    [Serializable]
    public class CardData
    {
        public CardType CardType;
        public Sprite CardSprite;
    }
    [SerializeField] private List<CardData> _cardDecks = new List<CardData>();

    [SerializeField] private CardObject _cardObject;

    [SerializeField] private CardObject[] _cardObjects;

    [SerializeField] private GameObject _deckObject;
    [SerializeField] private Transform _cardParent;

    public void GetTeamCard(CardType[] cardTypes)
    {
        for (int i = 0; i < cardTypes.Length; i++)
        {
            _cardDecks[i].CardType = cardTypes[i];
            var cardData = DataSetManager.GetCardSprite(cardTypes[i]);
            if (cardData == null)
            {
                Debug.LogError($"CardSprite‚ª‚ ‚è‚Ü‚¹‚ñ");
            }
            _cardDecks[i].CardSprite = cardData.CardSprite;
            _cardObjects[i] = Instantiate(_cardObject, _cardParent);
            _cardObjects[i].SetCardData(cardTypes[i], cardData.CardSprite, i);
            _cardObjects[i].SetCardPosition();
        }
    }

    public void ViewDeck()
    {
        _deckObject.SetActive(true);
    }

    public async void SelectCard(CardType cardType)
    {
        _deckObject.SetActive(false);
        await GameController.Instance.SetSelectCard(cardType, false);
    }

    public void RemoveCard(int cardId)
    {
        _cardObjects[cardId].RemoveCard();
    }

    public void ResetDeck()
    {
        for (int i = 0; i < _cardObjects.Length; i++)
        {
            if (_cardObjects[i] != null)
            {
                _cardObjects[i].RemoveCard();
            }
        }
    }
}

