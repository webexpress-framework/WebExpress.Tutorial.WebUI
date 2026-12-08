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
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebApp
{
    /// <summary>
    /// Represents a Monkey Island themed Scrum team workload board, showing the
    /// crew of the active sprint and the story points assigned to each of them.
    /// </summary>
    [WebIcon<IconUserGroup>]
    [Title("DataScrumTeam")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    public sealed class DataScrumTeam : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page.</param>
        /// <param name="sitemapManager">The sitemap manager for URI generation.</param>
        public DataScrumTeam(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.AddEvent(Event.DATA_REQUESTED_EVENT, Event.DATA_ARRIVED_EVENT, Event.UPDATED_EVENT);

            Stage.Description = @"The `ScrumTeam` control shows the people working in the current sprint as a row of avatars badged with their story points. Only the first few people are shown inline; the rest collapse into a `+N` chip that – like the trailing total chip – opens a modal listing every person together with their story points as a table.";

            Stage.Controls =
            [
                new ControlDataScrumTeam("monkeyIslandTeam")
                {
                    MaxVisible = _ => 4,
                    ColorPoints = _ => new PropertyColorBackground("#7c3aed"),
                    ColorCompleted = _ => new PropertyColorBackground(TypeColorBackground.Success)
                }
                    .DataService<MonkeyIslandScrumTeam>()
            ];

            Stage.Code = @"
            new ControlDataScrumTeam(""monkeyIslandTeam"")
            {
                MaxVisible = _ => 4,
                ColorPoints = _ => new PropertyColorBackground(""#7c3aed""),
                ColorCompleted = _ => new PropertyColorBackground(TypeColorBackground.Success)
            }
                .DataService<MonkeyIslandScrumTeam>()";

            Stage.AddProperty
            (
                "Unit",
                @"Every member carries a `unit` (`RestApiScrumTeamMember.Unit`) that says what `Points` and `Completed` count: `RestApiScrumEstimate.Points`, the default, or `RestApiScrumEstimate.Items`. The endpoint sets it by the same rule as the sprint overview - points as soon as one item of the sprint carries an estimate, items otherwise (`RestApiScrumEstimate.UnitOf` over the items of the sprint). When every member is counted in items, the badges and the modal table show numbers of items and the total chip and the tooltips say items instead of points, as in the crew below, which took on the chores of a sprint without estimates.",
                @"The control shows items only when every member says so; a mixed answer is shown in points, because a total of points and items would add up nothing.",
                @"
                new RestApiScrumTeamMember
                {
                    Id = ""guybrush"",
                    Name = ""Guybrush Threepwood"",
                    Points = 2,     // two chores
                    Completed = 1,  // one of them done
                    Unit = RestApiScrumEstimate.Items
                };

                new ControlDataScrumTeam(""monkeyIslandTeamItems"")
                    .DataService<MonkeyIslandScrumTeamItems>();",
                new ControlDataScrumTeam("monkeyIslandTeamItems")
                    .DataService<MonkeyIslandScrumTeamItems>()
            );
        }
    }
}
