using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Orbs;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using moreDefectOrbs.Cards;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Godot.Node;
using static MegaCrit.Sts2.Core.Models.Monsters.KnowledgeDemon;


namespace moreDefectOrbs
{
    public static class SignalAwaiterExtensions
    {
        public static Task AsTask(this SignalAwaiter awaiter)
        {
            var tcs = new TaskCompletionSource<bool>();
            awaiter.OnCompleted(() => tcs.SetResult(true));
            return tcs.Task;
        }
    }
    public class MiniOrb
    {
        public Type OrbType { get; set; }
        public Node2D VisualNode { get; set; }
        public List<MiniOrb> Children = new List<MiniOrb>();
        public Player Owner { get; set; }

        public int Depth { get; set; }

        private const int MaxChildren = 3;
        private Tween _layoutTween;

        public bool CanHaveChildren => OrbType == typeof(DefectOrb);

        public MiniOrb(Type orbType, Player owner, int depth)
        {
            OrbType = orbType;
            Owner = owner;
            Depth = depth;
            VisualNode = CreateVisualNode(orbType);
            VisualNode.Scale *= 0.43f;

            RefreshBadge(GetFocusAmount());

            GD.Print(orbType,depth);
            GlobalBadgeUpdater.Register(this);

        }

        private Node2D CreateVisualNode(Type orbType)//绑定场景
        {

            string path = GetScenePath(orbType);
            var scene = PreloadManager.Cache.GetScene(path);
            if (scene == null)
            {
                GD.PushError($"MiniOrb: Failed to load scene for {orbType.Name}");
                return null;
            }
            var _visualRoot = scene.Instantiate<Node2D>();


            if (OrbType == typeof(DefectOrb))
            {
                var script = GD.Load<Script>("res://anim/defect/defect_anim_controller.gd");
                _visualRoot.SetScript(script);
                _visualRoot.CallDeferred("set_idle");
            }
            else if(OrbType == typeof(IronCladOrb))
            {
                var script = GD.Load<Script>("res://anim/ironclad/ironclad_anim_controller.gd");
                _visualRoot.SetScript(script);
                _visualRoot.CallDeferred("set_idle");
            }
            else if (OrbType == typeof(RegentOrb))
            {
                var script = GD.Load<Script>("res://anim/regent/regent_anim_controller.gd");
                _visualRoot.SetScript(script);
                _visualRoot.CallDeferred("set_idle");
            }
            else if (OrbType == typeof(SilentOrb))
            {
                var script = GD.Load<Script>("res://anim/silent/silent_anim_controller.gd");
                _visualRoot.SetScript(script);
                _visualRoot.CallDeferred("set_idle");
            }
            else if (OrbType == typeof(NecrobinderOrb))
            {
                var script = GD.Load<Script>("res://anim/necrobinder/necrobinder_anim_controller.gd");
                _visualRoot.SetScript(script);
                _visualRoot.CallDeferred("set_idle");
            }
            else
            {
                var script = GD.Load<Script>("res://anim/orb/orb_anim_controller.gd");
                _visualRoot.SetScript(script);
                _visualRoot.CallDeferred("set_idle");
            }


            return _visualRoot;
        }

        private string GetScenePath(Type orbType)//获取场景
        {
            if (orbType == typeof(LightningOrb)) return "res://scenes/orbs/lightning_orb.tscn";
            if (orbType == typeof(FrostOrb)) return "res://scenes/orbs/frost_orb.tscn";
            if (orbType == typeof(DarkOrb)) return "res://scenes/orbs/dark_orb.tscn";
            if (orbType == typeof(PlasmaOrb)) return "res://scenes/orbs/plasma_orb.tscn";
            if (orbType == typeof(GlassOrb)) return "res://scenes/orbs/glass_orb.tscn";


            if (orbType == typeof(DefectOrb)) return "res://scenes/orbs/defect.tscn";
            if (orbType == typeof(IronCladOrb)) return "res://scenes/orbs/ironclad.tscn";
            if (orbType == typeof(RegentOrb)) return "res://scenes/orbs/regent.tscn";
            if (orbType == typeof(SilentOrb)) return "res://scenes/orbs/silent.tscn";
            if (orbType == typeof(NecrobinderOrb)) return "res://scenes/orbs/necrobinder.tscn";
            return "res://scenes/orbs/defect.tscn";
        }


