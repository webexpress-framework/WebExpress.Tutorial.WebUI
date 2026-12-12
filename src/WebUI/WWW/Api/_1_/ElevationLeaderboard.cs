using WebExpress.Tutorial.WebUI.WebElevation;
using WebExpress.WebCore.WebApplication;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebComponent;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebCore.WebRestApi;
using WebExpress.WebUI.WebNotification;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// Demonstrates a privileged action declared on the endpoint: the server refuses the reset
    /// until the caller has confirmed it, before this class runs at all, so the method below
    /// carries no check of its own. Reading the leaderboard stays unconfirmed, because the
    /// requirement names the method it applies to.
    /// </summary>
    [Title("Elevation Leaderboard")]
    [Elevation<ResetLeaderboardAction>(RequestMethod.POST)]
    public sealed class ElevationLeaderboard : IRestApi
    {
        private static int _resets;

        private readonly IComponentHub _componentHub;
        private readonly IApplicationContext _applicationContext;

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="componentHub">The component hub, for the notification shown after the reset.</param>
        /// <param name="applicationContext">The application the notification belongs to.</param>
        public ElevationLeaderboard(IComponentHub componentHub, IApplicationContext applicationContext)
        {
            _componentHub = componentHub;
            _applicationContext = applicationContext;
        }

        /// <summary>
        /// Answers how often the leaderboard was reset; no confirmation is asked for a read.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>The number of resets as json.</returns>
        [Method(RequestMethod.GET)]
        public Response Get(Request request)
        {
            return Json(_resets);
        }

        /// <summary>
        /// Resets the leaderboard. The confirmation was checked before this method was called.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>The number of resets as json.</returns>
        [Method(RequestMethod.POST)]
        public Response Reset(Request request)
        {
            var resets = System.Threading.Interlocked.Increment(ref _resets);

            // the confirmation is the whole point of the demo, so its effect is shown where the
            // caller is looking rather than in a response a background request never displays
            _componentHub?.GetComponentManager<NotificationManager>()?.AddNotification
            (
                _applicationContext,
                request,
                $"The leaderboard was reset ({resets}x). The confirmation stays in force for two minutes.",
                5000,
                "Leaderboard reset",
                type: TypeNotification.Success
            );

            return Json(resets);
        }

        /// <summary>
        /// Builds the json answer carrying the number of resets.
        /// </summary>
        /// <param name="resets">The number of resets.</param>
        /// <returns>The response.</returns>
        private static Response Json(int resets)
        {
            return new ResponseOK
            {
                Content = $"{{\"resets\":{resets}}}"
            }.AddHeaderContentType("application/json");
        }
    }
}
