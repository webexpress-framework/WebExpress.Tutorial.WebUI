using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebControl;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebApp
{
    /// <summary>
    /// Represents a Monkey Island themed Scrum sprint overview board.
    /// </summary>
    [WebIcon<IconPersonRunning>]
    [Title("DataScrumSprint")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    public sealed class DataScrumSprint : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page.</param>
        /// <param name="sitemapManager">The sitemap manager for URI generation.</param>
        public DataScrumSprint(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.AddEvent(Event.DATA_REQUESTED_EVENT, Event.DATA_ARRIVED_EVENT, Event.MOVE_EVENT, Event.SELECT_ITEM_EVENT, Event.UPDATED_EVENT);

            Stage.Description = @"The `ScrumSprint` control provides an overview of the active sprint, including its goal, capacity, progress, and burndown data. It visualizes the current state of the sprint and highlights key metrics relevant to tracking ongoing work.";

            Stage.Controls =
            [
                new ControlDataScrumSprint("monkeyIslandSprint")
                    .DataService<RestApiScrumSprint>()
            ];

            Stage.Code = @"
            new ControlDataScrumSprint(""monkeyIslandSprint"")
                .DataService<RestApiScrumSprint>()";

            Stage.AddProperty
            (
                "PersistKey",
                @"The chevron at the top right **folds the overview into one line** that keeps the figures at a glance - name, day, days left, progress, capacity and trend - and opens it again. The browser remembers the choice, and overviews without a `PersistKey` share it: a reader who folded one finds every overview folded on the next page. An overview whose state should be its own names a key of its own, like the one below, which folds without taking the overview above along.",
                @"
                new ControlDataScrumSprint(""monkeyIslandSprintOwn"")
                {
                    PersistKey = _ => ""tutorial.sprint.own""
                }
                    .DataService<RestApiScrumSprint>();",
                new ControlDataScrumSprint("monkeyIslandSprintOwn")
                {
                    PersistKey = _ => "tutorial.sprint.own"
                }
                    .DataService<RestApiScrumSprint>()
            );

            Stage.AddProperty
            (
                "Unit",
                @"A sprint counts in **story points** or in **items**. The control has no setting for it: the endpoint decides from its data and answers the overview with a `unit`. As soon as one item of the active sprint carries an estimate (`RestApiScrumItem.Points` is not `null`), the unit is `points` and the figures are sums of estimates. When no item carries one - a team that does not estimate, or work whose type is never estimated - the unit is `items`: every item weighs one, so commitment, progress, burndown and capacity are numbers of items, and the overview names that unit beside its figures and in the tooltips of the burndown.

The overview below differs from the one above in its data service alone. Its chores leave `Points` at `null`, and its sprint states the capacity as the number of items the crew can take on. `null` is no estimate, `0` is an estimate of nothing: an item with `0` keeps the sprint in points.",
                @"A sprint that mixes estimated and unestimated items counts in points; the unestimated items weigh nothing in it (`RestApiScrumEstimate.UnitOf`, `Weight`).",
                @"
                // the endpoint passes the points on as they are; for the chores they are null
                protected override RestApiScrumItem ToRestItem(ScrumItem item)
                {
                    return new RestApiScrumItem
                    {
                        Id = item.Id.ToString(),
                        Title = item.Title,
                        Points = item.Points,
                        SprintId = item.SprintId?.ToString(),
                        Status = item.Status
                    };
                }

                new ControlDataScrumSprint(""monkeyIslandSprintItems"")
                {
                    PersistKey = _ => ""tutorial.sprint.items""
                }
                    .DataService<MonkeyIslandScrumSprintItems>();",
                new ControlDataScrumSprint("monkeyIslandSprintItems")
                {
                    PersistKey = _ => "tutorial.sprint.items"
                }
                    .DataService<MonkeyIslandScrumSprintItems>()
            );
        }
    }
}
