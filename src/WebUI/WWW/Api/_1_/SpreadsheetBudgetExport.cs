using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebCore.WebResource;
using WebExpress.WebUI.WebXlsx;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// Offers the budget of the spreadsheet tutorial as an Excel workbook.
    /// </summary>
    /// <remarks>
    /// The spreadsheet saves its workbook through <see cref="SpreadsheetBudget"/>; this resource
    /// converts the saved state, so a change made in the browser appears in the download. The
    /// conversion takes over values, formulas, formats, merges, frozen panes, sizes and comments.
    /// </remarks>
    [Title("Spreadsheet budget as Excel")]
    public sealed class SpreadsheetBudgetExport : IResource, IPublicEndpoint
    {
        /// <summary>
        /// Converts the budget and returns it as a download.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>The response carrying the workbook.</returns>
        public IResponse Process(IRequest request)
        {
            var workbook = XlsxWorkbook.FromSpreadsheet(SpreadsheetBudget.Current());
            workbook.Properties.Title = "Budget";
            workbook.Properties.Author = "WebExpress tutorial";

            return workbook.ToResponse("budget");
        }

        /// <summary>
        /// Releases the resources of the endpoint.
        /// </summary>
        public void Dispose()
        {
        }
    }
}
