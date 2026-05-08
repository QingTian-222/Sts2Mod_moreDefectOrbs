using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using moreDefectOrbs;
using moreDefectOrbs.Cards;
using static MegaCrit.Sts2.Core.Models.Monsters.KnowledgeDemon;

public class DiscreteFormPower : CustomPowerModel
{
    // 类型，Buff或Debuff
    public override PowerType Type => PowerType.Buff;
    // 叠加类型，Counter表示可叠加，Single表示不可叠加
    public override PowerStackType StackType => PowerStackType.Single;

    // 自定义图标路径。1:1即可。原版游戏大图256x256，小图64x64。
    public override string? CustomPackedIconPath => "res://scenes/orbs/defect_orb_icon.png";
    public override string? CustomBigIconPath => "res://scenes/orbs/defect_orb_icon.png";

    
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, CombatState combatState)
    {
        if (player == base.Owner.Player)
        {
            Flash();
            List<CardModel> list = new List<CardModel>();
            list.Add(combatState.CreateCard<ReverseTree>(player));
            await CardPileCmd.AddGeneratedCardsToCombat(list, PileType.Hand, addedByPlayer: true);

            var queue = player.PlayerCombatState.OrbQueue;
            if (queue.Orbs.Count < queue.Capacity)
            {
                await OrbCmd.Channel<DefectOrb>(choiceContext, player);
            }
        }
    }
}