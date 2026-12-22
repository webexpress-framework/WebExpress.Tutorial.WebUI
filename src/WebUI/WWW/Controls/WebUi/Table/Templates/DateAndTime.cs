using System;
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
    /// Represents the datetime template of a table control for the tutorial.
    /// </summary>
    [WebIcon<IconClock>]
    [Title("DateTime-Template")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class DateAndTime : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public DateAndTime()
        {
            Stage.Description = @"The `DateTime` template shows a moment in the time zone and the notation of the reader. The cell carries the moment in UTC, which `ControlTableTemplateDateTime.ToValue` writes; the browser converts it. A value that is no moment is shown as it is. The template is read-only.";

            Stage.Controls =
            [
                new ControlTable("myTable")
                    .AddColumns(CreateColumns(new ControlTableTemplateDateTime()))
                    .AddRows(CreateRows())
            ];

            Stage.DarkControls =
            [
                new ControlTable("myTableDark")
                    .AddColumns(CreateColumns(new ControlTableTemplateDateTime()))
                    .AddRows(CreateRows())
            ];

            Stage.Code = @"
                new ControlTable(""myTable"")
                    .AddColumns(new ControlTableColumnTemplate(""myColumn1"", new ControlTableTemplateDateTime())
                    {
                        Title = _ => ""Last seen""
                    })
                    .AddRows(new ControlTableRow(""myRow1"").Add(new ControlTableCell() { Text = _ => ControlTableTemplateDateTime.ToValue(new System.DateTime(1990, 10, 15, 9, 42, 10, DateTimeKind.Utc)) }))";

            Stage.AddProperty
            (
                "Show",
                "Selects the part of the moment the cell shows: date and time, the date or the time.",
                "Show = _ => TypeTableDateTime.Date",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateDateTime() { Show = _ => TypeTableDateTime.Date })).AddRows(CreateRows())
            );

            Stage.AddProperty
            (
                "Seconds",
                "Adds the seconds to the time.",
                "Seconds = _ => true",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateDateTime() { Seconds = _ => true })).AddRows(CreateRows())
            );

            Stage.AddProperty
            (
                "Relative",
                "Shows the distance to now, for example *3 days ago*. The moment itself is the tooltip.",
                "Relative = _ => true",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateDateTime() { Relative = _ => true })).AddRows(CreateRows())
            );

            Stage.AddProperty
            (
                "TimeZone",
                "Fixes the time zone of the column by its IANA name. Without it every reader sees their own time.",
                "TimeZone = _ => \"America/Jamaica\"",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateDateTime() { TimeZone = _ => "America/Jamaica" })).AddRows(CreateRows())
            );

            Stage.AddProperty
            (
                "Format",
                "Fixes the notation of the column. Without it the notation follows the language of the reader.",
                "Format = _ => \"yyyy-MM-dd HH:mm\"",
                new ControlTable().AddColumns(CreateColumns(new ControlTableTemplateDateTime() { Format = _ => "yyyy-MM-dd HH:mm" })).AddRows(CreateRows())
            );
        }

        /// <summary>
        /// Creates the column the template renders.
        /// </summary>
        /// <param name="template">The template.</param>
        /// <returns>The configured table columns.</returns>
        private static IEnumerable<IControlTableColumn> CreateColumns(ControlTableTemplateDateTime template)
        {
            yield return new ControlTableColumnTemplate("myColumn1", template)
            {
                Title = _ => "Last seen",
                Icon = _ => new IconClock()
            };
        }

        /// <summary>
        /// Generates the demo rows.
        /// </summary>
        /// <returns>The generated rows.</returns>
        private static IEnumerable<IControlTableRow> CreateRows()
        {
            yield return new ControlTableRow("myRow1").Add(new ControlTableCell() { Text = _ => ControlTableTemplateDateTime.ToValue(new System.DateTime(1990, 10, 15, 9, 42, 10, DateTimeKind.Utc)) });
            yield return new ControlTableRow("myRow2").Add(new ControlTableCell() { Text = _ => ControlTableTemplateDateTime.ToValue(new System.DateTime(1991, 12, 1, 18, 30, 0, DateTimeKind.Utc)) });
            yield return new ControlTableRow("myRow3").Add(new ControlTableCell() { Text = _ => ControlTableTemplateDateTime.ToValue(new System.DateTime(2022, 9, 19, 12, 5, 45, DateTimeKind.Utc)) });
        }
    }
}
