using System.Collections.Generic;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi.Table.Templates
{
    /// <summary>
    /// Represents the code template of a table control for the tutorial.
    /// </summary>
    [WebIcon<IconCode>]
    [Title("Code-Template")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Code : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Code()
        {
            Stage.Description = @"The `Code` template shows an identifier, a key or a query in a fixed-width font, so that similar characters are easy to tell apart. The value is always text: markup in it is shown, never interpreted. The template is read-only.";

            Stage.Controls =
            [
                new ControlTable("myTable")
                    .AddColumns(CreateColumns(new ControlTableTemplateCode()))
                    .AddRows(CreateRows())
            ];

            Stage.DarkControls =
            [
                new ControlTable("myTableDark")
                    .AddColumns(CreateColumns(new ControlTableTemplateCode()))
                    .AddRows(CreateRows())
            ];

            Stage.Code = @"
                new ControlTable(""myTable"")
                    .AddColumns(new ControlTableColumnTemplate(""myColumn1"", new ControlTableTemplateCode())
                    {
                        Title = _ => ""Key""
                    })
                    .AddRows(new ControlTableRow(""myRow1"").Add(new ControlTableCell() { Text = _ => ""SCUMM-1990"" }))";
        }

        /// <summary>
        /// Creates the column the template renders.
        /// </summary>
        /// <param name="template">The template.</param>
        /// <returns>The configured table columns.</returns>
        private static IEnumerable<IControlTableColumn> CreateColumns(ControlTableTemplateCode template)
        {
            yield return new ControlTableColumnTemplate("myColumn1", template)
            {
                Title = _ => "Key",
                Icon = _ => new IconCode()
            };
        }

        /// <summary>
        /// Generates the demo rows.
        /// </summary>
        /// <returns>The generated rows.</returns>
        private static IEnumerable<IControlTableRow> CreateRows()
        {
            yield return new ControlTableRow("myRow1").Add(new ControlTableCell() { Text = _ => "SCUMM-1990" });
            yield return new ControlTableRow("myRow2").Add(new ControlTableCell() { Text = _ => "name ~ \"Threepwood\"" });
            yield return new ControlTableRow("myRow3").Add(new ControlTableCell() { Text = _ => "<insult> && <retort>" });
        }
    }
}
