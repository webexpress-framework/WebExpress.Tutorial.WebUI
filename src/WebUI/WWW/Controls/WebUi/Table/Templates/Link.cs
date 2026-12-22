using System.Collections.Generic;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebUri;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi.Table.Templates
{
    /// <summary>
    /// Represents the link template of a table control for the tutorial.
    /// </summary>
    [WebIcon<IconLink>]
    [Title("Link-Template")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Link : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Link()
        {
            Stage.Description = @"The `Link` template shows the text of a cell as a link to the address the cell names in `Uri`. A cell without an address is shown as text, and only addresses with a safe scheme are followed. The template is read-only.";

            Stage.Controls =
            [
                new ControlTable("myTable")
                    .AddColumns(CreateColumns(new ControlTableTemplateLink()))
                    .AddRows(CreateRows())
            ];

            Stage.DarkControls =
            [
                new ControlTable("myTableDark")
                    .AddColumns(CreateColumns(new ControlTableTemplateLink()))
                    .AddRows(CreateRows())
            ];

            Stage.Code = @"
                new ControlTable(""myTable"")
                    .AddColumns(new ControlTableColumnTemplate(""myColumn1"", new ControlTableTemplateLink())
                    {
                        Title = _ => ""Place""
                    })
                    .AddRows(new ControlTableRow(""myRow1"").Add(new ControlTableCell() { Text = _ => ""Mêlée Island"", Uri = _ => new UriEndpoint(""https://example.com/melee-island"") }))";
        }

        /// <summary>
        /// Creates the column the template renders.
        /// </summary>
        /// <param name="template">The template.</param>
        /// <returns>The configured table columns.</returns>
        private static IEnumerable<IControlTableColumn> CreateColumns(ControlTableTemplateLink template)
        {
            yield return new ControlTableColumnTemplate("myColumn1", template)
            {
                Title = _ => "Place",
                Icon = _ => new IconLink()
            };
        }

        /// <summary>
        /// Generates the demo rows.
        /// </summary>
        /// <returns>The generated rows.</returns>
        private static IEnumerable<IControlTableRow> CreateRows()
        {
            yield return new ControlTableRow("myRow1").Add(new ControlTableCell() { Text = _ => "Mêlée Island", Uri = _ => new UriEndpoint("https://example.com/melee-island") });
            yield return new ControlTableRow("myRow2").Add(new ControlTableCell() { Text = _ => "Monkey Island", Uri = _ => new UriEndpoint("https://example.com/monkey-island") });
            yield return new ControlTableRow("myRow3").Add(new ControlTableCell() { Text = _ => "An island nobody has found" });
        }
    }
}
