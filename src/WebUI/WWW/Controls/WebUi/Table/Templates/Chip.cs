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
    /// Represents the chip template of a table control for the tutorial.
    /// </summary>
    [WebIcon<IconTag>]
    [Title("Chip-Template")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Chip : PageControl
    {
        private static readonly ControlTableTemplateChipItem[] _items =
        [
            new("pirate", "Pirate", "primary"),
            new("governor", "Governor", "success"),
            new("ghost", "Ghost", "#7c3aed")
        ];

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Chip()
        {
            Stage.Description = @"The `Chip` template shows the values of a cell as chips. The cell carries the ids, several separated by a semicolon; `Items` gives each id its text and its color, so the data stays independent of the language. An id without an item is shown as it is. A color is one of the names of the theme or a hexadecimal value. The template is read-only.";

            Stage.Controls =
            [
                new ControlTable("myTable")
                    .AddColumns(CreateColumns(new ControlTableTemplateChip() { Items = _ => _items }))
                    .AddRows(CreateRows())
            ];

            Stage.DarkControls =
            [
                new ControlTable("myTableDark")
                    .AddColumns(CreateColumns(new ControlTableTemplateChip() { Items = _ => _items }))
                    .AddRows(CreateRows())
            ];

            Stage.Code = @"
                new ControlTable(""myTable"")
                    .AddColumns(new ControlTableColumnTemplate(""myColumn1"", new ControlTableTemplateChip() { Items = _ => [new(""pirate"", ""Pirate"", ""primary"")] })
                    {
                        Title = _ => ""Role""
                    })
                    .AddRows(new ControlTableRow(""myRow1"").Add(new ControlTableCell() { Text = _ => ""pirate"" }))";

            Stage.AddProperty
            (
                "Items",
                "Names the known values with text and color.",
                "Items = _ => _items",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateChip() { Items = _ => _items })).AddRows(CreateRows())
            );

            Stage.AddProperty
            (
                "Color",
                "The color of the chips whose item names none.",
                "Color = _ => \"warning\"",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateChip() { Color = _ => "warning" })).AddRows(CreateRows())
            );

            Stage.AddProperty
            (
                "Solid",
                "Fills the chips instead of tinting them.",
                "Items = _ => _items, Solid = _ => true",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateChip() { Items = _ => _items, Solid = _ => true })).AddRows(CreateRows())
            );
        }

        /// <summary>
        /// Creates the column the template renders.
        /// </summary>
        /// <param name="template">The template.</param>
        /// <returns>The configured table columns.</returns>
        private static IEnumerable<IControlTableColumn> CreateColumns(ControlTableTemplateChip template)
        {
            yield return new ControlTableColumnTemplate("myColumn1", template)
            {
                Title = _ => "Role",
                Icon = _ => new IconTag()
            };
        }

        /// <summary>
        /// Generates the demo rows.
        /// </summary>
        /// <returns>The generated rows.</returns>
        private static IEnumerable<IControlTableRow> CreateRows()
        {
            yield return new ControlTableRow("myRow1").Add(new ControlTableCell() { Text = _ => "pirate" });
            yield return new ControlTableRow("myRow2").Add(new ControlTableCell() { Text = _ => "governor;pirate" });
            yield return new ControlTableRow("myRow3").Add(new ControlTableCell() { Text = _ => "ghost" });
        }
    }
}
