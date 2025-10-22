using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardDatas" , menuName = "ScriptableObject/CardDatas" , order = 0)]
public class CardDatasInfo : ScriptableObject
{
    [SerializeField] public List<CardData> CardDatas;
}
[Serializable]
public class CardData
{
    public CardType CardType;
    public Sprite CardSprite;
}