        public int darkorbTemp = 6;
        public int glassorbTemp = 4;

        public async Task PassiveAfter(PlayerChoiceContext choiceContext)//回合开始被动
        {
            if (OrbType == typeof(DefectOrb))
            {

                foreach (var child in Children)
                    await child.PassiveAfter(choiceContext);

                

                return;
            }
            if(OrbType == typeof(PlasmaOrb))
            {
                await Trigger();
                await PlayerCmd.GainEnergy(1, Owner);
                return;
            }

        }

        public async Task Passive(PlayerChoiceContext choiceContext, Creature? target = null) //回合结束被动
        {

            int focusAmount = 0;
            var focusPower = Owner.Creature.Powers.FirstOrDefault(p => p is FocusPower);   // 使用具体类型
            if (focusPower != null)
                focusAmount = focusPower.Amount;


            if (OrbType == typeof(DefectOrb))
            {
                VisualNode.CallDeferred("play_attack", (Depth + 2));
                float timesc = 0.35f / (Depth + 2);
                await Cmd.CustomScaledWait(timesc, timesc);

                foreach (var child in Children)
                    await child.Passive(choiceContext);



                if (Depth <= 2)
                {
                    var orbQueue = Owner.PlayerCombatState.OrbQueue;
                    if (orbQueue.Orbs.Count > 0)
                    {
                        var Orb = orbQueue.Orbs.Last();
                        Type orbType = Orb.GetType();
                        var newMiniOrb = new MiniOrb(orbType, Owner, Depth + 1);
                        await AddChildMiniOrb(newMiniOrb, choiceContext);
                    }
                }




                VisualNode.CallDeferred("set_idle");
                return;
            }
            else if (OrbType == typeof(IronCladOrb))
            {
                var combatState = Owner.Creature.CombatState;
                if (combatState == null) return;
                var enemies = combatState.HittableEnemies.ToList();
                if (enemies.Count == 0) return;

                int damage = 2+ focusAmount;
                for (int i = 0; i < 2; i++)
                {
                    var randomEnemy = Owner.RunState.Rng.CombatTargets.NextItem(enemies);
                    VfxCmd.PlayOnCreature(randomEnemy, "vfx/vfx_attack_blunt");

                    VisualNode.CallDeferred("play_attack", (Depth + 2));
                    float timesc = 0.35f / (Depth + 2);
                    await Cmd.CustomScaledWait(timesc, timesc);

                    await CreatureCmd.Damage(choiceContext, randomEnemy, damage, ValueProp.Unpowered, Owner.Creature, null);
                }

                VisualNode.CallDeferred("set_idle");
                return;
            }
            else if (OrbType == typeof(SilentOrb))
            {
                var combatState = Owner.Creature.CombatState;
                VisualNode.CallDeferred("play_attack", (Depth + 2));
                float timesc = 0.35f / (Depth + 2);
                await Cmd.CustomScaledWait(timesc, timesc);

                int PassiveVal = 1 + focusAmount;

                await CreatureCmd.GainBlock(Owner.Creature, PassiveVal, ValueProp.Unpowered, null);
                await PowerCmd.Apply<BlockNextTurnPower>(Owner.Creature, PassiveVal, Owner.Creature, null);

                foreach (Creature hittableEnemy in combatState.HittableEnemies)
                {
                    NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(hittableEnemy);
                    if (nCreature != null)
                    {
                        NGaseousImpactVfx child = NGaseousImpactVfx.Create(nCreature.VfxSpawnPosition, new Color("83eb85"));
                        NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child);
                    }
                }
                await PowerCmd.Apply<PoisonPower>(combatState.HittableEnemies, PassiveVal, Owner.Creature, null);

                VisualNode.CallDeferred("set_idle");
                return;
            }
            else if (OrbType == typeof(RegentOrb))
            {
                var combatState = Owner.Creature.CombatState;
                VisualNode.CallDeferred("play_attack", (Depth + 2));
                float timesc = 0.35f / (Depth + 2);
                await Cmd.CustomScaledWait(timesc, timesc);

                int PassiveVal = 3 + focusAmount;
                await ForgeCmd.Forge(PassiveVal, Owner, null);

                VisualNode.CallDeferred("set_idle");
                return;
            }
            else if (OrbType == typeof(NecrobinderOrb))
            {
                var combatState = Owner.Creature.CombatState;
                VisualNode.CallDeferred("play_attack", (Depth + 2));
                float timesc = 0.35f / (Depth + 2);
                await Cmd.CustomScaledWait(timesc, timesc);

                int PassiveVal = 2 + focusAmount;
                await OstyCmd.Summon(choiceContext, Owner, PassiveVal, null);

                VisualNode.CallDeferred("set_idle");
                return;
            }
            else if (OrbType == typeof(LightningOrb))
            {
                int passVal = 3 + focusAmount;
                await Trigger();
                await ApplyLightningDamage(passVal, target, choiceContext);
                return;
            }
            else if (OrbType == typeof(FrostOrb))
            {
                int passVal = 2 + focusAmount;
                SfxCmd.Play("event:/sfx/characters/defect/defect_frost_channel");
                await Trigger();
                await CreatureCmd.GainBlock(Owner.Creature, passVal, ValueProp.Unpowered, null);
                
                return;
            }
            else if(OrbType == typeof(DarkOrb))
            {
                int PassiveVal = 6 + focusAmount;
                darkorbTemp += PassiveVal;

                RefreshBadge(GetFocusAmount());
                await Trigger();

                return;
            }
            else if (OrbType == typeof(GlassOrb))
            {
                int currentDamage = glassorbTemp;
                if (currentDamage <= 0) return;

                var combatState = Owner.Creature.CombatState;
                var enemies = combatState.HittableEnemies.Where(e => e.IsHittable).ToList();
                if (enemies.Count == 0) return;

                SfxCmd.Play("event:/sfx/characters/defect/defect_glass_channel");

                await Trigger();
                await CreatureCmd.Damage(choiceContext, enemies, currentDamage, ValueProp.Unpowered, Owner.Creature);
                glassorbTemp = Math.Max(0, glassorbTemp - 1);
                RefreshBadge(GetFocusAmount());
                VisualNode.CallDeferred("set_idle");
                return;
            }


        }

