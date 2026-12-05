using DG.Tweening;
using DiceHero;
using DiceHero.Framework;
using UnityEngine;
using UnityEngine.UI;


public class CardUI : UIBase
{
    public Text UITextCost;
    public Text UITextSeat;
    public Text UITextMoney;
    public Text UITextAttack;
    public Text UITextDescription;
    public Image UIImageHead;
    public Transform UITransformBody;

    private int id;
    public int type;
    public int index;
    public int rarity;

    public void PlayTriggertAnimation()
    {
        // if (!IsShow() || UITransformBody == null)
        //     return;

        // DOTween.Sequence()
        //     .Append(UITransformBody.DOScale(new Vector3(1.5f, 1.5f, 1.0f), 0.5f))
        //     .AppendInterval(1.0f)
        //     .Append(UITransformBody.DOScale(new Vector3(1.0f, 1.0f, 1.0f), 0.5f))
        //     .Play();

        UITransformBody.DOShakeRotation(1.0f, 20);
    }

    public void UpdateUI(Card card, int xindex = 0)
    {
        CardDB carddb = DBManager.Instance.GetCard(card.id);

        if (id != card.id)
        {
            if (UIImageHead != null)
            {
                var sprite = Resources.Load<Sprite>("Image/Card/" + carddb.resourceName);
                if (sprite == null)
                {
                    sprite = Resources.Load<Sprite>("Image/Card/BossHead");
                }
                UIImageHead.sprite = sprite;
            }
        }

        id = card.id;
        
        if (type == 0)
        {
            UITextCost.text = card.price.ToString();
            UITextSeat.text = carddb.seat.ToString();
        }

        if (type == 1 || type == 0)
        {
            UITextDescription.text = carddb.description.ToString();
            string desc = "";
            for (int i = 0; i < carddb.activeAbilities.Count; ++i)
            {
                var db = carddb.activeAbilities[i];
                desc += DBManager.Instance.GetDescriptionFromAbilityDb(db);
                if (i < carddb.activeAbilities.Count - 1)
                {
                    desc += "，";
                }
            }
            UITextDescription.text = desc;
        }

        int money = 0;
        int attack = 0;

        foreach (AbilityDB ability in carddb.passiveAbilities)
        {
            if (ability.type == "money")
            {
                money = ability.param0;
            }
            if (ability.type == "attack")
            {
                attack = ability.param0;
            }

        }

        UITextMoney.text = money.ToString();
        UITextAttack.text = attack.ToString();

        rarity = carddb.rarity;
        index = xindex;
    }

    public void OnMouseDown()
    {
        if (type == 0)
        {
            CardDB carddb = DBManager.Instance.GetCard(id);
            if (FightManager.Instance.fight.player.money > carddb.price)
                FightManager.Instance.BuyCard(rarity, index);
        }
    }

    public void OnMouseEnter()
    {
        if (type == 0)
        {

        }
    }
}
