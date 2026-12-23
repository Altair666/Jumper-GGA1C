using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public sealed partial class EzpxEditor
{
    /// <summary>Порядок исходных индексов сверху вниз. Индекс 0 — верхний слой GoLabel.</summary>
    public void ReorderShapes(IReadOnlyList<int> order)
    {
        var shapes = Template.Label.Shapes;
        if (order.Count != shapes.Count || order.Any(i => i < 0 || i >= shapes.Count)
            || order.Distinct().Count() != shapes.Count)
            throw new InvalidOperationException("Порядок слоёв должен содержать все объекты ровно по одному разу.");
        if (order.SequenceEqual(Enumerable.Range(0, shapes.Count))) return;

        // Отвязываем элементы, чтобы они не клонировались. Остальные узлы XML остаются на месте.
        var sorted = order.Select(i => shapes[i]).ToArray();
        var slots = shapes.Select(shape =>
        {
            var marker = new XComment("layer");
            shape.Element!.ReplaceWith(marker);
            return marker;
        }).ToArray();
        for (int i = 0; i < slots.Length; i++) slots[i].ReplaceWith(sorted[i].Element!);
        shapes.Clear();
        shapes.AddRange(sorted);
    }

    private XElement LabelElement => _root.Element("Label")!;

    private static int ReadGroupId(XElement? element, string key) =>
        int.TryParse((string?)element?.Element(key), out var id) ? Math.Max(0, id) : 0;

    private IEnumerable<XElement> GroupItems => LabelElement.Element("GroupList")?.Elements("GroupItem") ?? [];

    public int[] RootGroupIds()
    {
        var roots = GroupItems.GroupBy(e => ReadGroupId(e, "GroupID")).Where(g => g.Key > 0 && g.Count() == 1)
            .ToDictionary(g => g.Key, g => ReadGroupId(g.Single(), "RootGroupID"));
        return Template.Label.Shapes.Select(shape =>
        {
            var id = ReadGroupId(shape.Element, "GroupID");
            return roots.TryGetValue(id, out var root) ? root == 0 ? id : root : 0;
        }).ToArray();
    }

    public void ArrangeGroups(IReadOnlyList<int> selection, bool ungroup)
    {
        var shapes = Template.Label.Shapes;
        if (selection.Count == 0 || selection.Any(i => i < 0 || i >= shapes.Count))
            throw new InvalidOperationException("Выберите объекты для группировки.");
        var roots = RootGroupIds();
        var selectedGroups = selection.Select(i => roots[i]).Where(id => id > 0).ToHashSet();
        var direct = selection.Where(i => roots[i] == 0).Distinct().ToArray();
        var items = GroupItems.ToLookup(e => ReadGroupId(e, "GroupID"));
        if (items.Any(g => g.Key == 0 || g.Count() != 1)
            || direct.Any(i => ReadGroupId(shapes[i].Element, "GroupID") != 0)
            || selectedGroups.Any(id => !items.Contains(id) || ReadGroupId(items[id].Single(), "ParentGroupID") != 0))
            throw new InvalidOperationException("В файле повреждены связи групп.");

        if (!ungroup)
        {
            if (selectedGroups.Count + direct.Length < 2) return;
            var max = items.Select(g => g.Key).Concat(shapes.Select(s => ReadGroupId(s.Element, "GroupID"))).Max();
            if (max == int.MaxValue) throw new InvalidOperationException("Не удалось выделить номер группы.");
            var newId = max + 1;
            if (LabelElement.Element("GroupList") is not { } list)
            {
                list = new XElement("GroupList");
                LabelElement.Add(list);
            }
            list.Add(new XElement("GroupItem", new XElement("GroupID", newId),
                new XElement("ParentGroupID", 0), new XElement("RootGroupID", 0)));
            foreach (var group in GroupItems.Where(e => selectedGroups.Contains(ReadGroupId(e, "RootGroupID"))).ToArray())
                group.SetElementValue("RootGroupID", newId);
            foreach (var root in selectedGroups)
            {
                var group = items[root].Single();
                group.SetElementValue("ParentGroupID", newId);
                group.SetElementValue("RootGroupID", newId);
            }
            foreach (var index in direct) shapes[index].Element!.SetElementValue("GroupID", newId);
            return;
        }

        var descendants = GroupItems.Where(e => selectedGroups.Contains(ReadGroupId(e, "RootGroupID")))
            .Select(e => (Element: e, NewRoot: FindChildRoot(e))).ToArray();
        foreach (var (group, childRoot) in descendants)
        {
            var isChild = ReadGroupId(group, "GroupID") == childRoot;
            if (isChild) group.SetElementValue("ParentGroupID", 0);
            group.SetElementValue("RootGroupID", isChild ? 0 : childRoot);
        }
        foreach (var shape in shapes.Where(s => selectedGroups.Contains(ReadGroupId(s.Element, "GroupID"))))
        {
            shape.Element!.SetElementValue("GroupID", 0);
            shape.Element!.SetElementValue("GroupSelected", false);
        }
        foreach (var root in selectedGroups) items[root].Single().Remove();

        int FindChildRoot(XElement element)
        {
            var root = ReadGroupId(element, "RootGroupID");
            var visited = new HashSet<int>();
            while (visited.Add(ReadGroupId(element, "GroupID")))
            {
                var parent = ReadGroupId(element, "ParentGroupID");
                if (parent == root) return ReadGroupId(element, "GroupID");
                if (!items.Contains(parent)) break;
                element = items[parent].Single();
            }
            throw new InvalidOperationException("В файле повреждены связи вложенных групп.");
        }
    }
}
