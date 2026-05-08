using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Relics;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace moreDefectOrbs
{
	public class DefectOrb : CustomOrbModel
	{
		private Node2D _visualRoot;

		public int Depth = 0;

		private const int MaxChildren = 3;

		public override decimal PassiveVal => 1m;

		public override decimal EvokeVal => 2m;
		public override Color DarkenedColor => new Color(0.6f, 0.2f, 0.2f);
		public override bool IncludeInRandomPool => true;
		public override string? CustomIconPath => "res://scenes/orbs/defect_orb_icon.png";


		public MiniOrb RootOrb;

		public override Node2D? CreateCustomSprite()
		{
			if(RootOrb == null) RootOrb = new MiniOrb(typeof(DefectOrb), Owner, 0);
            _visualRoot = RootOrb.VisualNode;

            
            RootOrb.Layout(90);
            

            
            RootOrb.SetIdleRescursive();
            RootOrb.AnimateLayoutToTargetsRescursive();
            
            
            

            return _visualRoot;
		}
        private int GetFocusAmount()
        {
            var focusPower = Owner.Creature.GetPower<FocusPower>();
            return focusPower?.Amount ?? 0;
        }
        public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext)
		{
            RootOrb.RefreshBadgesRecursive(GetFocusAmount());
            await RootOrb.Passive(choiceContext);
        }

		public bool triggerBeforeEnd = false;
        public override async Task AfterTurnStartOrbTrigger(PlayerChoiceContext choiceContext)
        {
            await RootOrb.PassiveAfter(choiceContext);
        }

        public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
		{
            RootOrb.RefreshBadgesRecursive(GetFocusAmount());
            await RootOrb.PassiveAfter(choiceContext);
            await RootOrb.Passive(choiceContext);
        }



        public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
		{

			await RootOrb.Evoke(choiceContext);
            

            return new[] { Owner.Creature };
		}

        public DefectOrb Clone()
        {
            var clone = (DefectOrb)ModelDb.Orb<DefectOrb>().ToMutable();
            clone.Depth = this.Depth;
            clone.RootOrb = this.RootOrb?.DeepClone();
            clone.Owner = this.Owner;
            
            return clone;
        }

    }
}
