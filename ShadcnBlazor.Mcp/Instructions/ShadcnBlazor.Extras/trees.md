---
title: Tree
description: Hierarchical tree of expandable nodes with connector lines, folder/file icons, single or multi selection and animated expand/collapse.
tags: [tree, treeview, hierarchy, file-tree, explorer, nested, expandable]
---

# Tree

The Tree renders a hierarchy of expandable nodes, such as a project explorer, a category list or nested settings. `Tree` is the `role="tree"` container and holds the state: the expanded node ids (its value) and the selected node ids. Its children are the root `TreeNode`s. Each node has a `TreeNodeTrigger` row (with a `TreeExpander` chevron, a `TreeIcon` and a `TreeLabel`) and an optional `TreeNodeContent` with the child nodes. A node counts as having children as soon as it contains a `TreeNodeContent`; you never pass that flag yourself. Connector lines are drawn from each node's `Level` and `IsLast`, so set both when rendering nodes. Clicking a row selects it and, if it has children, toggles it. Clicking the chevron only toggles it.

## Usage

No service registration is needed; add the using and compose the components.

```razor
@using ShadcnBlazor.Extras.Trees

<Tree DefaultValue="@(["MyApp"])">
    <TreeNode NodeId="MyApp" Level="0" IsLast>
        <TreeNodeTrigger>
            <TreeExpander/>
            <TreeIcon/>
            <TreeLabel>MyApp</TreeLabel>
        </TreeNodeTrigger>
        <TreeNodeContent>
            <TreeNode NodeId="MyApp/Program.cs" Level="1">
                <TreeNodeTrigger>
                    <TreeExpander/>
                    <TreeIcon/>
                    <TreeLabel>Program.cs</TreeLabel>
                </TreeNodeTrigger>
            </TreeNode>
            <TreeNode NodeId="MyApp/MyApp.csproj" Level="1" IsLast>
                <TreeNodeTrigger>
                    <TreeExpander/>
                    <TreeIcon/>
                    <TreeLabel>MyApp.csproj</TreeLabel>
                </TreeNodeTrigger>
            </TreeNode>
        </TreeNodeContent>
    </TreeNode>
</Tree>
```

## Parameters

Every component inherits `ClassName` (extra Tailwind classes, merged with the built-in ones via `Cn`) and `Props` (`[Parameter(CaptureUnmatchedValues = true)]` attributes) from `ShadcnBase`. The tables below list each component's own `[Parameter]` properties. `Tree`, `TreeNode`, `TreeNodeTrigger`, `TreeExpander`, `TreeIcon` and `TreeLabel` apply `Props` to their root element. `TreeNodeContent` applies them to the inner element that holds the children.

