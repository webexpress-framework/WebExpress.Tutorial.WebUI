using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebPage;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebHtml;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi
{
    /// <summary>
    /// Represents the dashboard control for the tutorial.
    /// </summary>
    [WebIcon<IconControlDashboard>]
    [Title("Dashboard")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Dashboard : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Dashboard(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.AddEvent(Event.MOVE_EVENT);

            Stage.Description =
                @"The `Dashboard` control organizes widgets into columns. Each widget provides metadata (title, icon, color, column) and can optionally contain content controls.";

            var dashboard = new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("state", "System Status", "25%"),
                    new ControlDashboardColumn("users", "Users", "50%"),
                    new ControlDashboardColumn("analytics", "Analytics", "*")
                )
                .Add(
                    new ControlDashboardWidget("widget1")
                    {
                        Title = _ => "System Status",
                        Icon = _ => new IconDiagramProject(),
                        Color = _ => "blue",
                        Column = _ => 0,
                        Widget = _ => "system"
                    },
                    new ControlDashboardWidget("widget2")
                    {
                        Title = _ => "User",
                        Icon = _ => new IconUser(),
                        Color = _ => "green",
                        Column = _ => 1,
                        Widget = _ => "users"
                    },
                    new ControlDashboardWidget("widget3")
                    {
                        Title = _ => "Analytics",
                        Icon = _ => new IconChartDiagram(),
                        Color = _ => "orange",
                        Column = _ => 2,
                        Widget = _ => "analytics"
                    }
                );

            var content1 = new ControlDashboardWidgetContent()
                .Add(new ControlText() { Text = _ => "System Status: OK" });

            var content2 = new ControlDashboardWidgetContent()
                .Add(new ControlText() { Text = _ => "Active users: 42" });

            var content3 = new ControlDashboardWidgetContent()
                .Add(new ControlText() { Text = _ => "Analytics data is loading" });

            dashboard.Add(content1, content2, content3);

            Stage.Control = dashboard;

            Stage.Code = @"
            new ControlDashboard(RandomId.Create())
                .AddColumns
                (
                    new ControlDashboardColumn(""state"", ""System Status"", ""25%""),
                    new ControlDashboardColumn(""users"", ""Users"", ""50%""),
                    new ControlDashboardColumn(""analytics"", ""Analytics"", ""*"")
                )
                .Add(
                    new ControlDashboardWidget(""widget1"")
                    {
                        Title = _ => ""System Status"",
                        Icon = _ => new IconDiagramProject(),
                        Color = _ => ""blue"",
                        Column = _ => 0,
                        Widget = _ => ""system""
                    },
                    new ControlDashboardWidget(""widget2"")
                    {
                        Title = _ => ""User"",
                        Icon = _ => new IconUser(),
                        Color = _ => ""green"",
                        Column = _ => 1,
                        Widget = _ => ""users""
                    },
                    new ControlDashboardWidget(""widget3"")
                    {
                        Title = _ => ""Analytics"",
                        Icon = _ => new IconChart(),
                        Color = _ => ""orange"",
                        Column = _ => 2,
                        Widget = _ => ""analytics""
                    }
                );";

            Stage.AddProperty
            (
                "Follow a search box and a quickbar",
                "A board follows a search box and a quickbar through the same binds a table uses: `Bind` takes a `BindSearch` naming the search box and a `BindQuickbar` naming the scope of the bar. The board hands the term and the selected chips to every widget renderer as its third argument; a widget type registered as `queryable` is drawn again whenever they change, the other widgets stay as they are. The board carries the class `wx-dashboard-queryable` while it holds such a widget, so a page can show its query surface only then. The crew widget of this page is registered in its script `dashboard.tutorial.js`, its texts in `i18n/en.js` and `i18n/de.js`; the revision in its caption counts the queries it was drawn for.",
                @"
                new ControlSearch(""dashboard-crew-search"") { Placeholder = _ => ""Search the crew"" };

                new ControlQuickbar() { Scope = _ => ""dashboard-crew"" }
                    .Add
                    (
                        new ControlQuickfilterItemButton(""crew-pirate"") { Text = _ => ""Pirates"", PrimaryAction = _ => new ActionFilter() },
                        new ControlQuickfilterItemButton(""crew-ghost"") { Text = _ => ""Ghosts"", PrimaryAction = _ => new ActionFilter() }
                    );

                new ControlDashboard(RandomId.Create())
                {
                    Bind = _ => new Binding()
                        .Add(new BindSearch() { Source = ""dashboard-crew-search"" })
                        .Add(new BindQuickbar() { Scope = ""dashboard-crew"" })
                }
                    .Add(new ControlDashboardColumn(""crew"", ""Crew"", ""*""))
                    .Add(new ControlDashboardWidget(""crew"") { Column = _ => 0, Widget = _ => ""tutorial_crew"" });

                webexpress.webui.DashboardWidgets.register(""tutorial_crew"", {
                    title: webexpress.webui.I18N.translate(""webexpress.tutorial.webui:widget.crew.title""),
                    icon: ""user"",
                    queryable: true,

                    render: function (container, data, query) {
                        // query.search, query.searchType, query.filters, query.revision
                    }
                });",
                new ControlSearch("dashboard-crew-search")
                {
                    Placeholder = _ => "Search the crew"
                },
                new ControlQuickbar()
                {
                    Scope = _ => "dashboard-crew"
                }
                .Add
                (
                    new ControlQuickfilterItemButton("crew-pirate")
                    {
                        Text = _ => "Pirates",
                        Icon = _ => new IconSkull(),
                        PrimaryAction = _ => new ActionFilter()
                    },
                    new ControlQuickfilterItemButton("crew-ghost")
                    {
                        Text = _ => "Ghosts",
                        Icon = _ => new IconGhost(),
                        PrimaryAction = _ => new ActionFilter()
                    }
                ),
                new ControlDashboard(RandomId.Create())
                {
                    Bind = _ => new Binding()
                        .Add(new BindSearch() { Source = "dashboard-crew-search" })
                        .Add(new BindQuickbar() { Scope = "dashboard-crew" })
                }
                .Add
                (
                    new ControlDashboardColumn("crew", "Crew", "*"),
                    new ControlDashboardColumn("status", "Status", "*")
                )
                .Add
                (
                    new ControlDashboardWidget("crew")
                    {
                        Title = _ => "Crew",
                        Icon = _ => new IconUser(),
                        Color = _ => "green",
                        Column = _ => 0,
                        Widget = _ => "tutorial_crew"
                    },
                    new ControlDashboardWidget("status")
                    {
                        Title = _ => "System Status",
                        Icon = _ => new IconDiagramProject(),
                        Color = _ => "blue",
                        Column = _ => 1,
                        Widget = _ => "system"
                    }
                )
            );

            Stage.AddItem
            (
                typeof(ControlDashboardWidget),
                "ControlDashboardWidget",
                "A `ControlDashboardWidget` represents a self‑contained visual unit within a dashboard layout. Each widget encapsulates a specific piece of information, a metric, or an interactive element, allowing dashboards to be composed from modular, reusable building blocks. Widgets are placed into dashboard columns, can display charts, numbers, lists, or system‑defined components, and provide a consistent structure for presenting data in a clear and scannable way. By separating content into individual widgets, dashboards remain flexible, maintainable, and easy to extend with additional insights or functionality.",
                "new ControlDashboard(RandomId.Create())",
                new ControlDashboard(RandomId.Create())
            );

            Stage.AddItemProperty
            (
                typeof(ControlDashboardWidget),
                "Title",
                "The `Title` property defines the human‑readable heading displayed at the top of the widget. It serves as the primary label that identifies the widget’s purpose and helps users quickly understand the type of information or functionality it provides. A well‑chosen title improves scannability, supports intuitive navigation within dashboards, and ensures that widgets remain meaningful even when displayed in compact or multi‑column layouts.",
                "Title = _ => \"Title\"",
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (
                    new ControlDashboardWidget("widget1")
                    {
                        Title = _ => "Title",
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                )
            );

            Stage.AddItemProperty
            (
                typeof(ControlDashboardWidget),
                "Icon",
                "The `Icon` property specifies the visual symbol displayed alongside the widget’s title. It provides an immediate visual cue that helps users recognize the widget’s purpose or category at a glance. Icons improve scannability, support intuitive navigation within dashboards, and contribute to a consistent and expressive visual language across the interface.",
                "Title = _ => \"Title\"",
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (
                    new ControlDashboardWidget("widget1")
                    {
                        Icon = _ => new IconHome(),
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                )
            );

            Stage.AddItemProperty
            (
                typeof(ControlDashboardWidget),
                "Movable",
                "The `Movable` property determines whether a widget can be repositioned within the dashboard layout. When enabled, users can drag the widget to a different column or position, allowing flexible customization of the dashboard’s structure. When disabled, the widget remains fixed in place, ensuring a stable layout for essential or system‑defined components.",
                "Movable = _ => false",
                new ControlText() { Text = _ => "default", TextColor = _ => new PropertyColorText(TypeColorText.Info) },
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (

                    new ControlDashboardWidget("widget1")
                    {
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                ),
                new ControlText() { Text = _ => "false", TextColor = _ => new PropertyColorText(TypeColorText.Info) },
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (

                    new ControlDashboardWidget("widget1")
                    {
                        Movable = _ => false,
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                ),
                new ControlText() { Text = _ => "true", TextColor = _ => new PropertyColorText(TypeColorText.Info) },
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (

                    new ControlDashboardWidget("widget1")
                    {
                        Movable = _ => true,
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                )
            );

            Stage.AddItemProperty
            (
                typeof(ControlDashboardWidget),
                "Closeable",
                "The `Closeable` property determines whether a widget can be removed from the dashboard by the user. When enabled, the widget displays a close control that allows users to hide or dismiss it, providing flexibility for personalizing the dashboard layout. When disabled, the widget remains permanently visible, ensuring that essential or system‑defined components cannot be accidentally removed.",
                "Closeable = _ => false",
                new ControlText() { Text = _ => "default", TextColor = _ => new PropertyColorText(TypeColorText.Info) },
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (

                    new ControlDashboardWidget("widget1")
                    {
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                ),
                new ControlText() { Text = _ => "false", TextColor = _ => new PropertyColorText(TypeColorText.Info) },
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (

                    new ControlDashboardWidget("widget1")
                    {
                        Closeable = _ => false,
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                ),
                new ControlText() { Text = _ => "true", TextColor = _ => new PropertyColorText(TypeColorText.Info) },
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (

                    new ControlDashboardWidget("widget1")
                    {
                        Closeable = _ => true,
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                )
            );

            Stage.AddItemProperty
            (
                typeof(ControlDashboardWidget),
                "Color",
                "The `Color` property defines the accent color used to visually distinguish the widget. It can be applied to elements such as the header, border, or icon, helping users quickly identify categories, priorities, or thematic groupings within the dashboard. By customizing the widget’s color, interfaces can achieve clearer visual hierarchy, improved scannability, and a more expressive overall design.",
                "Color = _ => \"#ff0000\"",
                new ControlDashboard(RandomId.Create())
                .Add
                (
                    new ControlDashboardColumn("column", "Column", "auto")
                )
                .Add
                (

                    new ControlDashboardWidget("widget1")
                    {
                        Color = _ => "#ff0000",
                        Column = _ => 0,
                        Widget = _ => "system"
                    }
                )
            );
        }

        /// <summary>
        /// Adds the script of the tutorial, which registers the crew widget that follows the
        /// search box and the quickbar of its board, after the translations it reads.
        /// </summary>
        /// <param name="renderContext">The context for rendering the page.</param>
        /// <param name="visualTree">The visual tree of the web application.</param>
        public override void Process(IRenderContext renderContext, VisualTreeWebApp visualTree)
        {
            var route = renderContext.PageContext.ApplicationContext.Route;

            visualTree.AddHeaderScriptLink
            (
                route.Concat("assets/js/i18n/en.js").ToString(),
                route.Concat("assets/js/i18n/de.js").ToString(),
                route.Concat("assets/js/dashboard.tutorial.js").ToString()
            );

            base.Process(renderContext, visualTree);
        }
    }
}