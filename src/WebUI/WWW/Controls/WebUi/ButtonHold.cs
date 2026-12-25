using WebExpress.Tutorial.WebUI.WebControl;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi
{
    /// <summary>
    /// Represents the hold to confirm button control for the tutorial.
    /// </summary>
    [WebIcon<IconControlButton>]
    [Title("ButtonHold")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class ButtonHold : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page where the control is used.</param>
        public ButtonHold(IPageContext pageContext)
        {
            Stage.Description = @"The `ButtonHold` control triggers its action only after it has been held down until the fill has run across it. Use it for destructive or irreversible actions where a confirmation dialog would be too much. Letting go earlier, leaving the button or pressing `Escape` aborts.";

            Stage.Control = new ControlButtonHold()
            {
                Text = _ => "Hold to delete",
                Icon = _ => new IconTrash(),
                BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Danger)
            };

            Stage.Code = @"
            new ControlButtonHold()
            {
                Text = _ => ""Hold to delete"",
                Icon = _ => new IconTrash(),
                BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Danger)
            };";

            Stage.AddProperty
            (
                "Duration",
                "Sets how long the button has to be held, in milliseconds. The default is 1500.",
                "Duration = _ => 3000",
                new ControlButtonHold()
                {
                    Text = _ => "Short",
                    Duration = _ => 700,
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary),
                    Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.Two)
                },
                new ControlButtonHold()
                {
                    Text = _ => "Long",
                    Duration = _ => 3000,
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Warning),
                    Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.Two)
                }
            );

            Stage.AddProperty
            (
                "ConfirmText",
                "Sets the text shown next to the check mark once the hold has completed.",
                "ConfirmText = _ => \"Deleted\"",
                new ControlButtonHold()
                {
                    Text = _ => "Hold to delete",
                    ConfirmText = _ => "Deleted",
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Danger)
                }
            );

            Stage.AddProperty
            (
                "Repeatable",
                "Allows the button to be held again shortly after a confirmation.",
                "Repeatable = _ => true",
                new ControlButtonHold()
                {
                    Text = _ => "Hold to synchronize",
                    Repeatable = _ => true,
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary)
                }
            );

            Stage.AddProperty
            (
                "PrimaryAction",
                "Defines the action that runs once the hold has completed.",
                "PrimaryAction = _ => new ActionModal(\"modal\")",
                new ControlButtonHold()
                {
                    Text = _ => "Hold to open",
                    PrimaryAction = _ => new ActionModal("modal"),
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Primary)
                },
                new ControlModalExample("modal")
                {
                }
            );

            Stage.AddProperty
            (
                "Active",
                "A disabled button cannot be held.",
                "Active = _ => TypeActive.Disabled",
                new ControlButtonHold()
                {
                    Text = _ => "Disabled",
                    Active = _ => TypeActive.Disabled,
                    BackgroundColor = _ => new PropertyColorButton(TypeColorButton.Danger)
                }
            );
        }
    }
}
