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
        }
    }
}