### Tree

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment` | — | The root `TreeNode`s. Rendered inside a `role="tree"` element with `p-2` padding that fades in on first render. |
| `DefaultValue` | `string[]?` | `null` | Ids of the nodes that are expanded initially. Read once in `OnInitialized` into `Value`. |
| `ValueChanged` | `EventCallback<string[]>` | — | Invoked with the new `Value` every time a node is expanded or collapsed. |
| `ShowLines` | `bool` | `true` | Draws the connector lines between parent and child nodes. |
| `ShowIcons` | `bool` | `true` | When `false`, `TreeIcon` renders nothing. |
| `Selectable` | `bool` | `true` | Whether clicking a row selects it. When `false`, rows only toggle. |
| `MultiSelect` | `bool` | `false` | Lets Ctrl (or Cmd) + click add nodes to or remove them from the selection. A plain click always selects a single node. |
| `SelectedIds` | `IEnumerable<string>?` | `null` | The selected node ids. Controlled when `SelectedIdsChanged` is also set; otherwise only the initial selection. |
| `SelectedIdsChanged` | `EventCallback<IEnumerable<string>>` | — | Invoked with the new selection whenever it changes. |
| `Indent` | `int` | `20` | Horizontal indentation per level, in pixels. Also used to place the connector lines. |
| `AnimateExpand` | `bool` | `true` | Animates expanding and collapsing. When `false`, content opens and closes instantly. |

The expanded state is the tree's value. `Value` is a plain read-only property, not a parameter, so it cannot be bound with `@bind-Value`. Read it through a `@ref`, or react to `ValueChanged`.

| Member | Type | Description |
| --- | --- | --- |
| `Value` | `string[]` | Ids of the currently expanded nodes. Initialized from `DefaultValue` and replaced on every toggle. |
| `IsExpanded(string nodeId)` | `bool` | Whether the node is expanded. |
| `IsSelected(string nodeId)` | `bool` | Whether the node is selected. |
| `ToggleExpandedAsync(string nodeId)` | `Task` | Expands or collapses the node and raises `ValueChanged`. |
| `HandleSelectionAsync(string nodeId, bool modifierKey)` | `Task` | Applies a click selection, as if the row was clicked with or without Ctrl/Cmd. Does nothing when `Selectable` is `false`. |

### TreeNode

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment` | — | A `TreeNodeTrigger` and, for nodes with children, a `TreeNodeContent`. |
| `NodeId` | `string?` | `null` | Id used for expansion and selection. A unique id is generated when omitted, but then the node cannot be listed in `DefaultValue`. |
| `Level` | `int` | `0` | Depth of the node, `0` for root nodes. Controls indentation and connector lines. |
| `IsLast` | `bool` | `false` | Whether the node is the last child of its parent. Its vertical connector line then stops at the row's midpoint. |
| `ParentPath` | `bool[]?` | `null` | For each ancestor level, whether that ancestor was the last child. Used to hide connector lines. Rarely needed. |

`TreeNode` exposes `Id` (the resolved id), `HasChildren` (`true` while it contains a `TreeNodeContent`) and `Path` (the computed ancestor path).

### TreeNodeTrigger

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment` | — | The row content, typically `TreeExpander`, `TreeIcon` and `TreeLabel`. |
| `OnClick` | `EventCallback<MouseEventArgs>` | — | Invoked after a click has updated the selection and, for nodes with children, toggled the node. |

The row is a `role="treeitem"` element with `aria-level`, `aria-expanded` (only for nodes with children) and `aria-selected` (only while `Selectable`). A selected row gets `data-selected="true"` and the `bg-accent/80` background.

### TreeNodeContent

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment` | — | The child `TreeNode`s, each with `Level` one higher than the parent. |

Its presence marks the parent node as having children. The children stay rendered while collapsed and are hidden with an animated height of zero and the `inert` attribute. The wrapper exposes `data-state="open"` or `data-state="closed"`.

### TreeExpander

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `OnClick` | `EventCallback<MouseEventArgs>` | — | Invoked after the chevron has toggled the node. |

Renders a `ChevronRightIcon` that rotates 90° while the node is expanded. Clicking it only toggles the node, without changing the selection. It renders nothing for nodes without children, so leaf rows start where the connector line ends.

### TreeIcon

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `Icon` | `RenderFragment?` | `null` | A custom icon. When omitted, `FolderOpenIcon` or `FolderIcon` is shown for nodes with children (depending on the expanded state) and `FileIcon` otherwise. |

Renders nothing when the tree's `ShowIcons` is `false`.

### TreeLabel

| Name | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment` | — | The label text. Truncated with an ellipsis when it does not fit. |

## Examples

### Rendering nested data recursively (from the real showcase)

Build the tree from a data model with a recursive `RenderFragment`. Using the path as `NodeId` keeps ids unique, and `Level`/`IsLast` come from the recursion.

```razor
@using ShadcnBlazor.Extras.Trees

<div class="w-full max-w-md rounded-md border">
    <Tree DefaultValue="@(["MyApp", "MyApp/Services"])">
        @RenderNodes(_items)
    </Tree>
</div>

