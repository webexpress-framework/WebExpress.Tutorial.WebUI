using System.Linq;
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
    /// Represents the hierarchy editor for the tutorial, which reorganizes a hierarchy read in pages.
    /// </summary>
    [WebIcon<IconFolderTree>]
    [Title("DataHierarchyEditor")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    public sealed class DataHierarchyEditor : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page where the editor is used.</param>
        /// <param name="sitemapManager">The sitemap manager for managing site navigation.</param>
        public DataHierarchyEditor(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            var monkeyHead = ViewModel.MonkeyIslandLocations.First(x => x.Text == "Giant Stone Monkey Head").Id.ToString();

            Stage.AddEvent
            (
                Event.CHANGE_VALUE_EVENT,
                Event.CHANGE_VISIBILITY_EVENT,
                Event.MOVE_EVENT,
                Event.TASK_START_EVENT,
                Event.TASK_FINISH_EVENT,
                Event.DATA_ERROR_EVENT
            );

            Stage.Description = @"A `DataHierarchyEditor` reorganizes a hierarchy that a REST API delivers in pages. The `DataTree` is made for navigating and moves one node at a time; the editor is made for moving nodes around, many at once and over any distance. Every level is read in pages, so a level of thousands of nodes costs one page until the reader asks for more. Every node shows how many children it has. A search finds nodes on every level and shows the path of each match. Tick rows of one level (shift-click ticks a range) and move them with the bar below the list: either to the top level, or below a parent you pick by searching for it. Or drag a row - together with every ticked row when it is ticked - onto another row to nest it, or onto the zone above the list to move it to the top level. The endpoint derives from `RestApiHierarchyEditor<T>`: here `MonkeyIslandLocationHierarchy` answers the islands as the top level and their locations below them, and lets every node go anywhere. The one move it refuses is the one every hierarchy refuses: a node below itself or below one of its descendants. The editor knows that rule as well, so it marks such a drop target as blocked and greys it out in the picker; the endpoint still checks it, and a node it refuses is listed with its reason while the other nodes of the move still move.";

            Stage.Controls =
            [
                new ControlDataHierarchyEditor("myHierarchyEditor")
                    .DataService<MonkeyIslandLocationHierarchy>()
            ];

            Stage.Code = @"
            new ControlDataHierarchyEditor(""myHierarchyEditor"")
                .DataService<MonkeyIslandLocationHierarchy>();

            public sealed class MonkeyIslandLocationHierarchy : RestApiHierarchyEditor<Location>
            {
                protected override RestApiHierarchyEditorPage RetrieveLevel(string parentId, int offset, int limit, IQueryContext context, IRequest request)
                    => Page(ChildrenOf(parentId), offset, limit);

                protected override RestApiHierarchyEditorPage Search(string text, int offset, int limit, IQueryContext context, IRequest request)
                    => Page(Matches(text), offset, limit);

                protected override RestApiHierarchyEditorNode RetrieveNode(string id, IQueryContext context, IRequest request)
                    => Exists(id) ? Node(id) : null;

                protected override string MoveNode(RestApiHierarchyEditorNode node, RestApiHierarchyEditorNode parent, IQueryContext context, IRequest request)
                    => Move(node.Id, parent?.Id);
            }";

            Stage.AddProperty
            (
                "Selected",
                "The `Selected` property names the node the editor opens on. Its path is opened with a single request and the node is marked as the current one, so a dialog opened from a node starts where the reader was. Here the editor opens at the Giant Stone Monkey Head, which lies below Monkey Island.",
                "Selected = _ => monkeyHead",
                new ControlDataHierarchyEditor("mySelectedHierarchyEditor")
                {
                    Selected = _ => monkeyHead
                }
                    .DataService<MonkeyIslandLocationHierarchy>()
            );

            Stage.AddProperty
            (
                "PageSize",
                "The `PageSize` property sets the number of nodes the editor asks for per page, and the endpoint bounds it. A level that holds more nodes offers the rest with *Show more*. A small page makes the paging visible: open an island to see it.",
                "PageSize = _ => 3",
                new ControlDataHierarchyEditor("myPagedHierarchyEditor")
                {
                    PageSize = _ => 3
                }
                    .DataService<MonkeyIslandLocationHierarchy>()
            );

            Stage.AddProperty
            (
                "Movable",
                "With `Movable` off, the editor is a paged, searchable view of the hierarchy: no drag, no move buttons, no bar. Ticking still announces the ticked ids, so the view can serve as a picker of several nodes.",
                "Movable = _ => false",
                new ControlDataHierarchyEditor("myReadonlyHierarchyEditor")
                {
                    Movable = _ => false
                }
                    .DataService<MonkeyIslandLocationHierarchy>()
            );
        }
    }
}
