using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi.Modal
{
    /// <summary>
    /// Represents the password change dialog for the tutorial: the password change control
    /// framed by a modal, so a signed-in user replaces their password on top of the page.
    /// </summary>
    [WebIcon<IconKey>]
    [Title("ModalPasswordChange")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class ModalPasswordChange : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page where the dialog is used.</param>
        /// <param name="sitemapManager">The sitemap manager that resolves the address of the endpoint.</param>
        public ModalPasswordChange(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.AddEvent(Event.MODAL_SHOW_EVENT, Event.MODAL_HIDE_EVENT, Event.DATA_REQUESTED_EVENT, Event.DATA_ARRIVED_EVENT);

            Stage.Description = @"`ControlModalPasswordChange` frames the `ControlPasswordChange` with a dialog, so a signed-in user replaces their password on top of the page they are on. The control asks for the current password, the new one and its repetition, checks what the browser can check - every field filled, the minimum length, the repetition equal, a new password that differs from the current one - and posts `{ currentPassword, newPassword, confirmPassword }` as JSON to `Uri`. The endpoint answers `{ success, message, field }`: a refusal is shown above the fields and the field it names is marked; a success reloads the page or follows `RedirectUri`. As with the login dialog, the title bar names the dialog and the footer carries the submit button ahead of the close button, and every opening starts with empty fields.

The endpoint of this page derives from `RestApiPasswordChange` of WebApp and changes the password of the development administrator until the next start. It answers signed-in callers only: sign in as `admin` first.";

            Stage.Controls =
            [
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("myPasswordModal")
                },
                new ControlModalPasswordChange("myPasswordModal")
                {
                    Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext)
                }
            ];

            Stage.DarkControls =
            [
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("myDarkPasswordModal")
                },
                new ControlModalPasswordChange("myDarkPasswordModal")
                {
                    Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext)
                }
            ];

            Stage.Code = @"
            new ControlButton()
            {
                Text = _ => ""Change password"",
                Icon = _ => new IconKey(),
                BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                PrimaryAction = _ => new ActionModal(""myPasswordModal"")
            },
            new ControlModalPasswordChange(""myPasswordModal"")
            {
                Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext)
            }";

            Stage.AddProperty
            (
                "Description",
                @"A text above the fields, for example why the password has to be changed now. It takes an i18n key.",
                "Description = _ => \"Your password was set by an administrator. Choose one of your own.\"",
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("descriptionPasswordModal")
                },
                new ControlModalPasswordChange("descriptionPasswordModal")
                {
                    Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext),
                    Description = _ => "Your password was set by an administrator. Choose one of your own."
                }
            );

            Stage.AddProperty
            (
                "MinimumLength",
                @"The minimum length the browser checks and names below the new password. It is a convenience only: the endpoint decides, and `RestApiPasswordChange` refuses passwords shorter than its own `MinimumLength` (8 unless overridden).",
                "MinimumLength = _ => 12",
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("lengthPasswordModal")
                },
                new ControlModalPasswordChange("lengthPasswordModal")
                {
                    Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext),
                    MinimumLength = _ => 12
                }
            );

            Stage.AddProperty
            (
                "Username",
                @"The login name of the account. It is not shown; it fills a hidden field that tells password managers which entry the new password belongs to.",
                "Username = _ => \"admin\"",
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("usernamePasswordModal")
                },
                new ControlModalPasswordChange("usernamePasswordModal")
                {
                    Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext),
                    Username = _ => "admin"
                }
            );

            Stage.AddProperty
            (
                "RequireCurrentPassword",
                @"Whether the current password is asked for. It is by default, because a session left open must not be enough to take over the account. An application that has confirmed the user otherwise - through a one-time link, say - can leave it out; its endpoint must then not ask for it either (`RestApiPasswordChange.RequireCurrentPassword`), which the endpoint of this page does, so the change below is refused.",
                "RequireCurrentPassword = _ => false",
                new ControlButton()
                {
                    Text = _ => "Set password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("currentPasswordModal")
                },
                new ControlModalPasswordChange("currentPasswordModal")
                {
                    Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext),
                    RequireCurrentPassword = _ => false
                }
            );

            Stage.AddProperty
            (
                "AutoShow",
                @"Opens the dialog together with the page, for a password the application requires to be changed before anything else - after an administrator set it, for example.",
                "AutoShow = _ => mustChange",
                new ControlText()
                {
                    Text = _ => "The dialog opens as soon as the page has loaded when AutoShow answers true.",
                    TextColor = _ => new PropertyColorText(TypeColorText.Secondary)
                }
            );

            Stage.AddProperty
            (
                "Size",
                @"The size of the dialog, as with every modal. Three fields need little room, so the small dialog fits them well.",
                "Size = _ => TypeModalSize.Small",
                new ControlButton()
                {
                    Text = _ => "Change password",
                    Icon = _ => new IconKey(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("sizePasswordModal")
                },
                new ControlModalPasswordChange("sizePasswordModal")
                {
                    Uri = _ => sitemapManager.GetUri<PasswordChange>(pageContext.ApplicationContext),
                    Size = _ => TypeModalSize.Small
                }
            );
        }
    }
}