        public async Task Trigger()//闪烁动画
        {
            Vector2 originalScale = VisualNode.Scale;
            Vector2 targetScale = originalScale * 1.5f;
            float duration = 0.1f;
            var scaleUp = VisualNode.CreateTween();
            scaleUp.TweenProperty(VisualNode, "scale", targetScale, duration)
                   .SetEase(Tween.EaseType.Out);
            await VisualNode.ToSignal(scaleUp, Tween.SignalName.Finished);
            if (VisualNode.IsInsideTree() && !VisualNode.IsQueuedForDeletion())
            {
                var scaleDown = VisualNode.CreateTween();
                scaleDown.TweenProperty(VisualNode, "scale", originalScale, duration * 2)
                         .SetEase(Tween.EaseType.In);
            }
        }


        public async Task Evoke(PlayerChoiceContext choiceContext) //激发
        {

            int focusAmount = 0;
            var focusPower = Owner.Creature.Powers.FirstOrDefault(p => p is FocusPower);
            if (focusPower != null)
                focusAmount = focusPower.Amount;

            if (OrbType == typeof(DefectOrb))
            {
                SfxCmd.Play("event:/sfx/characters/defect/defect_plasma_channel");
                VisualNode.CallDeferred("play_die", Depth + 4);
                float timesc = 1.6f / (Depth + 4);
                await Cmd.CustomScaledWait(timesc, timesc);
                await CardPileCmd.Draw(choiceContext, 1, Owner);
                foreach (var child in Children)
                    await child.Evoke(choiceContext);


            }
            else if (OrbType == typeof(IronCladOrb))
            {
                VisualNode.CallDeferred("play_die", Depth + 4);
                float timesc = 1.6f / (Depth + 4);
                await Cmd.CustomScaledWait(timesc, timesc);

                int EvokeVal = 2 + focusAmount;
                await PowerCmd.Apply<FlexPotionPower>(Owner.Creature, (int)EvokeVal, Owner.Creature, null);

                var Banned = new HashSet<string> { "Havoc", "Cascade" };
                var cardPool = ModelDb.CardPool<IroncladCardPool>();
                var allCards = cardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
                    .Where(x => !Banned.Contains(x.GetType().Name))
                    .ToList();
                if (allCards.Count == 0) return;
                var template = Owner.RunState.Rng.CombatCardGeneration.NextItem(allCards);
                var newCard = Owner.Creature.CombatState.CreateCard(template, Owner);
                newCard.ExhaustOnNextPlay = true;
                var enemies = Owner.Creature.CombatState.HittableEnemies.ToList();
                Creature? target = enemies.Count > 0 ? Owner.RunState.Rng.CombatTargets.NextItem(enemies) : null;
                await CardCmd.AutoPlay(choiceContext, newCard, target);


            }
            else if (OrbType == typeof(SilentOrb))
            {
                VisualNode.CallDeferred("play_die", Depth + 4);
                float timesc = 1.6f / (Depth + 4);
                await Cmd.CustomScaledWait(timesc, timesc);

                int EvokeVal = 1 + focusAmount;

                await PowerCmd.Apply<AnticipatePower>(Owner.Creature, EvokeVal, Owner.Creature, null);

                var Banned = new HashSet<string> { "MasterPlanner" };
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
            else if (OrbType == typeof(RegentOrb))
            {
                VisualNode.CallDeferred("play_die", Depth + 4);
                float timesc = 2.4f / (Depth + 4);
                await Cmd.CustomScaledWait(timesc, timesc);

                List<CardModel> cards =
                [
                    ModelDb.Card<Brave>().ToMutable(),
                    ModelDb.Card<Wise>().ToMutable()
                ];
                foreach (var c in cards) c.Owner = Owner;
                CardModel cardModel = await CardSelectCmd.FromChooseACardScreen(new BlockingPlayerChoiceContext(), cards, Owner);
                if (cardModel != null)
                {
                    await ((IChoosable)cardModel).OnChosen();
                }


            }
            else if (OrbType == typeof(NecrobinderOrb))
            {
                VisualNode.CallDeferred("play_die", Depth + 4);
                float timesc = 1.6f / (Depth + 4);
                await Cmd.CustomScaledWait(timesc, timesc);

                var combatState = Owner.Creature.CombatState;
                List<CardModel> list = new List<CardModel>();
                list.Add(combatState.CreateCard<Wisp>(Owner));
                await CardPileCmd.AddGeneratedCardsToCombat(list, PileType.Hand, addedByPlayer: true);

                var cardPool = ModelDb.CardPool<NecrobinderCardPool>();
                var allAttackCards = cardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint).ToList();
                if (allAttackCards.Count == 0) return;
                var template = Owner.RunState.Rng.CombatCardGeneration.NextItem(allAttackCards);
                var newCard = Owner.Creature.CombatState.CreateCard(template, Owner);
                newCard.ExhaustOnNextPlay = true;
                var enemies = Owner.Creature.CombatState.HittableEnemies.ToList();
                Creature? target = enemies.Count > 0 ? Owner.RunState.Rng.CombatTargets.NextItem(enemies) : null;

                await CardCmd.AutoPlay(choiceContext, newCard, target);

            }
            else if (OrbType == typeof(LightningOrb))
            {
                int evokeVal = 8 + focusAmount;
                IEnumerable<Creature> targets = await ApplyLightningDamage(evokeVal, null, choiceContext);

                // 触发钩子，适配雷霆
                await NotifyOrbEvoked(choiceContext, typeof(LightningOrb), targets);
            }
            else if (OrbType == typeof(FrostOrb))
            {
                int evokeVal = 5 + focusAmount;
                SfxCmd.Play("event:/sfx/characters/defect/defect_frost_channel");
                await CreatureCmd.GainBlock(Owner.Creature, evokeVal, ValueProp.Unpowered, null);
            }
            else if (OrbType == typeof(DarkOrb))
            {
                SfxCmd.Play("event:/sfx/characters/defect/defect_dark_channel");
                await ApplyDarkDamage(darkorbTemp, null, choiceContext);
            }
            else if (OrbType == typeof(GlassOrb))
            {
                int evokeDamage = glassorbTemp * 2;
                if (evokeDamage <= 0) return;

                var combatState = Owner.Creature.CombatState;
                var enemies = combatState.HittableEnemies.Where(e => e.IsHittable).ToList();
                if (enemies.Count == 0) return;

                SfxCmd.Play("event:/sfx/characters/defect/defect_glass_channel");

                await CreatureCmd.Damage(choiceContext, enemies, evokeDamage, ValueProp.Unpowered, Owner.Creature);
                return;
            }
            else if(OrbType == typeof(PlasmaOrb))
            {
                SfxCmd.Play("event:/sfx/characters/defect/defect_plasma_channel");
                await PlayerCmd.GainEnergy(2, Owner);
            }
        }

