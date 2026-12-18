using System;
using System.Globalization;
using WebExpress.WebCore.WebApplication;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebComponent;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebCore.WebRestApi;
using WebExpress.WebUI.WebNotification;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// Tutorial helper endpoint that manually triggers a popup notification.
    /// Called by the buttons on the
    /// <c>WebExpress.Tutorial.WebUI.WWW.Controls.WebApp.PopupNotification</c>
    /// demo page so the WebSocket-based popup pipeline can be exercised in
    /// the browser.
    /// </summary>
    /// <remarks>
    /// Query parameters:
    /// <list type="bullet">
    ///   <item><c>type</c> - bootstrap alert class (e.g. <c>alert-success</c>).</item>
    ///   <item><c>heading</c> - alert heading text.</item>
    ///   <item><c>message</c> - alert body html.</item>
    ///   <item><c>durability</c> - lifetime in ms (-1 = indefinite).</item>
    ///   <item><c>headingIcon</c> - optional icon in front of the heading, a symbolic name of the icon set.</item>
    ///   <item><c>icon</c> - optional address of a picture shown beside the message.</item>
    ///   <item><c>scope</c> - <c>global</c> or <c>session</c>.</item>
    /// </list>
    /// </remarks>
    [Title("Popup Notification Trigger")]
    public sealed class PopupTrigger : IRestApi, IPublicEndpoint
    {
        private readonly IComponentHub _componentHub;
        private readonly IApplicationContext _applicationContext;

        /// <summary>
        /// Initializes a new instance.
        /// </summary>
        /// <param name="componentHub">The component hub.</param>
        /// <param name="applicationContext">The application context.</param>
        public PopupTrigger(IComponentHub componentHub, IApplicationContext applicationContext)
        {
            _componentHub = componentHub;
            _applicationContext = applicationContext;
        }

        /// <summary>
        /// Creates a popup notification with the parameters carried in the
        /// query string and lets the
        /// <c>PopupNotificationDispatcher</c> push it through the WebSocket.
        /// </summary>
        /// <param name="request">The request.</param>
        [Method(RequestMethod.GET)]
        public Response Trigger(Request request)
        {
            var manager = _componentHub?.GetComponentManager<NotificationManager>();
            if (manager == null)
            {
                return new ResponseOK();
            }

            string Parameter(string name)
            {
                return request.GetParameter(name)?.Value;
            }

            var rawType = Parameter("type") ?? "Light";
            if (!Enum.TryParse<TypeNotification>(rawType, true, out var type))
            {
                type = TypeNotification.Light;
            }

            var heading = Parameter("heading") ?? "Tutorial Notification";
            var message = Parameter("message") ?? "This popup was triggered through the WebSocket pipeline.";

            var durability = -1;
            var rawDurability = Parameter("durability");
            if (!string.IsNullOrEmpty(rawDurability))
            {
                int.TryParse(rawDurability, NumberStyles.Integer, CultureInfo.InvariantCulture, out durability);
            }

            var headingIcon = Parameter("headingIcon");
            var icon = Parameter("icon");

            var scope = Parameter("scope") ?? "global";

            // the demo is open to visitors who are not signed in, but a global notification with
            // a message of their choosing would reach every user, so theirs stays in their session
            var signedIn = _componentHub?.IdentityManager?.GetCurrentIdentity(request) is not null;

            if (!signedIn || string.Equals(scope, "session", StringComparison.OrdinalIgnoreCase))
            {
                manager.AddNotification
                (
                    _applicationContext,
                    request,
                    message,
                    durability,
                    heading,
                    icon: icon,
                    type: type,
                    headingIcon: headingIcon
                );
            }
            else
            {
                manager.AddNotification
                (
                    _applicationContext,
                    message,
                    durability,
                    heading,
                    icon: icon,
                    type: type,
                    headingIcon: headingIcon
                );
            }

            // The caller is expected to stay on its current page and issue this
            // as a background request: the freshly created notification reaches
            // every connected client - the caller included - through the
            // MessageQueue WebSocket, so there is nothing to render here.
            // Redirecting the caller back would reload (and briefly unload) the
            // very page that is meant to receive the live push.
            return new ResponseOK
            {
                Content = "{\"status\":\"ok\"}"
            }.AddHeaderContentType("application/json");
        }
    }
}
