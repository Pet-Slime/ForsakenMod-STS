using Godot;
using MegaCrit.Sts2.Core.Entities.Players;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class ForsakenUIHelper
{
    private static Control? _uiRoot;

    private static Label? _virulentDiscardLabel;
    private static Label? _virulentDrawLabel;

    private static int _lastDiscard = -1;
    private static int _lastDraw = -1;

    // ------------------
    // INIT
    // ------------------
    public static void Init(Control root)
    {
        _uiRoot = root;

        GD.Print("[UI] Init called");

        _virulentDiscardLabel = FindNode<Label>(root, "VirulentDiscardLabel");
        _virulentDrawLabel    = FindNode<Label>(root, "VirulentDrawLabel");

        GD.Print($"[UI] DiscardLabel found? {_virulentDiscardLabel != null}");
        GD.Print($"[UI] DrawLabel found? {_virulentDrawLabel != null}");

        _lastDiscard = -1;
        _lastDraw = -1;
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

    private static bool IsValid(Node? node)
    {
        return node != null && GodotObject.IsInstanceValid(node);
    }

    // ------------------
    // REFRESH
    // ------------------
    public static void Refresh(Player player)
    {
        if (_uiRoot == null || !GodotObject.IsInstanceValid(_uiRoot))
            return;

        // ------------------
        // REBIND IF NEEDED
        // ------------------
        if (!IsValid(_virulentDiscardLabel))
        {
            _virulentDiscardLabel = FindNode<Label>(_uiRoot, "VirulentDiscardLabel");
            if (!IsValid(_virulentDiscardLabel))
                return;
        }

        if (!IsValid(_virulentDrawLabel))
        {
            _virulentDrawLabel = FindNode<Label>(_uiRoot, "VirulentDrawLabel");
            if (!IsValid(_virulentDrawLabel))
                return;
        }

        // ------------------
        // VALUES
        // ------------------
        int discard = ForsakenResourceHelper.GetVirulentCount(player);
        int draw    = ForsakenResourceHelper.GetVirulentDrawCount(player);

        // ------------------
        // UPDATE DISCARD
        // ------------------
        if (discard != _lastDiscard)
        {
            _lastDiscard = discard;
            _virulentDiscardLabel!.Text = discard.ToString();
        }

        // ------------------
        // UPDATE DRAW
        // ------------------
        if (draw != _lastDraw)
        {
            _lastDraw = draw;
            _virulentDrawLabel!.Text = draw.ToString();
        }
    }

    // ------------------
    // CLEANUP
    // ------------------
    public static void Clear()
    {
        _uiRoot = null;

        _virulentDiscardLabel = null;
        _virulentDrawLabel = null;

        _lastDiscard = -1;
        _lastDraw = -1;
    }
}