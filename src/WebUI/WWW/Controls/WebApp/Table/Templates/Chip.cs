using WebExpress.Tutorial.WebUI.Model;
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
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebApp.Table.Templates
{
    /// <summary>
    /// Represents the chip template of the REST table control for the tutorial.
    /// </summary>
    [WebIcon<IconTag>]
    [Title("Chip-Template")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    [Domain<Character>]
    public sealed class Chip : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">
        /// The context of the page where the table control is used.
        /// </param>
        /// <param name="sitemapManager">
        /// The sitemap manager for managing site navigation.
        /// </param>
        public Chip(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.Description = @"The `Chip` template shows the values of a cell as chips. The endpoint answers the ids, several separated by a semicolon, and the template gives each id its text and its color, so the data stays independent of the language. An id without an item is shown as it is. Instead of ids a cell may carry a list of `RestApiTableCellChip`, each with its own text, picture or icon and color. The template is read-only.";

            Stage.Controls =
            [
                new ControlDataTable("myTable")
                {
                    PageSize = _=> 5
                }
                    .DataService<MonkeyIslandCharacterTableChip>(),
            ];

            Stage.DarkControls =
            [
                new ControlDataTable("myTableDark")
                {
                    PageSize = _=> 5
                }
                    .DataService<MonkeyIslandCharacterTableChip>()
            ];

            Stage.Code = @"
                new ControlDataTable(""myTable"")
                {
                    PageSize = _=> 5
                }
                    .DataService<MonkeyIslandCharacterTableChip>()

                // in the endpoint
                protected override IRestApiTableColumnTemplate CreateTemplate(IRequest request) =>
                    new RestApiTableColumnTemplateChip()
                    {
                        Items =
                        [
                            new RestApiTableColumnTemplateItem() { Id = ""pirate"", Text = ""Pirate"", Color = ""primary"" },
                            new RestApiTableColumnTemplateItem() { Id = ""ghost"", Text = ""Ghost"", Color = ""#7c3aed"" }
                        ]
                    };";
        }
    }
}
