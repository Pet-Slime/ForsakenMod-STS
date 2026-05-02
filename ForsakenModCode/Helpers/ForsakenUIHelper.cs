using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class ForsakenUIHelper
{
    private static Control? _uiRoot;
    private static Label? _virulentLabel;
    private static Label? _corpseLabel;
    private static TextureRect? _virulentIcon;
    private static TextureRect? _corpseIcon;

    private static int _lastVirulent = -1;
    private static int _lastCorpse = -1;

    private static readonly Dictionary<Control, Tween> _activeTweens = new();

    // ------------------
    // INIT
    // ------------------
    public static void Init(Control root)
    {
        _uiRoot = root;

        _virulentLabel = FindNode<Label>(root, "VirulentLabel");
        _corpseLabel   = FindNode<Label>(root, "CorpseLabel");

        _virulentIcon  = FindNode<TextureRect>(root, "VirulentIcon");
        _corpseIcon    = FindNode<TextureRect>(root, "CorpseIcon");

        // CRITICAL: reset scale on init
        ResetScale(_virulentIcon);
        ResetScale(_corpseIcon);

        _lastVirulent = -1;
        _lastCorpse = -1;
    }

    private static T? FindNode<T>(Node root, string name) where T : Node
    {
        foreach (var child in root.GetChildren())
        {
            if (child is T t && child.Name == name)
                return t;

            var result = FindNode<T>(child, name);
            if (result != null)
                return result;
        }

        return null;
    }

    private static void ResetScale(Control? node)
    {
        if (node != null)
            node.Scale = Vector2.One;
    }

    // ------------------
    // SMART REFRESH
    // ------------------
    public static void Refresh(Player player)
    {
        if (_virulentLabel == null || _corpseLabel == null)
            return;

        int virulent = ForsakenResourceHelper.GetVirulentCount(player);
        int corpse   = ForsakenResourceHelper.GetCorpseTotal(player);

        bool virulentIncreased = virulent > _lastVirulent;
        bool corpseIncreased   = corpse > _lastCorpse;

        if (virulent == _lastVirulent && corpse == _lastCorpse)
            return;

        _lastVirulent = virulent;
        _lastCorpse   = corpse;

        _virulentLabel.Text = virulent.ToString();
        _corpseLabel.Text   = corpse.ToString();

        if (virulentIncreased && _virulentIcon != null)
            Pop(_virulentIcon);

        if (corpseIncreased && _corpseIcon != null)
            Pop(_corpseIcon);
    }

    // ------------------
    // POP ANIMATION (robust)
    // ------------------
    private static void Pop(Control node)
    {
        // kill existing tween
        if (_activeTweens.TryGetValue(node, out var existing))
        {
            existing.Kill();
            _activeTweens.Remove(node);
        }

        // always start clean
        node.Scale = Vector2.One;

        var tween = node.CreateTween();
        _activeTweens[node] = tween;

        tween.TweenProperty(node, "scale", new Vector2(1.2f, 1.2f), 0.08f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);

        tween.TweenProperty(node, "scale", Vector2.One, 0.1f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.In);

        // DO NOT rely on Finished event
        // Instead ensure final value explicitly after delay
        tween.TweenCallback(Callable.From(() =>
        {
            node.Scale = Vector2.One;
            _activeTweens.Remove(node);
        }));
    }

    // ------------------
    // CLEANUP
    // ------------------
    public static void Clear()
    {
        _uiRoot = null;
        _virulentLabel = null;
        _corpseLabel = null;
        _virulentIcon = null;
        _corpseIcon = null;

        _lastVirulent = -1;
        _lastCorpse = -1;

        _activeTweens.Clear();
    }
}