        private async Task NotifyOrbEvoked(PlayerChoiceContext choiceContext, Type orbType, IEnumerable<Creature> targets)//适配雷霆
        {
            if (Owner?.Creature?.CombatState == null) return;
            // 创建一个临时的可变球模型实例，用于钩子参数
            var canonicalOrb = ModelDb.GetById<OrbModel>(ModelDb.GetId(orbType));
            var mutableOrb = canonicalOrb.ToMutable();
            mutableOrb.Owner = Owner;
            await Hook.AfterOrbEvoked(choiceContext, Owner.Creature.CombatState, mutableOrb, targets);
        }

        private async Task<IEnumerable<Creature>> ApplyDarkDamage(decimal value, Creature? target, PlayerChoiceContext choiceContext)
        {

            var combatState = Owner.Creature.CombatState;
            IReadOnlyList<Creature> hittableEnemies = combatState.HittableEnemies;
            if (hittableEnemies.Count == 0)
            {
                return Array.Empty<Creature>();
            }
            SfxCmd.Play("event:/sfx/characters/defect/defect_dark_channel");
            Creature weakestEnemy = hittableEnemies.MinBy((Creature c) => c.CurrentHp);
            await CreatureCmd.Damage(choiceContext, weakestEnemy, value, ValueProp.Unpowered, Owner.Creature);

            IEnumerable < Creature > targets = new[] { weakestEnemy }; 
            return targets;
        }

