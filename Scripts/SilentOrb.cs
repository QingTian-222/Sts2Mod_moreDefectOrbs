using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Helpers;


namespace moreDefectOrbs
{
	public class SilentOrb : CustomOrbModel
	{
		private Node2D _visualRoot;
		private GodotObject _animController;

		public override decimal PassiveVal => ModifyOrbValue(1);
		public override decimal EvokeVal => ModifyOrbValue(2);
		public override Color DarkenedColor => new Color(0.6f, 0.2f, 0.2f);
		public override bool IncludeInRandomPool => true;
		public override string? CustomIconPath => "res://scenes/orbs/silent_orb_icon.png";


		public override Node2D? CreateCustomSprite()
		{
			var scene = PreloadManager.Cache.GetScene("res://scenes/orbs/silent.tscn");
			_visualRoot = scene.Instantiate<Node2D>();

			var visualsNode = _visualRoot.FindChild("Visuals", true) as Node2D;
			if (visualsNode != null)
			{
				visualsNode.Position = new Vector2(5, 30);   // 设置位置
                visualsNode.Scale = new Vector2(0.09f, 0.09f); // 设置缩放
            }

			var script = GD.Load<Script>("res://anim/silent/silent_anim_controller.gd");
			if (script != null)
			{
				_visualRoot.SetScript(script);
				_animController = _visualRoot;
				_animController.Connect("attack_finished", Callable.From(() => OnAttackFinished()));
				_animController.Connect("die_finished", Callable.From(() => OnDieFinished()));
				_animController.Call("set_idle");
			}

			return _visualRoot;
		}

		private TaskCompletionSource<bool> _attackTcs;
		private TaskCompletionSource<bool> _dieTcs;

		private void OnAttackFinished() => _attackTcs?.TrySetResult(true);
		private void OnDieFinished() => _dieTcs?.TrySetResult(true);

		public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext)
		{
			await Passive(choiceContext, null);
		}

		public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
		{

			_attackTcs = new TaskCompletionSource<bool>();
			_animController.Call("play_attack");
			await _attackTcs.Task;
            await CreatureCmd.GainBlock(base.Owner.Creature, PassiveVal, ValueProp.Unpowered, null);
            await PowerCmd.Apply<BlockNextTurnPower>(base.Owner.Creature, PassiveVal, base.Owner.Creature, null);

            foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
            {
                NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(hittableEnemy);
                if (nCreature != null)
                {
                    NGaseousImpactVfx child = NGaseousImpactVfx.Create(nCreature.VfxSpawnPosition, new Color("83eb85"));
                    NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child);
                }
            }
            await PowerCmd.Apply<PoisonPower>(base.CombatState.HittableEnemies, PassiveVal, base.Owner.Creature, null);



            _animController?.Call("set_idle");
		}

        public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext choiceContext)
        {
            SpawnDeathClone();


            await PowerCmd.Apply<AnticipatePower>(base.Owner.Creature,EvokeVal,base.Owner.Creature,null);

            await RandomPlay(choiceContext);

            

            return new[] { Owner.Creature };
        }
        private void SpawnDeathClone()
        {
            _visualRoot.Visible = false;
            if (_visualRoot == null)
                return;

            var combatRoom = NCombatRoom.Instance;
            if (combatRoom == null)
                return;

            var clone = (Node2D)_visualRoot.Duplicate();
            clone.Name = $"{_visualRoot.Name}_DeathClone";
            clone.Visible = true;
            clone.GlobalPosition = _visualRoot.GlobalPosition;
            combatRoom.CombatVfxContainer.AddChildSafely(clone);
            var script = GD.Load<Script>("res://anim/silent/silent_anim_controller.gd");
            if (script != null)
            {
                clone.SetScript(script);
                clone.CallDeferred("play_die");
            }

            CleanupCloneLater(clone);
        }
        private async void CleanupCloneLater(Node2D clone)
        {
            await Cmd.CustomScaledWait(.8f, .8f);



            if (GodotObject.IsInstanceValid(clone))
            {
                clone.QueueFree();
            }


        }

        private static readonly HashSet<string> Banned = new()
        {
            "MasterPlanner",
        };

        private async Task RandomPlay(PlayerChoiceContext choiceContext)
        {
            var cardPool = ModelDb.CardPool<SilentCardPool>();
            var allAttackCards = cardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
                .Where(x => !Banned.Contains(x.GetType().Name))
                .ToList();

            if (allAttackCards.Count == 0) return;

            var template = Owner.RunState.Rng.CombatCardGeneration.NextItem(allAttackCards);
            var newCard = Owner.Creature.CombatState.CreateCard(template, Owner);

            newCard.ExhaustOnNextPlay = true;

            var enemies = Owner.Creature.CombatState.HittableEnemies.ToList();
            Creature? target = enemies.Count > 0 ? Owner.RunState.Rng.CombatTargets.NextItem(enemies) : null;

            await CardCmd.AutoPlay(choiceContext, newCard, target);
        }
    }
}
