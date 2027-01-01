using System;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi
{
    /// <summary>
    /// Represents the attention control for the tutorial. The rings of the examples start on a
    /// click, because a page on which everything pulses at once would draw the eye to nothing.
    /// </summary>
    [WebIcon<IconControlAttention>]
    [Title("Attention")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Attention : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public Attention()
        {
            Stage.AddEvent(Event.SHOW_EVENT, Event.HIDE_EVENT);

            Stage.Description = @"The `Attention` control draws the user's eye to another control with rings that run outwards from its center. Use it to point out a new feature, the next step to take, or the control a message talks about. The target is named by its id, so it keeps its markup and its layout.

The rings end after a few seconds, when the user reaches the target, or with `Escape`. They are decoration only, so say in the text of the page what they point out.";

            // both modes show the example on one page, and the rings find their target by its id
            Stage.Controls = CreateExample("attention-light");
            Stage.DarkControls = CreateExample("attention-dark");

            Stage.Code = @"
            new ControlButton(""show-me"")
            {
                Text = _ => ""Where do I save?""
            };

            new ControlButton(""save"")
            {
                Text = _ => ""Save""
            };

            new ControlAttention()
            {
                Target = _ => ""save"",
                AlwaysAnimate = _ => true,
                InitialHidden = _ => true,
                Bind = _ => new Binding().Add(new BindShow { Source = ""show-me"", Event = ""click"" })
            };";

            Stage.AddProperty
            (
                "Target",
                "The id of the control the attention is drawn to. It may be any control on the page. Without a match nothing is shown.",
                "Target = _ => \"save\"",
                CreateButton("attention-target", "Click me", TypeColorButton.Primary),
                CreateAttention("attention-target")
            );

            Stage.AddProperty
            (
                "TextColor",
                "The rings take the text color of the control. The default is the primary color.",
                "TextColor = _ => new PropertyColorText(TypeColorText.Danger)",
                CreateButton("attention-color-success", "Success", TypeColorButton.Success),
                CreateAttention("attention-color-success", x => x.TextColor = _ => new PropertyColorText(TypeColorText.Success)),
                CreateButton("attention-color-danger", "Danger", TypeColorButton.Danger),
                CreateAttention("attention-color-danger", x => x.TextColor = _ => new PropertyColorText(TypeColorText.Danger)),
                CreateButton("attention-color-user", "User-defined", TypeColorButton.Light),
                CreateAttention("attention-color-user", x => x.TextColor = _ => new PropertyColorText("#8a2be2"))
            );

            Stage.AddProperty
            (
                "Size",
                "Sets the size the rings grow to. The default suits a button or an input, the small size an icon, the large one a panel.",
                "Size = _ => TypeSizeAttention.Large",
                CreateButton("attention-size-small", "Small", TypeColorButton.Primary),
                CreateAttention("attention-size-small", x => x.Size = _ => TypeSizeAttention.Small),
                CreateButton("attention-size-default", "Default", TypeColorButton.Primary),
                CreateAttention("attention-size-default", x => x.Size = _ => TypeSizeAttention.Default),
                CreateButton("attention-size-large", "Large", TypeColorButton.Primary),
                CreateAttention("attention-size-large", x => x.Size = _ => TypeSizeAttention.Large)
            );

            Stage.AddProperty
            (
                "Rings",
                "Sets how many rings are on their way at the same time, up to five. The default is three.",
                "Rings = _ => 5",
                CreateButton("attention-rings-one", "One", TypeColorButton.Primary),
                CreateAttention("attention-rings-one", x => x.Rings = _ => 1),
                CreateButton("attention-rings-five", "Five", TypeColorButton.Primary),
                CreateAttention("attention-rings-five", x => x.Rings = _ => 5)
            );

            Stage.AddProperty
            (
                "Duration",
                "Sets how long a ring takes from the center to its full size, in milliseconds. The default is 1200.",
                "Duration = _ => 2500",
                CreateButton("attention-duration-fast", "Fast", TypeColorButton.Primary),
                CreateAttention("attention-duration-fast", x => x.Duration = _ => 700),
                CreateButton("attention-duration-slow", "Slow", TypeColorButton.Primary),
                CreateAttention("attention-duration-slow", x => x.Duration = _ => 2500)
            );

            Stage.AddProperty
            (
                "Repeat",
                "Sets how often each ring runs. The default is three. With zero the rings run until the user clicks or focuses the target or presses `Escape`.",
                "Repeat = _ => 0",
                CreateButton("attention-repeat-once", "Once", TypeColorButton.Primary),
                CreateAttention("attention-repeat-once", x => x.Repeat = _ => 1),
                CreateButton("attention-repeat-endless", "Until I get there", TypeColorButton.Primary),
                CreateAttention("attention-repeat-endless", x => x.Repeat = _ => 0)
            );

            Stage.AddProperty
            (
                "AlwaysAnimate",
                "By default the rings follow the system: where the user has turned animations off, they stand still around the target. With `AlwaysAnimate` they run in any case. The other examples on this page set it, so the motion is there to be seen on every system.",
                "AlwaysAnimate = _ => true",
                CreateButton("attention-motion-system", "Follows the system", TypeColorButton.Primary),
                CreateAttention("attention-motion-system", x => x.AlwaysAnimate = _ => false),
                CreateButton("attention-motion-always", "Always", TypeColorButton.Primary),
                CreateAttention("attention-motion-always", x => x.AlwaysAnimate = _ => true)
            );

            Stage.AddProperty
            (
                "InitialHidden",
                "By default the rings start as soon as the target is in sight, as they do here when you scroll to this section. With `InitialHidden` they wait for a `BindShow` or a script.",
                "InitialHidden = _ => true",
                CreateButton("attention-initial", "Starts on its own", TypeColorButton.Primary),
                new ControlAttention()
                {
                    Target = _ => "attention-initial",
                    AlwaysAnimate = _ => true
                }
            );

            Stage.AddProperty
            (
                "Bind (BindShow)",
                "A `BindShow` starts the rings whenever its source raises the configured event. Without an event name it listens for the selection in a list, a tile or a tree.",
                "Bind = _ => new Binding().Add(new BindShow { Source = \"list\" })",
                new ControlList("attention-list")
                {
                    Selectable = _ => true
                }
                    .Add(new ControlListItem(null) { Text = _ => "Guybrush Threepwood" })
                    .Add(new ControlListItem(null) { Text = _ => "Elaine Marley" }),
                CreateButton("attention-bind", "Edit selection", TypeColorButton.Primary),
                new ControlAttention()
                {
                    Target = _ => "attention-bind",
                    AlwaysAnimate = _ => true,
                    InitialHidden = _ => true,
                    Bind = _ => new Binding().Add(new BindShow { Source = "attention-list" })
                }
            );
        }

        /// <summary>
        /// Creates the main example: a button that shows where another one is.
        /// </summary>
        /// <param name="prefix">The prefix that keeps the ids of the example unique.</param>
        /// <returns>The controls of the example.</returns>
        private static IControl[] CreateExample(string prefix)
        {
            return
            [
                CreateButton($"{prefix}-show-me", "Where do I save?", TypeColorButton.Secondary),
                CreateButton($"{prefix}-open", "Open", TypeColorButton.Light),
                CreateButton($"{prefix}-save", "Save", TypeColorButton.Primary),
                new ControlAttention()
                {
                    Target = _ => $"{prefix}-save",
                    AlwaysAnimate = _ => true,
                    InitialHidden = _ => true,
                    Bind = _ => new Binding().Add(new BindShow { Source = $"{prefix}-show-me", Event = "click" })
                }
            ];
        }

        /// <summary>
        /// Creates a button the examples draw the attention to.
        /// </summary>
        /// <param name="id">The id of the button.</param>
        /// <param name="text">The label.</param>
        /// <param name="color">The color.</param>
        /// <returns>The button.</returns>
        private static ControlButton CreateButton(string id, string text, TypeColorButton color)
        {
            return new ControlButton(id)
            {
                Text = _ => text,
                BackgroundColor = _ => new PropertyColorButton(color),
                Margin = _ => new PropertySpacingMargin(PropertySpacing.Space.Two)
            };
        }

        /// <summary>
        /// Creates an attention control whose target starts the rings itself, which keeps an
        /// example down to one button.
        /// </summary>
        /// <param name="target">The id of the button.</param>
        /// <param name="configure">Sets the property the example is about.</param>
        /// <returns>The attention control.</returns>
        private static ControlAttention CreateAttention(string target, Action<ControlAttention> configure = null)
        {
            var control = new ControlAttention()
            {
                Target = _ => target,
                AlwaysAnimate = _ => true,
                InitialHidden = _ => true,
                Bind = _ => new Binding().Add(new BindShow { Source = target, Event = "click" })
            };

            configure?.Invoke(control);

            return control;
        }
    }
}
