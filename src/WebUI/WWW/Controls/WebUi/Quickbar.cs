using System;
using System.Linq;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebControl;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi
{
    /// <summary>
    /// Demonstrates the quickbar: its filter items and the items that sort, group and nest
    /// the rows of a table.
    /// </summary>
    [WebIcon<IconControlQuickfilter>]
    [Title("Quickbar")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Quickbar : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Quickbar(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.AddEvent(Event.CHANGE_FILTER_EVENT);
            Stage.AddEvent(Event.CHANGE_ARRANGE_EVENT);

            Stage.Description = "The `Quickbar` sits above a table or list and reshapes it in a click. Its Quickfilter items decide which records are visible, its Quicksort items their order, its Quickgroup items the sections they fall into and its Quickhierarchy items the tree they form - so the same records serve a standup (active tasks, grouped by assignee, ordered by urgency) and an architecture review (the same tasks as dependency chains) without a reload.\n\nAll filter items are backed by the same client-side filter registry and the same `ActionFilter`, so a bar may freely mix one-click chips, avatars and dropdowns. Every other control carrying an `ActionFilter` - an ordinary button or dropdown item, for instance - takes part in the same filter set, which is why the examples below stay in sync with each other. The arrange items keep their choice per scope; the table examples at the end each have a scope of their own.";

            Stage.Controls =
            [
                new ControlQuickbar()
                .Add
                (
                    new ControlQuickfilterItemButton("status")
                    {
                        Text = _ => "Status",
                        Icon = _ => new IconHome(),
                        PrimaryAction = _ => new ActionFilter()
                    },
                    new ControlQuickfilterItemButton("priority")
                    {
                        Text = _ => "Priority",
                        Icon = _ => new IconFlag(),
                        Badge = _ => "3",
                        BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Danger),
                        PrimaryAction = _ => new ActionFilter()
                    },
                    new ControlQuickfilterItemButton("category")
                    {
                        Text = _ => "Category",
                        Icon = _ => new IconTag(),
                        BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Success),
                        PrimaryAction = _ => new ActionFilter()
                    },
                    new ControlQuickfilterItemDropdown("sprint")
                    {
                        Text = _ => "Sprint",
                        Icon = _ => new IconCalendar()
                    }
                        .Add(new ControlQuickfilterItemDropdownItem("sprint-current")
                        {
                            Text = _ => "Current",
                            Icon = _ => new IconPlay(),
                            PrimaryAction = _ => new ActionFilter() { Group = "sprint", Exclusive = true }
                        })
                        .Add(new ControlQuickfilterItemDropdownItem("sprint-next")
                        {
                            Text = _ => "Next",
                            Icon = _ => new IconForward(),
                            PrimaryAction = _ => new ActionFilter() { Group = "sprint", Exclusive = true }
                        }),
                    new ControlQuickfilterItemAvatar("assignee-guybrush")
                    {
                        Text = _ => "Guybrush Threepwood",
                        Initials = _ => "GT",
                        Color = _ => "#1d4ed8",
                        PrimaryAction = _ => new ActionFilter() { Group = "assignee" }
                    },
                    new ControlQuickfilterItemMultiSelect("tags")
                    {
                        Text = _ => "Tags",
                        Icon = _ => new IconTag()
                    }
                        .Add(new ControlQuickfilterItemDropdownItem("tag-bug")
                        {
                            Text = _ => "Bug",
                            Icon = _ => new IconBug(),
                            Badge = _ => "8",
                            BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Danger),
                            PrimaryAction = _ => new ActionFilter() { Group = "tags" }
                        })
                        .Add(new ControlQuickfilterItemDropdownItem("tag-feature")
                        {
                            Text = _ => "Feature",
                            Icon = _ => new IconBookmark(),
                            Badge = _ => "5",
                            PrimaryAction = _ => new ActionFilter() { Group = "tags" }
                        }),
                    new ControlQuickfilterItemAdd("newfilter")
                    {
                        Tooltip = _ => "Create a new filter",
                        PrimaryAction = _ => new ActionModal("filtermodal")
                    }
                ),
                new ControlModalExample("filtermodal")
                {
                }
            ];

            Stage.Code = @"
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemButton(""status"")
                        {
                            Text = _ => ""Status"",
                            Icon = _ => new IconHome(),
                            PrimaryAction = _ => new ActionFilter()
                        },
                        new ControlQuickfilterItemDropdown(""sprint"")
                        {
                            Text = _ => ""Sprint"",
                            Icon = _ => new IconCalendar()
                        }
                            .Add(new ControlQuickfilterItemDropdownItem(""sprint-current"")
                            {
                                Text = _ => ""Current"",
                                PrimaryAction = _ => new ActionFilter() { Group = ""sprint"", Exclusive = true }
                            }),
                        new ControlQuickfilterItemAdd(""newfilter"")
                        {
                            Tooltip = _ => ""Create a new filter"",
                            PrimaryAction = _ => new ActionModal(""filtermodal"")
                        }
                    );";

            Stage.AddProperty
            (
                "ActionFilter",
                "Every item triggers its filter through an `ActionFilter`. A `Group` ties related filters together and `Exclusive` turns the group into a single-choice selection, so activating one member deactivates the others. Because the registry is global, ordinary controls participate in the same filter set - the buttons below toggle the very same filters as the chips above.",
                "PrimaryAction = _ => new ActionFilter() { Group = \"powerbutton\", Exclusive = true }",
                new ControlButton("onbutton")
                {
                    Text = _ => "On",
                    Icon = _ => new IconPowerOff(),
                    Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.Two),
                    PrimaryAction = _ => new ActionFilter()
                    {
                        Group = "powerbutton",
                        Exclusive = true
                    }
                },
                new ControlButton("offbutton")
                {
                    Text = _ => "Off",
                    Icon = _ => new IconPowerOff(),
                    Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.Two),
                    PrimaryAction = _ => new ActionFilter()
                    {
                        Group = "powerbutton",
                        Exclusive = true
                    }
                },
                new ControlDropdown("dropdown")
                {
                    Text = _ => "Dropdown",
                    Icon = _ => new IconToggleOn()
                }
                    .Add(new ControlDropdownItemLink("ondropdown")
                    {
                        Text = _ => "On",
                        Icon = _ => new IconPowerOff(),
                        PrimaryAction = _ => new ActionFilter()
                        {
                            Group = "powerdropdown",
                            Exclusive = true
                        }
                    })
                    .Add(new ControlDropdownItemLink("offdropdown")
                    {
                        Text = _ => "Off",
                        Icon = _ => new IconPowerOff(),
                        PrimaryAction = _ => new ActionFilter()
                        {
                            Group = "powerdropdown",
                            Exclusive = true
                        }
                    })
            );

            Stage.AddItem
            (
                typeof(ControlQuickfilterItemButton),
                "ControlQuickfilterItemButton",
                "A one-click chip toggling a single filter. It is the plainest item of the bar and the visual all other items match.",
                @"new ControlQuickfilterItemButton(""state-open"")
                {
                    Text = _ => ""Open"",
                    Icon = _ => new IconFolderOpen(),
                    PrimaryAction = _ => new ActionFilter() { Group = ""state"", Exclusive = true }
                }",
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemButton("state-open")
                        {
                            Text = _ => "Open",
                            Icon = _ => new IconFolderOpen(),
                            PrimaryAction = _ => new ActionFilter() { Group = "state", Exclusive = true }
                        },
                        new ControlQuickfilterItemButton("state-closed")
                        {
                            Text = _ => "Closed",
                            Icon = _ => new IconCheck(),
                            PrimaryAction = _ => new ActionFilter() { Group = "state", Exclusive = true }
                        }
                    )
            );

            Stage.AddItemProperty
            (
                typeof(ControlQuickfilterItemButton),
                "Badge",
                "Adds a short fact at the trailing edge of the chip, typically the number of matching entries. `BadgeColor` accepts a system color as well as a user-defined one; without a badge text the chip stays unchanged.",
                @"new ControlQuickfilterItemButton(""badge-danger"")
                {
                    Badge = _ => ""12"",
                    BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Danger)
                }",
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemButton("badge-plain")
                        {
                            Text = _ => "Default",
                            Badge = _ => "12",
                            PrimaryAction = _ => new ActionFilter()
                        },
                        new ControlQuickfilterItemButton("badge-danger")
                        {
                            Text = _ => "Danger",
                            Badge = _ => "3",
                            BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Danger),
                            PrimaryAction = _ => new ActionFilter()
                        },
                        new ControlQuickfilterItemButton("badge-custom")
                        {
                            Text = _ => "Custom",
                            Badge = _ => "7",
                            BadgeColor = _ => new PropertyColorBackgroundBadge("#7c3aed"),
                            PrimaryAction = _ => new ActionFilter()
                        }
                    )
            );

            Stage.AddItemProperty
            (
                typeof(ControlQuickfilterItemButton),
                "BackgroundColor",
                "Colors the chip. A system color is emitted as its button css class, a user-defined color as a raw css value; either way the chip keeps its outline-to-filled behavior in that hue.",
                @"new ControlQuickfilterItemButton(""color-success"")
                {
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Success)
                }",
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemButton("color-default")
                        {
                            Text = _ => "Default",
                            PrimaryAction = _ => new ActionFilter()
                        },
                        new ControlQuickfilterItemButton("color-success")
                        {
                            Text = _ => "Success",
                            BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Success),
                            PrimaryAction = _ => new ActionFilter()
                        },
                        new ControlQuickfilterItemButton("color-danger")
                        {
                            Text = _ => "Danger",
                            BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Danger),
                            PrimaryAction = _ => new ActionFilter()
                        },
                        new ControlQuickfilterItemButton("color-custom")
                        {
                            Text = _ => "Custom",
                            BackgroundColor = _ => new PropertyColorButton("#7c3aed"),
                            PrimaryAction = _ => new ActionFilter()
                        }
                    )
            );

            Stage.AddItem
            (
                typeof(ControlQuickfilterItemAvatar),
                "ControlQuickfilterItemAvatar",
                "An avatar chip used to filter by a person. The client draws the image when one is supplied, otherwise the icon, otherwise the initials on the person's color - matching the avatars shown elsewhere in the app.",
                @"new ControlQuickfilterItemAvatar(""owner-guybrush"")
                {
                    Text = _ => ""Guybrush Threepwood"",
                    Initials = _ => ""GT"",
                    Color = _ => ""#1d4ed8"",
                    PrimaryAction = _ => new ActionFilter() { Group = ""owner"" }
                }",
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemAvatar("owner-guybrush")
                        {
                            Text = _ => "Guybrush Threepwood",
                            Initials = _ => "GT",
                            Color = _ => "#1d4ed8",
                            PrimaryAction = _ => new ActionFilter() { Group = "owner" }
                        },
                        new ControlQuickfilterItemAvatar("owner-elaine")
                        {
                            Text = _ => "Elaine Marley",
                            Initials = _ => "EM",
                            Color = _ => "#7c3aed",
                            PrimaryAction = _ => new ActionFilter() { Group = "owner" }
                        },
                        new ControlQuickfilterItemAvatar("owner-automation")
                        {
                            Text = _ => "Automation",
                            Icon = _ => new IconRobot(),
                            Color = _ => "#0e7490",
                            PrimaryAction = _ => new ActionFilter() { Group = "owner" }
                        }
                    )
            );

            Stage.AddItem
            (
                typeof(ControlQuickfilterItemDropdown),
                "ControlQuickfilterItemDropdown",
                "A single-choice dropdown of related options, which keeps a long list of filters compact. Group the options exclusively and the toggle shows the active option's label and closes on select.",
                @"new ControlQuickfilterItemDropdown(""release"")
                {
                    Text = _ => ""Release""
                }
                    .Add(new ControlQuickfilterItemDropdownItem(""release-current"")
                    {
                        Text = _ => ""Current"",
                        PrimaryAction = _ => new ActionFilter() { Group = ""release"", Exclusive = true }
                    })",
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemDropdown("release")
                        {
                            Text = _ => "Release",
                            Icon = _ => new IconCalendar()
                        }
                            .Add(new ControlQuickfilterItemDropdownItem("release-current")
                            {
                                Text = _ => "Current",
                                Icon = _ => new IconPlay(),
                                Badge = _ => "14",
                                PrimaryAction = _ => new ActionFilter() { Group = "release", Exclusive = true }
                            })
                            .Add(new ControlQuickfilterItemDropdownItem("release-next")
                            {
                                Text = _ => "Next",
                                Icon = _ => new IconForward(),
                                PrimaryAction = _ => new ActionFilter() { Group = "release", Exclusive = true }
                            })
                    )
            );

            Stage.AddItem
            (
                typeof(ControlQuickfilterItemMultiSelect),
                "ControlQuickfilterItemMultiSelect",
                "A multi-select dropdown built from the same options as the single-choice one. Several options may be active at once, the menu stays open while values are picked, and the toggle shows the count of active options as a badge.",
                @"new ControlQuickfilterItemMultiSelect(""labels"")
                {
                    Text = _ => ""Labels""
                }
                    .Add(new ControlQuickfilterItemDropdownItem(""label-bug"")
                    {
                        Text = _ => ""Bug"",
                        PrimaryAction = _ => new ActionFilter() { Group = ""labels"" }
                    })",
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemMultiSelect("labels")
                        {
                            Text = _ => "Labels",
                            Icon = _ => new IconTag()
                        }
                            .Add(new ControlQuickfilterItemDropdownItem("label-bug")
                            {
                                Text = _ => "Bug",
                                Icon = _ => new IconBug(),
                                Badge = _ => "8",
                                BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Danger),
                                PrimaryAction = _ => new ActionFilter() { Group = "labels" }
                            })
                            .Add(new ControlQuickfilterItemDropdownItem("label-feature")
                            {
                                Text = _ => "Feature",
                                Icon = _ => new IconBookmark(),
                                Badge = _ => "5",
                                PrimaryAction = _ => new ActionFilter() { Group = "labels" }
                            })
                            .Add(new ControlQuickfilterItemDropdownItem("label-docs")
                            {
                                Text = _ => "Docs",
                                Icon = _ => new IconBook(),
                                Badge = _ => "2",
                                PrimaryAction = _ => new ActionFilter() { Group = "labels" }
                            })
                    )
            );

            Stage.AddItem
            (
                typeof(ControlQuickfilterItemAdd),
                "ControlQuickfilterItemAdd",
                "A chip that creates a new filter instead of applying one. It carries no filter id, never shows active and always trails the bar, so the affordance keeps its position while filters come and go. Its `PrimaryAction` - typically an `ActionModal` opening the dialog in which the criteria are picked - is what defines the new filter.",
                @"new ControlQuickfilterItemAdd(""addfilter"")
                {
                    Tooltip = _ => ""Create a new filter"",
                    PrimaryAction = _ => new ActionModal(""addfiltermodal"")
                }",
                new ControlQuickbar()
                    .Add
                    (
                        new ControlQuickfilterItemButton("area-frontend")
                        {
                            Text = _ => "Frontend",
                            PrimaryAction = _ => new ActionFilter() { Group = "area" }
                        },
                        new ControlQuickfilterItemAdd("addfilter")
                        {
                            Tooltip = _ => "Create a new filter",
                            PrimaryAction = _ => new ActionModal("addfiltermodal")
                        }
                    ),
                new ControlModalExample("addfiltermodal")
                {
                }
            );

            Stage.AddItemProperty
            (
                typeof(ControlQuickfilterItemAdd),
                "Text",
                "Labels the chip. Without a text the chip stays icon-only and announces itself through its `Tooltip`, which keeps a crowded bar compact.",
                @"new ControlQuickfilterItemAdd(""addfilter-labeled"")
                {
                    Text = _ => ""New filter""
                }",
                new ControlQuickbar()
                    .Add(new ControlQuickfilterItemAdd("addfilter-labeled")
                    {
                        Text = _ => "New filter",
                        Tooltip = _ => "Create a new filter"
                    })
            );

            Stage.AddItemProperty
            (
                typeof(ControlQuickfilterItemAdd),
                "Icon",
                "Replaces the plus sign the chip is drawn with by default.",
                @"new ControlQuickfilterItemAdd(""addfilter-icon"")
                {
                    Icon = _ => new IconWandMagic()
                }",
                new ControlQuickbar()
                    .Add(new ControlQuickfilterItemAdd("addfilter-icon")
                    {
                        Text = _ => "Smart filter",
                        Icon = _ => new IconWandMagic()
                    })
            );

            Stage.AddItem
            (
                typeof(ControlQuicksortItem),
                "ControlQuicksortItem",
                "Orders the rows of the bound table. Each option names the field it orders by - a column id or a field the rows carry - and the direction it starts in; the chip reverses it with its own button, and a click on a column header takes part in the same order. Choosing the first entry of the menu restores the authored order.",
                @"new ControlQuicksortItem(""sort"")
                    .Add
                    (
                        new ControlQuicksortOption(""urgency"") { Text = _ => ""Urgency"", Field = ""urgency"", Direction = TypeSortDirection.Descending },
                        new ControlQuicksortOption(""title"") { Text = _ => ""Title"", Field = ""title"" }
                    )",
                new ControlQuickbar("sort-bar") { Scope = _ => "tasks-sort" }
                    .Add(new ControlQuicksortItem("sort")
                        .Add
                        (
                            new ControlQuicksortOption("urgency") { Text = _ => "Urgency", Field = "urgency", Direction = TypeSortDirection.Descending },
                            new ControlQuicksortOption("title") { Text = _ => "Title", Field = "title" }
                        )),
                TaskTable("tasks-sort")
            );

            Stage.AddItem
            (
                typeof(ControlQuickgroupItem),
                "ControlQuickgroupItem",
                "Splits the rows into sections by the values of a field. A task assigned to two people appears in both of their groups, and tasks without an assignee are collected in a last group; each header collapses its group and counts its rows.",
                @"new ControlQuickgroupItem(""group"")
                    .Add
                    (
                        new ControlQuickgroupOption(""assignee"") { Text = _ => ""Assignee"", Field = ""assignee"" },
                        new ControlQuickgroupOption(""status"") { Text = _ => ""Status"", Field = ""status"" }
                    )",
                new ControlQuickbar("group-bar") { Scope = _ => "tasks-group" }
                    .Add
                    (
                        new ControlQuickfilterItemButton("tasks-group-active") { Text = _ => "Active", PrimaryAction = _ => new ActionFilter() },
                        new ControlQuickgroupItem("group")
                            .Add
                            (
                                new ControlQuickgroupOption("assignee") { Text = _ => "Assignee", Field = "assignee" },
                                new ControlQuickgroupOption("status") { Text = _ => "Status", Field = "status" }
                            )
                    ),
                TaskTable("tasks-group")
            );

            Stage.AddItem
            (
                typeof(ControlQuickhierarchyItem),
                "ControlQuickhierarchyItem",
                "Shows the rows as a tree. The tree is a view, not a property of the data: the option names the field that holds the parent, so the same tasks are a breakdown by parent in one view and a chain of what blocks what in the next. A task blocked by two tasks hangs below both, and when a search hides a parent, it stays visible dimmed so the path to the match is kept.",
                @"new ControlQuickhierarchyItem(""tree"")
                    .Add
                    (
                        new ControlQuickhierarchyOption(""parent"") { Text = _ => ""Breakdown"", ParentField = ""parent"" },
                        new ControlQuickhierarchyOption(""deps"") { Text = _ => ""Dependencies"", ParentField = ""blockedBy"" }
                    )",
                new ControlQuickbar("tree-bar") { Scope = _ => "tasks-tree" }
                    .Add(new ControlQuickhierarchyItem("tree")
                        .Add
                        (
                            new ControlQuickhierarchyOption("parent") { Text = _ => "Breakdown", ParentField = "parent" },
                            new ControlQuickhierarchyOption("deps") { Text = _ => "Dependencies", ParentField = "blockedBy" }
                        )),
                TaskTable("tasks-tree")
            );
        }

        /// <summary>
        /// Builds a small task table that follows the quickbar of a scope. The parent, the
        /// blockers and the urgency arrange the rows without being shown, so they travel as
        /// fields of the rows rather than as columns.
        /// </summary>
        /// <param name="scope">The scope of the quickbar the table follows.</param>
        /// <returns>The table.</returns>
        private static ControlTable TaskTable(string scope)
        {
            ControlTableRow Task(string id, string title, string assignee, string status, string urgency, string parent, string blockedBy)
            {
                var row = new ControlTableRow($"{scope}-{id}");
                row.Fields["urgency"] = urgency;
                row.Fields["parent"] = string.IsNullOrEmpty(parent) ? "" : $"{scope}-{parent}";
                row.Fields["blockedBy"] = string.Join(",", (blockedBy ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => $"{scope}-{x}"));
                row.Add
                (
                    new ControlTableCell() { Text = _ => title },
                    new ControlTableCell() { Text = _ => assignee },
                    new ControlTableCell() { Text = _ => status }
                );

                return row;
            }

            var table = new ControlTable($"{scope}-table")
            {
                Bind = _ => new Binding().Add(new BindQuickbar { Scope = scope })
            };

            table.AddColumns
            (
                new ControlTableColumn("title") { Title = _ => "Title" },
                new ControlTableColumn("assignee") { Title = _ => "Assignee" },
                new ControlTableColumn("status") { Title = _ => "Status" }
            );

            table.AddRows
            (
                Task("t1", "Release 2.0", "Guybrush", "active", "2", "", ""),
                Task("t2", "Fix the map loader", "Elaine", "active", "3", "t1", "t4"),
                Task("t3", "Write release notes", "", "open", "1", "t1", "t2"),
                Task("t4", "Upgrade the engine", "Guybrush,Elaine", "active", "3", "t1", ""),
                Task("t5", "Review the save format", "Elaine", "done", "1", "t2", "t2,t4")
            );

            return table;
        }
    }
}
