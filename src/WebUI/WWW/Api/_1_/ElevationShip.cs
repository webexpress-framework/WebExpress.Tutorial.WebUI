using System;
using System.Linq;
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
    /// Demonstrates a privileged action demanded in code: which ship is scuttled is known only
    /// from the request, so the confirmation is bound to that ship. A confirmation given for
    /// the Sea Monkey cannot be spent on the Mad Monkey.
    /// </summary>
    [Title("Elevation Ship")]
    public sealed class ElevationShip : IRestApi
    {
        /// <summary>
        /// The ships that can be scuttled; another name is refused before anybody is asked.
        /// </summary>
        public static readonly string[] Ships = ["Sea Monkey", "Mad Monkey", "Limping LeChuck"];

        private readonly IComponentHub _componentHub;
        private readonly IApplicationContext _applicationContext;

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="componentHub">The component hub, for the elevation manager and the notification.</param>
        /// <param name="applicationContext">The application the notification belongs to.</param>
        public ElevationShip(IComponentHub componentHub, IApplicationContext applicationContext)
        {
            _componentHub = componentHub;
            _applicationContext = applicationContext;
        }

        /// <summary>
        /// Scuttles the ship named by the parameter ship.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>The scuttled ship as json, or 400 for an unknown ship.</returns>
        [Method(RequestMethod.POST)]
        public Response Scuttle(Request request)
        {
            var name = request.GetParameter("ship")?.Value;
            var ship = Ships.FirstOrDefault(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));

            // the subject is checked before the demand, so nobody is asked to confirm an
            // action that would fail anyway
            if (ship is null)
            {
                return new ResponseBadRequest();
            }

            // throws ElevationRequiredException; the server answers it with the challenge
            // the confirmation prompt is built from
            _componentHub.ElevationManager.Demand<ScuttleShipAction>(request, "ship:" + ship);

            _componentHub.GetComponentManager<NotificationManager>()?.AddNotification
            (
                _applicationContext,
                request,
                $"The {ship} was scuttled. The confirmation is spent: the next ship asks again.",
                5000,
                "Ship scuttled",
                type: TypeNotification.Danger
            );

            return new ResponseOK
            {
                Content = $"{{\"scuttled\":\"{ship}\"}}"
            }.AddHeaderContentType("application/json");
        }
    }
}