        private async Task<IEnumerable<Creature>> ApplyLightningDamage(decimal value, Creature? target, PlayerChoiceContext choiceContext)
        {

            var combatState = Owner.Creature.CombatState;
            List<Creature> list = (from e in combatState.GetOpponentsOf(Owner.Creature)
                                   where e.IsHittable
                                   select e).ToList();
            if (list.Count == 0)
            {
                return Array.Empty<Creature>();
            }
            IReadOnlyList<Creature> targets = new[] { target ?? Owner.RunState.Rng.CombatTargets.NextItem(list) };
            foreach (Creature item in targets)
            {
                VfxCmd.PlayOnCreature(item, "vfx/vfx_attack_lightning");
            }
            SfxCmd.Play("event:/sfx/characters/defect/defect_lightning_evoke");
            await CreatureCmd.Damage(choiceContext, targets, value, ValueProp.Unpowered, Owner.Creature);
            return targets;
        }


        
        public void Layout(float radius) //递归布局
        {
            int count = Children.Count;
            if (count == 0) return;

            float startOffset = 125f;
            float step = startOffset / (MaxChildren - 1);
            float currentOffset = startOffset;

            for (int i = 0; i < count; i++)
            {
                float angleRad = Mathf.DegToRad(-25f - currentOffset);
                Vector2 pos =  new Vector2(-Mathf.Cos(angleRad), Mathf.Sin(angleRad)) * radius;
                Children[i].TargetPosition = pos;
                Children[i].Layout(radius);
                currentOffset -= step;
            }
        }

