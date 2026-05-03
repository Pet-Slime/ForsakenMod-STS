using Godot;
using MegaCrit.Sts2.Core.Entities.Players;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class ForsakenUIHelper
{
    private static Control? _uiRoot;
    private static Label? _virulentLabel;
    private static Label? _corpseLabel;

    private static int _lastVirulent = -1;
    private static int _lastCorpse = -1;

    // ------------------
    // INIT
    // ------------------
    public static void Init(Control root)
    {
        _uiRoot = root;

        _virulentLabel = FindNode<Label>(root, "VirulentLabel");
        _corpseLabel   = FindNode<Label>(root, "CorpseLabel");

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

    // ------------------
    // SAFE CHECK
    // ------------------
    private static bool IsValid(Node? node)
    {
        return node != null && GodotObject.IsInstanceValid(node);
    }

    // ------------------
    // SMART REFRESH (SAFE)
    // ------------------
    public static void Refresh(Player player)
    {
        if (_uiRoot == null || !GodotObject.IsInstanceValid(_uiRoot))
            return;

        // 🔥 Rebind if labels got destroyed
        if (!IsValid(_virulentLabel) || !IsValid(_corpseLabel))
        {
            _virulentLabel = FindNode<Label>(_uiRoot, "VirulentLabel");
            _corpseLabel   = FindNode<Label>(_uiRoot, "CorpseLabel");

            if (!IsValid(_virulentLabel) || !IsValid(_corpseLabel))
                return;
        }

        int virulent = ForsakenResourceHelper.GetVirulentCount(player);
        int corpse   = ForsakenResourceHelper.GetCorpseTotal(player);

        if (virulent == _lastVirulent && corpse == _lastCorpse)
            return;

        _lastVirulent = virulent;
        _lastCorpse   = corpse;

        _virulentLabel!.Text = virulent.ToString();
        _corpseLabel!.Text   = corpse.ToString();
    }

    // ------------------
    // CLEANUP
    // ------------------
    public static void Clear()
    {
        _uiRoot = null;
        _virulentLabel = null;
        _corpseLabel = null;

        _lastVirulent = -1;
        _lastCorpse = -1;
    }
}