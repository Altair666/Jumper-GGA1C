using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GGA1C.Sync.Templates;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
    private enum LayerMove { Front, Up, Down, Back }

    private bool CanMoveLayers(bool up)
    {
        if (Model is null || Busy || SelectedIndexes.Count == 0) return false;
        var selected = false;
        foreach (var shape in up ? Model.Shapes.AsEnumerable().Reverse() : Model.Shapes)
        {
            if (SelectedIndexes.Contains(shape.Index)) selected = true;
            else if (selected) return true;
        }
        return false;
    }

    private Task MoveLayersAsync(LayerMove move)
    {
        if (Model is null || !CanMoveLayers(move is LayerMove.Front or LayerMove.Up)) return Task.CompletedTask;
        var order = Model.Shapes.Select(s => s.Index).ToList();
        var selected = SelectedIndexes.ToHashSet();
        if (move == LayerMove.Front)
            order = order.OrderByDescending(selected.Contains).ToList();
        else if (move == LayerMove.Back)
            order = order.OrderBy(selected.Contains).ToList();
        else
        {
            var step = move == LayerMove.Up ? 1 : -1;
            for (int i = step == 1 ? 1 : order.Count - 2; i >= 0 && i < order.Count; i += step)
            {
                int next = i - step;
                if (selected.Contains(order[i]) && !selected.Contains(order[next]))
                    (order[i], order[next]) = (order[next], order[i]);
            }
        }
        return SaveArrangementAsync(order, null, false);
    }

    private bool CanGroup => !Busy && Model is { } model && model.Shapes.Where(s => SelectedIndexes.Contains(s.Index))
        .Select(s => s.RootGroupId > 0 ? s.RootGroupId : -1 - s.Index).Distinct().Skip(1).Any();

    private bool CanUngroup => !Busy && Model?.Shapes.Any(s => s.RootGroupId > 0 && SelectedIndexes.Contains(s.Index)) == true;

    private Task GroupSelectionAsync(bool ungroup) => (ungroup ? CanUngroup : CanGroup)
        ? SaveArrangementAsync(null, [.. SelectedIndexes], ungroup) : Task.CompletedTask;

    private async Task SaveArrangementAsync(List<int>? order, List<int>? groupSelection, bool ungroup)
    {
        if (Model is null) return;
        Busy = true;
        try
        {
            var saved = await EditorService.SaveAsync(new TemplateEditorChangesDto
            {
                TemplateId = Model.TemplateId, ExpectedFileHash = Model.FileHash, ShapeOrder = order,
                GroupSelection = groupSelection, Ungroup = ungroup,
            });
            var indexes = (order ?? Model.Shapes.Select(s => s.Index).ToList()).Select((before, after) => (before, after))
                .ToDictionary(x => x.before, x => x.after);
            AdoptStructuralChange(saved, indexes);
            SelectedIndexes = SelectedIndexes.Select(i => indexes[i]).ToList();
            if (SelectedIndex is { } selected) SelectedIndex = indexes[selected];
        }
        catch (Exception ex) { await Notify.Error(ex.Message); }
        finally { Busy = false; }
    }

    private void ShiftGroup(IEnumerable<int> indexes, float dx, float dy)
    {
        if (Model is not { } model) return;
        var shapes = indexes.Select(i => model.Shapes[i]).ToArray();
        if (shapes.Length == 0 || shapes.Any(s => s.Locked)) return;
        if (shapes.Any(s => !CanPlace(s, s.X + dx, s.Y))) dx = 0;
        if (shapes.Any(s => !CanPlace(s, s.X, s.Y + dy))) dy = 0;
        foreach (var shape in shapes)
        {
            shape.X += dx;
            shape.Y += dy;
        }
    }

    private int[] GroupSelectionFor(int index)
    {
        if (Model is { } model && model.Shapes[index].RootGroupId is > 0 and var id)
            return model.Shapes.Where(s => s.RootGroupId == id).Select(s => s.Index).ToArray();
        return [index];
    }
}
