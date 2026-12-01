using System.Net.Http;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebControl;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebControl;
using WebExpress.WebApp.WebData;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebApp
{
    /// <summary>
    /// Represents the quickfilter control for the tutorial.
    /// </summary>
    [WebIcon<IconControlQuickfilter>]
    [Title("Quickbar")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    public sealed class Quickbar : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page where the list control is used.</param>
        /// <param name="sitemapManager">The sitemap manager for managing site navigation.</param>
        public Quickbar(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.Description = @"The REST-backed `Quickbar` filters, sorts, groups and nests data that a server delivers. Inside a `ControlViewState` the quickfilter writes the active filter set into the shared state and re-queries the bound resource, so every control that renders it - here a tile panel - re-renders without a `BindQuickbar` wire. It shows both the REST-loaded filter chips and authored dropdown items - a multi-select (Games) and a single-select (Platform) - whose selections flow into the same shared filter.";

            // the quickfilter loads its filter definitions through its own service
            // and, bound to the games resource, writes the active filter into the
            // shared state and re-queries it - so no BindQuickbar is needed
            var quickfilter = new ControlDataQuickbar("myQuickfilter")
                .DataService<MonkeyIslandGamesQuickfilter>();

            // authored dropdown items load their options from a REST endpoint; the
            // multi-select keeps several values, the single-select only one, and
            // both toggle the same filter set the quickfilter writes to the state
            quickfilter.Add
            (
                new ControlDataQuickfilterItemDropdown("games")
                {
                    Text = _ => "Games",
                    Icon = _ => new IconGamepad(),
                    Multiple = _ => true,
                    RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesQuickfilter>(pageContext)
                },
                new ControlDataQuickfilterItemDropdown("platform")
                {
                    Text = _ => "Platform",
                    Icon = _ => new IconLaptop(),
                    RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandPlatformQuickfilter>(pageContext)
                },
                // the framework ships no filter editor, so the add chip points at
                // a dialog of the application through an ordinary modal action
                new ControlQuickfilterItemAdd("newfilter")
                {
                    Tooltip = _ => "Create a new filter",
                    PrimaryAction = _ => new ActionModal("filtermodal")
                }
            );

            quickfilter.Resource<GamesResource>().Model("filter");

            // the tile panel renders the games resource and re-renders whenever the
            // quickfilter re-queries it
            // the cards sit right under the section headings of this page, so their titles are fourth-level
            var tile = new ControlDataTile("myTileView") { HeadingLevel = _ => 4 }.Resource<GamesResource>();

            Stage.Controls =
            [
                new ControlViewState<DataQueryState>("myQuickfilterViewState")
                    .State(s => { })
                    .Service<MonkeyIslandGamesTile>(svc => svc.Method(HttpMethod.Get).UpdateMethod(HttpMethod.Put))
                    .Resource<GamesResource>(r => r
                        .Service<MonkeyIslandGamesTile>()
                        .Page().PageSize().Search().Wql().Filter().OrderBy().OrderDir()),
                quickfilter,
                tile,
                // stands in for the dialog an application puts behind the add
                // chip; the framework ships none, because what a filter selects
                // is the application's business
                new ControlModalExample("filtermodal")
                {
                }
            ];

            Stage.AddProperty
            (
                "Scope",
                "Both bars load the same filter identifiers. Select a filter in each bar and observe that only its own tiles change.",
                @"new ControlDataQuickbar(""leftFilters"") { Scope = _ => ""games-left"" }
                    .DataService<MonkeyIslandGamesQuickfilter>();
                new ControlDataTile(""leftGames"")
                {
                    Bind = _ => new Binding().Add(new BindQuickbar { Scope = ""games-left"" })
                }.DataService<MonkeyIslandGamesTile>();",
                new ControlPanel("independent-filters",
                    new ControlDataQuickbar("leftFilters") { Scope = _ => "games-left" }.DataService<MonkeyIslandGamesQuickfilter>(),
                    new ControlDataTile("leftGames") { Bind = _ => new Binding().Add(new BindQuickbar { Scope = "games-left" }) }.DataService<MonkeyIslandGamesTile>(),
                    new ControlDataQuickbar("rightFilters") { Scope = _ => "games-right" }.DataService<MonkeyIslandGamesQuickfilter>(),
                    new ControlDataTile("rightGames") { Bind = _ => new Binding().Add(new BindQuickbar { Scope = "games-right" }) }.DataService<MonkeyIslandGamesTile>())
            );

            Stage.AddProperty
            (
                "Arrange",
                "The quicksort, quickgroup and quickhierarchy items take their options from the endpoint of the list, which declares them once in `ConfigureArrange`. The server arranges the whole result before a page is cut: it orders the games, groups them by decade or as originals and remakes, and hangs each remake below its original - a link the data model does not have, derived by the endpoint as a view.",
                @"new ControlDataQuickbar(""arrangeBar"") { Scope = _ => ""games-arrange"" }
                    .Add
                    (
                        new ControlDataQuicksortItem(""sort"") { RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesList>(pageContext) },
                        new ControlDataQuickgroupItem(""group"") { RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesList>(pageContext) },
                        new ControlDataQuickhierarchyItem(""tree"") { RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesList>(pageContext) }
                    );
                new ControlDataList(""arrangedGames"")
                {
                    Bind = _ => new Binding().Add(new BindQuickbar { Scope = ""games-arrange"" })
                }.DataService<MonkeyIslandGamesList>();

                // the endpoint
                protected override void ConfigureArrange(ArrangeDefinitions<Game> definitions)
                {
                    definitions
                        .SortBy(""name"", ""Name"", ""Name"")
                        .SortBy(""year"", ""ReleaseYear"", ""Release year"")
                        .GroupBy(""decade"", x => $""{x.ReleaseYear / 10 * 10}s"", ""Decade"")
                        .GroupBy(""kind"", x => x.IsRemake ? ""Remake"" : ""Original"", ""Original or remake"")
                        .HierarchyBy(""remake"", x => OriginalOf(x)?.Id, ""Remakes below their original"");
                }",
                new ControlPanel("arranged-games",
                    new ControlDataQuickbar("arrangeBar") { Scope = _ => "games-arrange" }
                        .Add
                        (
                            new ControlDataQuicksortItem("arrange-sort") { RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesList>(pageContext) },
                            new ControlDataQuickgroupItem("arrange-group") { RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesList>(pageContext) },
                            new ControlDataQuickhierarchyItem("arrange-tree") { RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesList>(pageContext) }
                        ),
                    new ControlDataList("arrangedGames") { Bind = _ => new Binding().Add(new BindQuickbar { Scope = "games-arrange" }) }.DataService<MonkeyIslandGamesList>())
            );

            Stage.Code = @"
            var quickfilter = new ControlDataQuickbar(""myQuickfilter"")
                .DataService<MonkeyIslandGamesQuickfilter>();

            quickfilter.Add
            (
                new ControlDataQuickfilterItemDropdown(""games"")
                {
                    Text = _ => ""Games"",
                    Icon = _ => new IconGamepad(),
                    Multiple = _ => true,
                    RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandGamesQuickfilter>(pageContext)
                },
                new ControlDataQuickfilterItemDropdown(""platform"")
                {
                    Text = _ => ""Platform"",
                    Icon = _ => new IconLaptop(),
                    RestEndpoint = _ => sitemapManager.GetUri<MonkeyIslandPlatformQuickfilter>(pageContext)
                }
            );

            quickfilter.Resource<GamesResource>().Model(""filter"");

            var tile = new ControlDataTile(""myTileView"").Resource<GamesResource>();

            new ControlViewState<DataQueryState>(""myQuickfilterViewState"")
                .State(s => { })
                .Service<MonkeyIslandGamesTile>(svc => svc.Method(HttpMethod.Get).UpdateMethod(HttpMethod.Put))
                .Resource<GamesResource>(r => r
                    .Service<MonkeyIslandGamesTile>()
                    .Page().PageSize().Search().Wql().Filter().OrderBy().OrderDir()),
            quickfilter,
            tile";
        }
    }
}
