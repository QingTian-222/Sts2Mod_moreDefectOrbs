using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using moreDefectOrbs.Cards;
using static MegaCrit.Sts2.Core.Models.Monsters.KnowledgeDemon;

namespace moreDefectOrbs.Cards;


[Pool(typeof(DefectCardPool))]
public class DiscreteForm : CustomCardModel
{
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public override string PortraitPath => $"res://Cards/image/{nameof(DiscreteForm)}.png";
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<ReverseTree>(), HoverTipFactory.Static(StaticHoverTip.Channeling), HoverTipFactory.FromOrb<DefectOrb>()];

    public DiscreteForm() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {

    }


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

        await OrbCmd.Channel<DefectOrb>(new BlockingPlayerChoiceContext(), Owner);


        await PowerCmd.Apply<DiscreteFormPower>(base.Owner.Creature, 1m, base.Owner.Creature, this);
    }


    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}