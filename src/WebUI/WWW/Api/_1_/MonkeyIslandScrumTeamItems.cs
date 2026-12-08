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
    /// Provides the Monkey Island themed team workload of a sprint whose items
    /// carry no estimate. Backs the unit example of the <c>ControlDataScrumTeam</c>
    /// control: every member is answered in the unit
    /// <see cref="RestApiScrumEstimate.Items"/>, so the points and completed
    /// values are numbers of items.
    /// </summary>
    [Segment("scrum-team-items")]
    [Title("Monkey Island Scrum Team (items)")]
    public sealed class MonkeyIslandScrumTeamItems : IRestApi, IPublicEndpoint
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // the crew of "Sprint Grog 1" with the chores each of them took on; the
        // items sum to the five chores of the sprint, two of them done
        private static readonly IReadOnlyList<RestApiScrumTeamMember> _crew =
        [
            new() { Id = "guybrush", Name = "Guybrush Threepwood", Team = "Crew of the Sea Monkey", Initials = "GT", Color = "#1d4ed8", Points = 2, Completed = 1, Unit = RestApiScrumEstimate.Items },
            new() { Id = "carla",    Name = "Carla",               Team = "Sword Masters",          Initials = "CA", Color = "#be185d", Points = 1, Completed = 1, Unit = RestApiScrumEstimate.Items },
            new() { Id = "otis",     Name = "Otis",                Team = "Mêlée Jail",             Initials = "OT", Color = "#047857", Points = 1, Completed = 0, Unit = RestApiScrumEstimate.Items },
            new() { Id = "meathook", Name = "Meathook",            Team = "Hook Island",            Initials = "MH", Color = "#b45309", Points = 1, Completed = 0, Unit = RestApiScrumEstimate.Items }
        ];

        /// <summary>
        /// Handles <c>GET {base}</c>: returns the people working in the sprint
        /// together with the number of their items.
        /// </summary>
        /// <param name="request">The incoming request.</param>
        /// <returns>The HTTP response.</returns>
        [Method(RequestMethod.GET)]
        public IResponse Retrieve(IRequest request)
        {
            var json = JsonSerializer.Serialize(_crew, _jsonOptions);

            return new ResponseOK
            {
                Content = Encoding.UTF8.GetBytes(json)
            }
                .AddHeaderContentType("application/json");
        }
    }
}
