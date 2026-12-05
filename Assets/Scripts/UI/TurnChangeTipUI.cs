using DG.Tweening;
using DiceHero.Framework;
using UnityEngine.UI;


namespace DiceHero
{

    public class TurnChangeTipUI : UIBase
    {
        public float FadeTime = 1.0f;

        public Image UIImage;
        public Text UIText;


        public override void OnShow()
        {
            DOTween.Sequence()
                .Append(UIImage.DOFade(1, FadeTime))
                .SetEase(Ease.InOutCubic)
                .Append(UIImage.DOFade(0.0f, FadeTime))
                .SetEase(Ease.InOutCubic)
                .AppendCallback(() => DispatchEvent(new EventAnimationFinish()))
                .Play();

            DOTween.Sequence()
                .Append(UIText.DOFade(1, FadeTime))
                .SetEase(Ease.InOutCubic)
                .Append(UIText.DOFade(0.0f, FadeTime))
                .SetEase(Ease.InOutCubic)
                .Play();
        }

    }

}
