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
    /// Represents the check template of a table control for the tutorial.
    /// </summary>
    [WebIcon<IconCheck>]
    [Title("Check-Template")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Check : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Check()
        {
            Stage.Description = @"The `Check` template shows a boolean cell as a check mark: a true value (`True`, `true` or `1`) shows the mark, any other value leaves the cell empty. The template is read-only.";

            Stage.Controls =
            [
                new ControlTable("myTable")
                    .AddColumns(CreateColumns(new ControlTableTemplateCheck()))
                    .AddRows(CreateRows())
            ];

            Stage.DarkControls =
            [
                new ControlTable("myTableDark")
                    .AddColumns(CreateColumns(new ControlTableTemplateCheck()))
                    .AddRows(CreateRows())
            ];

            Stage.Code = @"
                new ControlTable(""myTable"")
                    .AddColumns(new ControlTableColumnTemplate(""myColumn1"", new ControlTableTemplateCheck())
                    {
                        Title = _ => ""Pirate""
                    })
                    .AddRows(new ControlTableRow(""myRow1"").Add(new ControlTableCell() { Text = _ => ""true"" }))";

            Stage.AddProperty
            (
                "Icon",
                "Replaces the check mark by the icon with the given class.",
                "Icon = _ => \"fas fa-lock\"",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateCheck() { Icon = _ => "fas fa-lock" })).AddRows(CreateRows())
            );

            Stage.AddProperty
            (
                "Label",
                "Names what a set mark means, as tooltip and for screen readers.",
                "Label = _ => \"Passed the three trials\"",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateCheck() { Label = _ => "Passed the three trials" })).AddRows(CreateRows())
            );
        }

        /// <summary>
        /// Creates the column the template renders.
        /// </summary>
        /// <param name="template">The template.</param>
        /// <returns>The configured table columns.</returns>
        private static IEnumerable<IControlTableColumn> CreateColumns(ControlTableTemplateCheck template)
        {
            yield return new ControlTableColumnTemplate("myColumn1", template)
            {
                Title = _ => "Pirate",
                Icon = _ => new IconCheck()
            };
        }

        /// <summary>
        /// Generates the demo rows.
        /// </summary>
        /// <returns>The generated rows.</returns>
        private static IEnumerable<IControlTableRow> CreateRows()
        {
            yield return new ControlTableRow("myRow1").Add(new ControlTableCell() { Text = _ => "true" });
            yield return new ControlTableRow("myRow2").Add(new ControlTableCell() { Text = _ => "false" });
            yield return new ControlTableRow("myRow3").Add(new ControlTableCell() { Text = _ => "1" });
        }
    }
}
