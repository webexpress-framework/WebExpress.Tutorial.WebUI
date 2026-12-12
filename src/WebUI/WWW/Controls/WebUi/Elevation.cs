using System;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebControl;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebComponent;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebUri;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi
{
    /// <summary>
    /// Shows the confirmation of privileged actions from both sides: the actions and endpoints
    /// the server declares, and the prompt the transport shows on its own. The buttons send
    /// plain background requests, so the prompt that appears is not part of this page but of
    /// every page.
    /// </summary>
    [WebIcon<IconUserShield>]
    [Title("Elevation")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Elevation : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The page context.</param>
        /// <param name="componentHub">The component hub, for the addresses of the demo endpoints.</param>
        public Elevation(IPageContext pageContext, IComponentHub componentHub)
        {
            Stage.Description = @"Some actions are dangerous enough that holding the right is not enough: the caller confirms them, or proves again who they are, right before they run - much as an operating system asks before a program changes the system. An action is a class implementing `IPrivilegedAction`; the server refuses it until it was confirmed, and `webexpress.webui.Elevation` answers the refusal with a prompt and sends the very same request again. A control needs no code for it: the buttons below send ordinary background requests.

Sign in as `admin` with the password `password` to try it:

- **Consent** - resetting the leaderboard asks at least for a confirmation. The level is a minimum: the prompt always asks for the strongest proof the user can give, so `admin`, who has a password, is asked for it; a user without a stronger method would only confirm. The endpoint declares it with `[Elevation<ResetLeaderboardAction>(RequestMethod.POST)]`, so reading it stays unconfirmed. The confirmation ends after a pause of two minutes: every reset within them is not asked for and extends it.
- **Credential, single use, bound to a resource** - scuttling a ship asks for the password again. The endpoint demands it in code for the ship it was asked for, so the confirmation covers that ship only and is spent on the first scuttling.

A wrong password keeps the prompt open; five wrong ones within five minutes are throttled. A personal access token is never asked and never confirms anything. Signing out ends every confirmation.";

            string Address<T>() where T : class, WebExpress.WebCore.WebEndpoint.IEndpoint
            {
                return componentHub.SitemapManager.GetUri<T>(pageContext.ApplicationContext)?.ToString() ?? "";
            }

            ControlButton Button(string label, TypeColorButton color, string url)
            {
                return new ControlButton
                {
                    Text = _ => label,
                    BackgroundColor = _ => new PropertyColorButton(color),
                    PrimaryAction = _ => new ActionRequest(new UriEndpoint(url), "POST"),
                    Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.None, PropertySpacing.Space.Two, PropertySpacing.Space.Two, PropertySpacing.Space.None)
                };
            }

            var leaderboard = Address<ElevationLeaderboard>();
            var ship = Address<ElevationShip>();

            Stage.Controls =
            [
                new ControlText
                {
                    Text = _ => "Consent",
                    Format = _ => TypeFormatText.H5,
                    Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.None, PropertySpacing.Space.None, PropertySpacing.Space.None, PropertySpacing.Space.Two)
                },
                new ControlCard
                (
                    null,
                    Button("Reset the leaderboard", TypeColorButton.Warning, leaderboard)
                ),
                new ControlText
                {
                    Text = _ => "Credential, single use, bound to a resource",
                    Format = _ => TypeFormatText.H5,
                    Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.None, PropertySpacing.Space.None, PropertySpacing.Space.Three, PropertySpacing.Space.Two)
                },
                new ControlCard
                (
                    null,
                    [.. Array.ConvertAll(ElevationShip.Ships, name => Button($"Scuttle the {name}", TypeColorButton.Danger, $"{ship}?ship={System.Uri.EscapeDataString(name)}"))]
                )
            ];

            Stage.Code = @"
            // the action: what has to be proven, how long it holds, whether it is spent
            [Name(""webexpress.tutorial.webui:elevation.scuttle.name"")]
            [Assurance(ElevationAssurance.Credential)]
            [SingleUse]
            public sealed class ScuttleShipAction : IPrivilegedAction { }

            // declared on an endpoint, checked after its policies
            [Elevation<ResetLeaderboardAction>(RequestMethod.POST)]
            public sealed class ElevationLeaderboard : IRestApi { ... }

            // or demanded in code, bound to the resource it concerns
            componentHub.ElevationManager.Demand<ScuttleShipAction>(request, ""ship:"" + ship);";

            Stage.AddProperty
            (
                "Assurance",
                "Says what the caller has to prove. Consent is an explicit confirmation; it stops a stray click or a forged cross-site request, but not a script injected into the page. Credential asks for the password again, MultiFactor for a second factor a plugin provides with an IElevationVerifier. The level is a minimum: the one method offered is the strongest the caller has, so a caller with a password confirms a consent action with it.",
                "[Assurance(ElevationAssurance.Consent)]",
                Button("Reset the leaderboard", TypeColorButton.Warning, leaderboard)
            );

            Stage.AddProperty
            (
                "ElevationLifetime",
                "Sets after how long a pause a confirmation ends, in seconds; five minutes without the attribute, one hour at most. Every use extends it, up to eight hours, and the action runs again without a prompt.",
                "[ElevationLifetime(120)]",
                Button("Reset the leaderboard", TypeColorButton.Warning, leaderboard)
            );

            Stage.AddProperty
            (
                "SingleUse",
                "Spends the confirmation on the first execution, so every further one asks again. Two requests sent at the same moment cannot both use it.",
                "[SingleUse]",
                Button($"Scuttle the {ElevationShip.Ships[0]}", TypeColorButton.Danger, $"{ship}?ship={System.Uri.EscapeDataString(ElevationShip.Ships[0])}")
            );
        }
    }
}
