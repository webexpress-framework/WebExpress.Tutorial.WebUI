using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebControl;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebApp
{
    /// <summary>
    /// Represents the REST-backed password change dialog for the tutorial: the password change
    /// dialog of WebUI framing the control that posts through the service layer.
    /// </summary>
    [WebIcon<IconKey>]
    [Title("DataModalPasswordChange")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    public sealed class DataModalPasswordChange : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public DataModalPasswordChange()
        {
            Stage.AddEvent(Event.MODAL_SHOW_EVENT, Event.MODAL_HIDE_EVENT, Event.DATA_REQUESTED_EVENT, Event.DATA_ARRIVED_EVENT);

            Stage.Description = @"`ControlDataModalPasswordChange` is the `ControlModalPasswordChange` of WebUI framing the REST-backed `ControlDataPasswordChange`: the change is posted through the data service declared on the dialog, so the request passes the transport's middlewares - the confirmation prompt of an elevated endpoint, say - like every other data request. The endpoint derives from `RestApiPasswordChange`, which makes the checks every server needs (a readable request, every field filled, the repetition equal, the minimum length, a new password that differs from the current one, the current password confirmed and a lock after five wrong ones) and leaves the application four hooks: `GetAccount` names whose password it is, `VerifyPassword` checks the current one, `ValidatePassword` adds rules and `StorePassword` keeps the new one.

The endpoint of this page changes the password of the development administrator until the next start. Sign in as `admin` first.";

            Stage.Controls =
            [
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("myDataPasswordModal")
                },
                new ControlDataModalPasswordChange("myDataPasswordModal")
                {
                    Username = _ => "admin"
                }
                    .DataService<PasswordChange>()
            ];

            Stage.DarkControls =
            [
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("myDarkDataPasswordModal")
                },
                new ControlDataModalPasswordChange("myDarkDataPasswordModal")
                {
                    Username = _ => "admin"
                }
                    .DataService<PasswordChange>()
            ];

            Stage.Code = @"
            new ControlButton()
            {
                Text = _ => ""Change password"",
                Icon = _ => new IconKey(),
                BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                PrimaryAction = _ => new ActionModal(""myDataPasswordModal"")
            },
            new ControlDataModalPasswordChange(""myDataPasswordModal"")
            {
                Username = _ => ""admin""
            }
                .DataService<PasswordChange>()

            public sealed class PasswordChange : RestApiPasswordChange
            {
                protected override string GetAccount(IRequest request) => ...;
                protected override bool VerifyPassword(IRequest request, string account, string password) => ...;
                protected override bool StorePassword(IRequest request, string account, string currentPassword, string newPassword) => ...;
            }";
        }
    }
}
