using System.Collections.Generic;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi.Modal
{
    /// <summary>    
    /// Represents the modal control for the tutorial.    
    /// </summary>    
    [WebIcon<IconControlModal>]
    [Title("Modal")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Index : PageControl
    {
        private readonly IEnumerable<IControl> _content =
        [
            new ControlText() { Text = _ => "I'm sure that in 1985, plutonium is available at every corner drug store, but in 1955, it's a little hard to come by. Marty, I'm sorry, but I'm afraid you're stuck here. You do? Whoa, this is heavy. Doc, I'm from the future. I came here in a time machine that you invented. Now, I need your help to get back to the year 1985. I'm really gonna miss you." },
            new ControlText() { Text = _ => "I noticed you band is on the roster for dance auditions after school today. Why even bother Mcfly, you haven't got a chance, you're too much like your own man. No McFly ever amounted to anything in the history of Hill Valley. Marty, don't be such a square. Everybody who's anybody drinks. Huh? Biff. C'mon, c'mon." },
            new ControlText() { Text = _ => "Hi. I have to tell you about the future. Ho ho ho, look at it roll. Now we could watch Jackie Gleason while we eat. Marty, I'm sorry, but the only power source capable of generating one point twenty-one gigawatts of electricity is a bolt of lightning. Hey, hey, keep rolling, keep rolling there. No, no, no, no, this sucker's electrical. But I need a nuclear reaction to generate the one point twenty-one gigawatts of electricity that I need." }
        ];

        /// <summary>    
        /// Initializes a new instance of the class.    
        /// </summary>    
        /// <param name="pageContext">The context of the page where the modal control is used.</param>  
        /// <param name="sitemapManager">The sitemap manager for managing site navigation.</param>  
        public Index(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.AddEvent(Event.MODAL_SHOW_EVENT, Event.MODAL_HIDE_EVENT);

            Stage.Description = @"
            A modal system provides overlaying dialog windows designed for important interactions within an application. To ensure clear structure and functionality, different modal types are defined:

            - **Modal:** A standard dialog window with embedded static content.
            - **ModalForm:** A modal specifically designed for embedded forms within the current page.
            - **ModalRemotePage:** A modal that dynamically loads content from an external source.
            - **ModalRemoteForm:** A modal that retrieves and displays a form from another page.
            - **ModalLogin:** A modal framing the login control, so signing in happens on top of the current page.
            - **ModalPasswordChange:** A modal framing the password change control, so a signed-in user replaces their password on top of the current page.
            
            Modal dialogs are ideal for important notifications, input prompts, or confirmation actions, as they temporarily disable the underlying interface and require direct user interaction.";

            Stage.Controls =
            [
                new ControlButton()
                {
                    Text = _ => "Activator",
                    Icon = _ => new IconPenToSquare(),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    PrimaryAction = _ => new ActionModal("myModal")
                },
                new ControlModal("myModal") { Header = _ => "My modal", Icon = _ => new IconCircleInfo() }
                    .Add(_content)
            ];

            Stage.Code = @"
            new ControlButton()
            {
                Text = _ => ""Activator"",
                Icon = _ => new IconPenToSquare(),
                BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                PrimaryAction = _ => new ActionModal(""myModal"")
            },
            new ControlModal(""myModal"") { Header = _ => ""My modal"", Icon = _ => new IconCircleInfo() }
                .Add(new ControlText() { Text = _ => ""I'm sure that in 1985...""} )";

            Stage.AddProperty
            (
                "Header",
                 @"The modal header text serves as a descriptive title displayed at the top of the modal. It typically provides context for the modal's purpose or content, helping users quickly understand its function.",
                 "Header = _ => \"Header\"",
                 new ControlButton()
                 {
                     Text = _ => "Activator",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalHeader")
                 },
                 new ControlModal("myModalHeader")
                 {
                     Header = _ => "Header"
                 }.Add(_content)
            );

            Stage.AddProperty
            (
                "Icon",
                 @"The optional icon is shown in front of the header text. It marks the kind of dialog at a glance - a notice, a warning, a record type - without lengthening the title. It is decoration only and hidden from assistive technology, so the header text alone has to name the dialog. Without an icon the header shows the text only.",
                 "Icon = _ => new IconTriangleExclamation()",
                 new ControlButton()
                 {
                     Text = _ => "Without icon",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalNoIcon")
                 },
                 new ControlModal("myModalNoIcon")
                 {
                     Header = _ => "Without icon"
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "With icon",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalIcon")
                 },
                 new ControlModal("myModalIcon")
                 {
                     Header = _ => "With icon",
                     Icon = _ => new IconTriangleExclamation()
                 }.Add(_content)
            );

            Stage.AddProperty
            (
                "Badge",
                 @"The optional badge follows the header text and states something about what the dialog shows - a state, a count, a short verdict. Unlike the icon it is text and becomes part of the dialog's accessible name. `BadgeColor` sets its fill (a system color or a user-defined one); without it the badge takes the neutral secondary fill.",
                 "Badge = _ => \"Draft\", BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Warning)",
                 new ControlButton()
                 {
                     Text = _ => "Default color",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalBadge")
                 },
                 new ControlModal("myModalBadge")
                 {
                     Header = _ => "Default color",
                     Badge = _ => "Draft"
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "System color",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalBadgeSystem")
                 },
                 new ControlModal("myModalBadgeSystem")
                 {
                     Header = _ => "System color",
                     Badge = _ => "Draft",
                     BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Warning)
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "User color",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalBadgeUser")
                 },
                 new ControlModal("myModalBadgeUser")
                 {
                     Header = _ => "User color",
                     Badge = _ => "Draft",
                     BadgeColor = _ => new PropertyColorBackgroundBadge("gold")
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "With icon",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalBadgeIcon")
                 },
                 new ControlModal("myModalBadgeIcon")
                 {
                     Header = _ => "With icon",
                     Icon = _ => new IconCircleInfo(),
                     Badge = _ => "3 open",
                     BadgeColor = _ => new PropertyColorBackgroundBadge(TypeColorBackgroundBadge.Danger)
                 }.Add(_content)
            );

            Stage.AddProperty
            (
                "Size",
                @"The size property defines the dimensions of the modal. It determines how large the modal appears and helps ensure that the available space fits the content and use case appropriately.",
                 "Size = _ => TypeModalSize.Small",
                 new ControlButton()
                 {
                     Text = _ => "Default",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalDefault")
                 },
                 new ControlModal("myModalDefault")
                 {
                     Header = _ => "Default",
                     Size = _ => TypeModalSize.Default
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "Small",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalSmall")
                 },
                 new ControlModal("myModalSmall")
                 {
                     Header = _ => "Small",
                     Size = _ => TypeModalSize.Small
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "Large",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalLarge")
                 },
                 new ControlModal("myModalLarge")
                 {
                     Header = _ => "Large",
                     Size = _ => TypeModalSize.Large
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "ExtraLarge",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalExtraLarge")
                 },
                 new ControlModal("myModalExtraLarge")
                 {
                     Header = _ => "ExtraLarge",
                     Size = _ => TypeModalSize.ExtraLarge
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "Fullscreen",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalFullscreen")
                 },
                 new ControlModal("myModalFullscreen")
                 {
                     Header = _ => "Fullscreen",
                     Size = _ => TypeModalSize.Fullscreen
                 }.Add(_content)
            );

            Stage.AddProperty
            (
                "Scrollable",
                @"The scrollable property controls how overflowing content is handled. When `true` (the default) the modal body scrolls independently (the bootstrap `modal-dialog-scrollable` variant). Set it to `false` for modals that host an overlay — such as an autocomplete dropdown — which has to extend beyond the modal body without being clipped by its overflow.",
                 "Scrollable = _ => false",
                 new ControlButton()
                 {
                     Text = _ => "Scrollable",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalScrollable")
                 },
                 new ControlModal("myModalScrollable")
                 {
                     Header = _ => "Scrollable",
                     Scrollable = _ => true
                 }.Add(_content),
                 new ControlButton()
                 {
                     Text = _ => "Non-scrollable",
                     Icon = _ => new IconPenToSquare(),
                     BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                     PrimaryAction = _ => new ActionModal("myModalNonScrollable")
                 },
                 new ControlModal("myModalNonScrollable")
                 {
                     Header = _ => "Non-scrollable",
                     Scrollable = _ => false
                 }.Add(_content)
            );
        }
    }
}
