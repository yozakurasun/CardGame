using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardObject : MonoBehaviour
{
    private CardType _cardType;
    public int ID;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetCardData( CardType cardType, Sprite sprite, int id)
    {
        _cardType = cardType;
        GetComponent<Image>().sprite = sprite;
        ID = id;
    }

    public void ClickCard(bool isPlayerSelect)
    {
        if (isPlayerSelect == true)
        {
            PlayerManager.Instance.SelectCard(_cardType);
            PlayerManager.Instance.RemoveCard(ID);
        }
        else 
        {
            EnemyManager.Instance.SelectCard(_cardType);
            EnemyManager.Instance.RemoveCard(ID);
        }

    }

    public void SetCardPosition()
    {
        transform.localPosition = new Vector3(-600 + 300 * ID, -100, 0);
    }

    public void RemoveCard()
    {
        Destroy(gameObject);
    }
}