@code
{
    private record TreeItem(string Name, TreeItem[]? Children = null);

    private readonly TreeItem[] _items =
    [
        new("MyApp",
        [
            new("Services",
            [
                new("IUserService.cs"),
                new("UserService.cs")
            ]),
            new("Program.cs"),
            new("MyApp.csproj")
        ])
    ];

    private RenderFragment RenderNodes(TreeItem[] items, string? parentPath = null, int level = 0) => __builder =>
    {
        for (var i = 0; i < items.Length; i++)
        {
            var item = items[i];
            var path = parentPath == null ? item.Name : $"{parentPath}/{item.Name}";

            <TreeNode @key="path" NodeId="@path" Level="level" IsLast="@(i == items.Length - 1)">
                <TreeNodeTrigger>
                    <TreeExpander/>
                    <TreeIcon/>
                    <TreeLabel>@item.Name</TreeLabel>
                </TreeNodeTrigger>
                @if (item.Children is { Length: > 0 })
                {
                    <TreeNodeContent>
                        @RenderNodes(item.Children, path, level + 1)
                    </TreeNodeContent>
                }
            </TreeNode>
        }
    };
}
```

### Reacting to expansion and multi selection

`ValueChanged` reports the expanded ids (only nodes with children are ever expanded), and `SelectedIdsChanged` reports the selection. With `MultiSelect`, Ctrl/Cmd + click adds or removes nodes.

```razor
@using ShadcnBlazor.Extras.Trees

<Tree DefaultValue="@(["Controllers"])"
      MultiSelect
      ValueChanged="ids => _expanded = ids"
      SelectedIdsChanged="ids => _selected = ids.ToArray()">
    <TreeNode NodeId="Controllers" IsLast>
        <TreeNodeTrigger>
            <TreeExpander/>
            <TreeIcon/>
            <TreeLabel>Controllers</TreeLabel>
        </TreeNodeTrigger>
        <TreeNodeContent>
            <TreeNode NodeId="Controllers/HomeController.cs" Level="1">
                <TreeNodeTrigger>
                    <TreeExpander/>
                    <TreeIcon/>
                    <TreeLabel>HomeController.cs</TreeLabel>
                </TreeNodeTrigger>
            </TreeNode>
            <TreeNode NodeId="Controllers/UsersController.cs" Level="1" IsLast>
                <TreeNodeTrigger>
                    <TreeExpander/>
                    <TreeIcon/>
                    <TreeLabel>UsersController.cs</TreeLabel>
                </TreeNodeTrigger>
            </TreeNode>
        </TreeNodeContent>
    </TreeNode>
</Tree>

<p class="text-sm text-muted-foreground">Expanded: @string.Join(", ", _expanded)</p>
<p class="text-sm text-muted-foreground">Selected: @string.Join(", ", _selected)</p>

@code
{
    private string[] _expanded = ["Controllers"];
    private string[] _selected = [];
}
```

### Custom icons, no lines, no selection

Pass any icon through `TreeIcon.Icon`. `ShowLines="false"` hides the connector lines, and `Selectable="false"` makes rows only toggle.

```razor
@using LucideBlazor
@using ShadcnBlazor.Extras.Trees

<Tree DefaultValue="@(["Solution"])" ShowLines="false" Selectable="false">
    <TreeNode NodeId="Solution" IsLast>
        <TreeNodeTrigger>
            <TreeExpander/>
            <TreeIcon>
                <Icon>
                    <PackageIcon ClassName="h-4 w-4"/>
                </Icon>
            </TreeIcon>
            <TreeLabel>MySolution.sln</TreeLabel>
        </TreeNodeTrigger>
        <TreeNodeContent>
            <TreeNode NodeId="Solution/Api" Level="1" IsLast>
                <TreeNodeTrigger>
                    <TreeExpander/>
                    <TreeIcon>
                        <Icon>
                            <FileCodeIcon ClassName="h-4 w-4"/>
                        </Icon>
                    </TreeIcon>
                    <TreeLabel>MyApp.Api.csproj</TreeLabel>
                </TreeNodeTrigger>
            </TreeNode>
        </TreeNodeContent>
    </TreeNode>
</Tree>
```

## Notes

- Set `Level` and `IsLast` on every node. They are not computed automatically, and wrong values produce misplaced connector lines.
- Ids in `DefaultValue` must match `NodeId`s. Using the file path or another unique key as the id avoids clashes between nodes with the same label.
- Collapsed children stay mounted, so component state inside them survives collapsing.
