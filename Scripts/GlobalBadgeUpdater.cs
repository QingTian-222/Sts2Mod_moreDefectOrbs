using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Cards;
using moreDefectOrbs;

public static class GlobalBadgeUpdater
{
    private static List<MiniOrb> _allOrbs = new List<MiniOrb>();

    public static void Register(MiniOrb orb)
    {
        if (!_allOrbs.Contains(orb))
            _allOrbs.Add(orb);
    }

    public static void Unregister(MiniOrb orb)
    {
        _allOrbs.Remove(orb);
    }

    public static int GetTotalOrbCount(Player player)
    {
        for (int i = _allOrbs.Count - 1; i >= 0; i--)
        {
            var orb = _allOrbs[i];
            if (orb == null || orb.VisualNode == null || !GodotObject.IsInstanceValid(orb.VisualNode) || orb.VisualNode.IsQueuedForDeletion())
            {
                _allOrbs.RemoveAt(i);
                continue;
            }
        }

        if (player?.PlayerCombatState?.OrbQueue == null)
            return 0;


        int queueCount = player.PlayerCombatState.OrbQueue.Orbs.Count;
        int defectCount = player.PlayerCombatState.OrbQueue.Orbs.OfType<DefectOrb>().Count();
        int totalMiniOrbs = _allOrbs.Count;


        return queueCount + (totalMiniOrbs - defectCount);
    }
    public static IEnumerable<Type> GetAllMiniOrbTypes()
    {
        // 去重
        return _allOrbs.Select(orb => orb.OrbType).Distinct();
    }
    public static int GetTotalMiniOrbCount(Player player)
    {
        for (int i = _allOrbs.Count - 1; i >= 0; i--)
        {
            var orb = _allOrbs[i];
            if (orb == null || orb.VisualNode == null || !GodotObject.IsInstanceValid(orb.VisualNode) || orb.VisualNode.IsQueuedForDeletion())
            {
                _allOrbs.RemoveAt(i);
                continue;
            }
        }

        if (player?.PlayerCombatState?.OrbQueue == null)
            return 0;


        int queueCount = player.PlayerCombatState.OrbQueue.Orbs.Count;
        int defectCount = player.PlayerCombatState.OrbQueue.Orbs.OfType<DefectOrb>().Count();
        int totalMiniOrbs = _allOrbs.Count;


        return (totalMiniOrbs - defectCount);
    }




    public static IEnumerable<MiniOrb> GetMiniOrbsOfType<T>()
    {
        for (int i = _allOrbs.Count - 1; i >= 0; i--)
        {
            var orb = _allOrbs[i];
            if (orb == null || orb.VisualNode == null || !GodotObject.IsInstanceValid(orb.VisualNode) || orb.VisualNode.IsQueuedForDeletion())
            {
                _allOrbs.RemoveAt(i);
                continue;
            }
        }


        return _allOrbs.Where(orb => orb.OrbType == typeof(T));
    }
    public static void RefreshAll(int focus)
    {

        for (int i = _allOrbs.Count - 1; i >= 0; i--)
        {
            var orb = _allOrbs[i];
            if (orb == null || orb.VisualNode == null || !GodotObject.IsInstanceValid(orb.VisualNode) || orb.VisualNode.IsQueuedForDeletion())
            {
                _allOrbs.RemoveAt(i);
                continue;
            }
            orb.RefreshBadge(focus);
        }
    }
}