        public async Task AddChildMiniOrb(MiniOrb newChild, PlayerChoiceContext choiceContext)//添加新球
        {
            if (!CanHaveChildren)
                throw new InvalidOperationException($"{OrbType.Name} cannot have children.");



            if (Children.Count >= MaxChildren) //溢出
            {
                var firstChild = Children[0];
                await firstChild.Evoke(choiceContext);

                if (GodotObject.IsInstanceValid(firstChild.VisualNode) && firstChild.VisualNode.IsInsideTree())
                {
                    var fadeOutTween = VisualNode.CreateTween();
                    fadeOutTween.TweenProperty(firstChild.VisualNode, "modulate:a", 0f, 0.2f)
                                .SetTrans(Tween.TransitionType.Quad);
                    await VisualNode.ToSignal(fadeOutTween, Tween.SignalName.Finished).AsTask();
                }

                Children.RemoveAt(0);
                if (firstChild.VisualNode != null && GodotObject.IsInstanceValid(firstChild.VisualNode))
                {
                    VisualNode.RemoveChild(firstChild.VisualNode);
                    firstChild.VisualNode.QueueFree();
                    GlobalBadgeUpdater.Unregister(firstChild);
                }

                Layout(90);


                await AnimateLayoutToTargets();
            }

            newChild.VisualNode.Scale = Vector2.Zero;
            Children.Add(newChild);
            VisualNode.AddChild(newChild.VisualNode);
            Layout(90);
            newChild.VisualNode.Position = newChild.TargetPosition;
            SfxCmd.Play("event:/sfx/characters/defect/defect_plasma_channel");


            await AnimateLayoutNewChild(newChild);
            AddOrbChanneledHistory(newChild.OrbType);
            newChild.VisualNode.CallDeferred("set_idle");
        }

        public Vector2 TargetPosition { get; set; }
        private async Task AnimateLayoutToTargets()// 并行移动子球动画
        {
            var moveTasks = new List<Task>();
            for (int i = 0; i < Children.Count; i++)
            {
                var orb = Children[i];
                var targetPos = orb.TargetPosition;

                var tween = orb.VisualNode.CreateTween();
                tween.TweenProperty(orb.VisualNode, "position", targetPos, 0.5f)
                     .SetTrans(Tween.TransitionType.Back);
                moveTasks.Add(VisualNode.ToSignal(tween, Tween.SignalName.Finished).AsTask());
            }
            await Task.WhenAll(moveTasks);
        }
        public async Task AnimateLayoutToTargetsRescursive()
        {
            AnimateLayoutToTargets();
            
            foreach (var child in this.Children)
            {
                await Cmd.CustomScaledWait(.2f, .2f);
                child.AnimateLayoutToTargetsRescursive();
                
            }
        }

        public void SetIdleRescursive()
        {
            VisualNode.CallDeferred("set_idle");
            AddOrbChanneledHistory(OrbType);
            foreach (var child in this.Children)
            {
                child.SetIdleRescursive();

            }
        }


        private async Task AnimateLayoutNewChild(MiniOrb newChild) //生成新球缩放动画
        {
            var scaleTween = newChild.VisualNode.CreateTween();
            scaleTween.TweenProperty(newChild.VisualNode, "scale", Vector2.One * 0.43f, 0.4f)
                        .SetTrans(Tween.TransitionType.Back);
            await VisualNode.ToSignal(scaleTween, Tween.SignalName.Finished).AsTask();
        }

