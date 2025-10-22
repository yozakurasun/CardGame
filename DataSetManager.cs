using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DataSetManager : SingletonMonoBehaviour<DataSetManager>
{
    [SerializeField] private CardDatasInfo _cardDataInfo;
    private static List<CardData> cardDatas;

    protected override void Awake()
    {
        if (CheckInstance())
        {
            DontDestroyOnLoad(gameObject);

            cardDatas = _cardDataInfo.CardDatas;
        }
    }
    public static CardData GetCardSprite(CardType cardType)
    {
        var data = cardDatas.FirstOrDefault(x => x.CardType == cardType);
        if(data == null)
        {
            Debug.LogError("_cardDataInfo‚ª‚ ‚è‚Ü‚¹‚ñ");
        }
        return data;
    }

}
