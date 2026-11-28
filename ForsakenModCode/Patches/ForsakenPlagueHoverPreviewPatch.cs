using ForsakenMod.ForsakenModCode.Cards;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;

namespace ForsakenMod.ForsakenModCode.Patches;

internal static class ForsakenPlagueHoverPreviewPatch
{
    private const float ViewportMargin = 16f;
    private const float PreviewGap = 8f;
    private const int Columns = 2;
    private static readonly StringName GridLayout = "forsaken_plague_preview_grid";

    [HarmonyPatch(typeof(NHoverTipSet), nameof(NHoverTipSet.CreateAndShow),
        typeof(Control), typeof(IEnumerable<IHoverTip>), typeof(HoverTipAlignment))]
    private static class FilterCombatPreviews
    {
        private static void Prefix(Control owner, ref IEnumerable<IHoverTip> hoverTips)
        {
            if (!CombatManager.Instance.IsInProgress || owner is not (NCardHolder or NInspectCardScreen))
            {
                return;
            }

            // Card inspection is a separate screen. The underlying Deck View stays open while inspecting.
            if (NCapstoneContainer.Instance?.CurrentCapstoneScreen is NDeckViewScreen deckView &&
                (owner is NInspectCardScreen || deckView.IsAncestorOf(owner)))
            {
                return;
            }

            hoverTips = hoverTips.Where(tip => tip is not CardHoverTip { Card: PlagueCard });
        }
    }

    [HarmonyPatch(typeof(NHoverTipCardContainer), nameof(NHoverTipCardContainer.LayoutResizeAndReposition))]
    private static class WrapPreviews
    {
        private static void Postfix(
            NHoverTipCardContainer __instance, Vector2 globalStartLocation, HoverTipAlignment alignment)
        {
            var previews = __instance.GetChildren().OfType<Control>().ToArray();
            if (previews.Length < 4 ||
                previews.Count(preview => preview.GetNodeOrNull<NCard>("%Card")?.Model is PlagueCard) < 4)
            {
                return;
            }

            Vector2 viewportSize = __instance.GetViewportRect().Size;
            Vector2 available = viewportSize - Vector2.One * (2 * ViewportMargin);
            // Vanilla has already measured the full column.
            if (available.X <= 0 || available.Y <= 0 || __instance.Size.Y <= available.Y)
            {
                if (__instance.HasMeta(GridLayout))
                {
                    __instance.RemoveMeta(GridLayout);
                    foreach (Control preview in previews)
                    {
                        preview.Scale = Vector2.One;
                    }
                }
                return;
            }

            int rows = (previews.Length + Columns - 1) / Columns;
            Vector2 cellSize = new(previews.Max(preview => preview.Size.X), previews.Max(preview => preview.Size.Y));
            Vector2 step = cellSize + Vector2.One * PreviewGap;
            Vector2 gridSize = step * new Vector2(Columns, rows) - Vector2.One * PreviewGap;
            float scale = Mathf.Min(1f, Mathf.Min(available.X / gridSize.X, available.Y / gridSize.Y));

            for (int index = 0; index < previews.Length; index++)
            {
                Control preview = previews[index];
                preview.PivotOffset = Vector2.Zero;
                preview.Scale = Vector2.One * scale;
                preview.Position = new Vector2(index % Columns, index / Columns) * step * scale;
            }

            __instance.Size = gridSize * scale;
            Vector2 position = alignment == HoverTipAlignment.Left
                ? globalStartLocation - Vector2.Right * __instance.Size.X
                : globalStartLocation;
            // When the owner is near a side of the screen, use the space above it if the grid fits.
            if (position.X < ViewportMargin || position.X + __instance.Size.X > viewportSize.X - ViewportMargin)
            {
                float aboveOwner = globalStartLocation.Y - __instance.Size.Y - PreviewGap;
                if (aboveOwner >= ViewportMargin)
                {
                    position.Y = aboveOwner;
                }
            }
            __instance.GlobalPosition = position;
            __instance.SetMeta(GridLayout, true);
            ClampToViewport(__instance, viewportSize);
        }
    }

    [HarmonyPatch(typeof(NHoverTipSet), "CorrectHorizontalOverflow")]
    private static class KeepPreviewsOnScreen
    {
        private static void Postfix(NHoverTipCardContainer ____cardHoverTipContainer)
        {
            if (____cardHoverTipContainer.HasMeta(GridLayout))
            {
                ClampToViewport(____cardHoverTipContainer, ____cardHoverTipContainer.GetViewportRect().Size);
            }
        }
    }

    private static void ClampToViewport(NHoverTipCardContainer container, Vector2 viewportSize)
    {
        Vector2 position = container.GlobalPosition;
        Vector2 limit = viewportSize - container.Size - Vector2.One * ViewportMargin;
        container.GlobalPosition = new Vector2(
            Mathf.Clamp(position.X, ViewportMargin, Mathf.Max(ViewportMargin, limit.X)),
            Mathf.Clamp(position.Y, ViewportMargin, Mathf.Max(ViewportMargin, limit.Y)));
    }
}