        public void RemoveChildMiniOrb(MiniOrb child)
        {
            Children.Remove(child);
            child.VisualNode.QueueFree();
        }

        private Label? _badgeLabel;

        private bool ShouldShowBadge =>
            OrbType != typeof(PlasmaOrb) &&
            OrbType != typeof(DefectOrb);

        private int GetFocusAmount()
        {
            var focusPower = Owner.Creature.GetPower<FocusPower>();
            return focusPower?.Amount ?? 0;
        }

        private int GetBadgeValue(int focus)//获取显示数值
        {
            int focusAmount = focus;

            if (OrbType == typeof(LightningOrb)) return 3 + focusAmount;
            if (OrbType == typeof(FrostOrb)) return 2 + focusAmount;
            if (OrbType == typeof(IronCladOrb)) return 2 + focusAmount;
            if (OrbType == typeof(SilentOrb)) return 1 + focusAmount;
            if (OrbType == typeof(RegentOrb)) return 3 + focusAmount;
            if (OrbType == typeof(NecrobinderOrb)) return 2 + focusAmount;
            if (OrbType == typeof(DarkOrb)) return darkorbTemp;
            if (OrbType == typeof(GlassOrb)) return glassorbTemp;

            return -1;
        }

        private void EnsureBadge()
        {
            if (_badgeLabel != null || VisualNode == null)
                return;

            _badgeLabel = new Label
            {
                Name = "OrbBadge",
                MouseFilter = Control.MouseFilterEnum.Ignore,
                ZIndex = 1,
                Position = new Vector2(-25, 0),
                Size = new Vector2(48, 20),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom
            };

            _badgeLabel.AddThemeFontSizeOverride("font_size", 32);
            _badgeLabel.AddThemeColorOverride("font_color", Colors.White);

            _badgeLabel.AddThemeColorOverride("font_outline_color", Colors.Black);
            _badgeLabel.AddThemeConstantOverride("outline_size", 5);
            VisualNode.AddChild(_badgeLabel);
        }

        public void RefreshBadge(int focus)//修改数值
        {
            EnsureBadge();
            if (_badgeLabel == null)
                return;

            if (!ShouldShowBadge)
            {
                _badgeLabel.Visible = false;
                return;
            }

            int value = GetBadgeValue(focus);

            GD.Print(GetFocusAmount(), focus);
            _badgeLabel.Text = value.ToString();
            _badgeLabel.Visible = true;
        }

        public void RefreshBadgesRecursive(int focus)//递归修改数值
        {
            RefreshBadge(focus);
            foreach (var child in Children)
                child.RefreshBadgesRecursive(focus);
        }
        private void AddOrbChanneledHistory(Type orbType) //用于电流相生计数
        {
            if (Owner?.Creature?.CombatState == null) return;
            if (orbType == typeof(LightningOrb) ||
                orbType == typeof(FrostOrb) ||
                orbType == typeof(DarkOrb) ||
                orbType == typeof(PlasmaOrb) ||
                orbType == typeof(GlassOrb))
            {
                var canonicalOrb = ModelDb.GetById<OrbModel>(ModelDb.GetId(orbType));
                var mutableOrb = canonicalOrb.ToMutable();
                mutableOrb.Owner = Owner;
                CombatManager.Instance.History.OrbChanneled(Owner.Creature.CombatState, mutableOrb);
            }
        }


        public MiniOrb DeepClone()
        {
            var clone = new MiniOrb(this.OrbType, this.Owner, this.Depth);
            clone.darkorbTemp = this.darkorbTemp;
            clone.glassorbTemp = this.glassorbTemp;
            foreach (var child in this.Children)
            {
                var childClone = child.DeepClone();
                clone.Children.Add(childClone);
                clone.VisualNode.AddChild(childClone.VisualNode);
                
            }
            return clone;
        }



    }
}