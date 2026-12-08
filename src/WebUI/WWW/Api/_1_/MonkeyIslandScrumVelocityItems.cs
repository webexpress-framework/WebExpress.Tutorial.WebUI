using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebCore.WebRestApi;
using WebExpress.WebCore.WebStatusPage;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// Provides the Monkey Island themed history of a team that does not estimate.
    /// Backs the unit example of the <c>ControlDataScrumVelocity</c> control: every
    /// sprint is answered in the unit <see cref="RestApiScrumEstimate.Items"/>, so
    /// the committed and completed values are numbers of items.
    /// </summary>
    [Segment("scrum-velocity-items")]
    [Title("Monkey Island Scrum Velocity (items)")]
    public sealed class MonkeyIslandScrumVelocityItems : IRestApi, IPublicEndpoint
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // the closed chore sprints, oldest first, counted in items
        private static readonly IReadOnlyList<RestApiScrumVelocitySprint> _history =
        [
            new() { Id = "g1", Name = "Sprint Grog 1",   Committed = 6, Completed = 5, Unit = RestApiScrumEstimate.Items },
            new() { Id = "g2", Name = "Sprint Grog 2",   Committed = 7, Completed = 7, Unit = RestApiScrumEstimate.Items },
            new() { Id = "g3", Name = "Sprint Grog 3",   Committed = 5, Completed = 3, Unit = RestApiScrumEstimate.Items },
            new() { Id = "g4", Name = "Sprint Grog 4",   Committed = 8, Completed = 7, Unit = RestApiScrumEstimate.Items },
            new() { Id = "g5", Name = "Sprint Grog 5",   Committed = 6, Completed = 6, Unit = RestApiScrumEstimate.Items }
        ];

        /// <summary>
        /// Handles <c>GET {base}</c>: returns the recent sprints together with
        /// their committed and completed number of items.
        /// </summary>
        /// <param name="request">The incoming request.</param>
        /// <returns>The HTTP response.</returns>
        [Method(RequestMethod.GET)]
        public IResponse Retrieve(IRequest request)
        {
            var json = JsonSerializer.Serialize(_history, _jsonOptions);

            return new ResponseOK
            {
                Content = Encoding.UTF8.GetBytes(json)
            }
                .AddHeaderContentType("application/json");
        }
    }
}
