using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebControl;
using WebExpress.WebApp.WebData;
using WebExpress.WebApp.WebScope;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebApp
{
    /// <summary>
    /// Represents the workflow editor control for the tutorial.
    /// </summary>
    [WebIcon<IconDiagramProject>]
    [Title("DataWorkflow")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    public sealed class DataWorkflow : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page.</param>
        /// <param name="sitemapManager">The sitemap manager for URI generation.</param>
        public DataWorkflow(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.AddEvent(Event.CLICK_EVENT, Event.DOUBLE_CLICK_EVENT);

            Stage.Description = @" The `Workflow` control provides a visual container for rendering workflow structures composed of stages, transitions, and decision points. It is designed for process flows, state machines, approval chains, or any scenario where sequential or branching progression needs to be represented clearly. The control acts as a flexible canvas that can be extended with custom rendering logic, layout algorithms, and interactive behaviors. A transition can name a form that is shown before it runs; the form picker in the properties panel offers the forms the data service returns from `RetrieveForms`.";

            // the data service and its endpoint are authored in C# through the
            // fluent data surface; the endpoint resolves through the sitemap and
            // the state island carries the workflow id the editor loads and saves.
            // the grid and its snapping are opt-in; the tutorial turns them on so
            // the layout aids are visible without having to be discovered
            Stage.Control = new ControlDataWorkflow()
            {
                Grid = _ => 20,
                GridSnap = _ => true
            }
                .State(s => s.Id("monkeyisland").Set("stateCatalog", new[]
                {
                    new RestApiWorkflowState { Id = "todo", Label = "To do" },
                    new RestApiWorkflowState { Id = "adventure", Label = "Adventure" },
                    new RestApiWorkflowState { Id = "danger", Label = "Danger" },
                    new RestApiWorkflowState { Id = "done", Label = "Done" },
                    new RestApiWorkflowState { Id = "at-sea", Label = "At sea" },
                    new RestApiWorkflowState { Id = "on-shore", Label = "On shore" }
                }))
                .DataService<MonkeyIslandWorkflow>();

            Stage.Description += " Select Add State to pick an unused state from the catalog. Each catalog entry can appear once in the workflow.";

            Stage.Description += " The header above the designer shows the `Name` and the `Description` the data service returns from `Retrieve`. Both are edited inline: hover a field and click the pen, or double-click it. An edited value is saved with the next autosave and reaches `Update` as part of the workflow, so it is still there after a reload.";

            Stage.Code = @"
            new ControlDataWorkflow()
            {
                Grid = _ => 20,
                GridSnap = _ => true
            }
                .State(s => s.Id(""monkeyisland"").Set(""stateCatalog"", new[]
                {
                    new RestApiWorkflowState { Id = ""at-sea"", Label = ""At sea"" },
                    new RestApiWorkflowState { Id = ""on-shore"", Label = ""On shore"" }
                }))
                .DataService<MonkeyIslandWorkflow>();";
        }
    }
}
