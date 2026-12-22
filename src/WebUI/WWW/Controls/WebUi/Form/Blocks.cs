using System.Net;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebComponent;
using WebExpress.WebCore.WebPage;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;
using WebExpress.WebUI.WebNotification;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi.Form
{
    /// <summary>
    /// Represents the block editor for the tutorial: the plan of a voyage, put together from
    /// steps, decisions and loops.
    /// </summary>
    [WebIcon<IconPuzzlePiece>]
    [Title("Blocks")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class Blocks : PageControl
    {
        /// <summary>
        /// The value a captain's plan starts with: hoist the flag, and dig only where the map is
        /// still worth something.
        /// </summary>
        private const string Plan = @"[
            { ""type"": ""say"", ""fields"": { ""tone"": ""loud"", ""text"": ""Hoist the flag!"" } },
            { ""type"": ""if"", ""branches"": [
                { ""key"": ""if"", ""fields"": { ""condition"": { ""mode"": ""rules"", ""match"": ""all"",
                    ""rules"": [ { ""left"": ""weather"", ""op"": ""eq"", ""right"": ""calm"" }, { ""left"": ""crew"", ""op"": ""ge"", ""right"": ""5"" } ] } },
                  ""blocks"": [ { ""type"": ""sail"", ""fields"": { ""island"": ""Skull Rock"" } } ] },
                { ""key"": ""else"", ""blocks"": [ { ""type"": ""say"", ""fields"": { ""tone"": ""soft"", ""text"": ""We stay in port."" } } ] } ] }
        ]";

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page where the block editor is used.</param>
        /// <param name="componentHub">The component hub for managing components.</param>
        public Blocks(IPageContext pageContext, IComponentHub componentHub)
        {
            Stage.AddEvent(Event.CHANGE_VALUE_EVENT);

            Stage.Description = @"A `Blocks` control edits a **sequence of steps** graphically, for people who should not have to learn a notation: the rules of an automation, the steps of a process, the plan of a voyage. Each step is a card that reads as a sentence; a decision or a loop is a card with lanes for its branches; a condition is put together from rules of operand, operator and value.

The control gives the steps no meaning. The page declares the **types** of steps - their fields and branches - and receives the tree the user built as JSON, which it turns into whatever it stores. That way the same control serves an automation engine, a workflow designer or, as here, a pirate captain.

**Try it in four steps:**

1. Click **Add step** below the lane and pick *Sail to* from the palette. The new card opens to its fields; it is framed in the warning colour as long as its required island is missing.
2. Choose an island. The collapsed card now reads *Sail to Skull Rock*.
3. Add an *If* block. Pick *Weather* - *is* - `calm` as its first rule, then drag the *Sail to* card into the lane of the *If*.
4. Use **Add branch** on the *If* to add an *Otherwise*, put a *Say* step into it, and submit the form: the notification shows the tree that was sent.";

            Stage.Control = new ControlForm("myform", Editor("myBlocksCtrl")
                .Process(x => componentHub
                    .GetComponentManager<NotificationManager>()
                    .AddNotification(pageContext.ApplicationContext, x.Context.Request, $"Value: {WebUtility.HtmlEncode(x.Value.ToString())}", durability: 8000)))
                .AddPrimaryButton(new ControlFormItemButtonSubmit());

            Stage.Code = @"
            var sail = new ControlFormItemInputBlockType(""sail"", ""Sail to"")
            {
                Category = ""Voyage"",
                Icon = new IconSailboat(),
                Summary = ""Sail to {island}""
            };
            var island = new ControlFormItemInputBlockField(""island"", ""Island"", TypeBlockField.Select) { Required = true };
            island.Options.Add(new ControlFormItemInputBlockOption(""Skull Rock"", ""Skull Rock""));
            sail.Fields.Add(island);

            var when = new ControlFormItemInputBlockType(""if"", ""If"") { Category = ""Decisions"", Summary = ""{condition}"" };
            var then = new ControlFormItemInputBlockBranch(""if"", ""If"");
            then.Fields.Add(new ControlFormItemInputBlockField(""condition"", ""Condition"", TypeBlockField.Condition));
            when.Branches.Add(then);
            when.Branches.Add(new ControlFormItemInputBlockBranch(""else"", ""Otherwise"") { Optional = true });

            var editor = new ControlFormItemInputBlocks(""plan"", sail, when)
            {
                Label = _ => ""The captain's plan"",
                Name = _ => ""myBlocksCtrl""
            };
            editor.Operands.Add(new ControlFormItemInputBlockOption(""weather"", ""Weather"", ""At sea""));
            editor.Operators.Add(new ControlFormItemInputBlockOption(""eq"", ""is""));";

            Stage.DarkControls =
            [
                // shares the form name with the light copy, which already announces the submission
                new ControlForm("myform", Editor("myBlocksCtrl"))
                    .AddPrimaryButton(new ControlFormItemButtonSubmit())
            ];

            Stage.AddProperty
            (
                "Types",
                "The types are the vocabulary of the editor: one `ControlFormItemInputBlockType` per kind of step, with a key, a label, a category of the palette, an icon and the sentence a collapsed card reads as. In `Summary`, `{field}` stands for the value of a field; a field still empty reads as `…`, so an unfinished card shows at a glance what it lacks.",
                "new ControlFormItemInputBlockType(\"sail\", \"Sail to\") { Category = \"Voyage\", Icon = new IconSailboat(), Summary = \"Sail to {island}\" }",
                new ControlForm(null, new ControlFormItemInputBlocks(null, Sail(), Say()))
            );

            Stage.AddProperty
            (
                "Fields",
                "A field is one input of a step. Its kind decides how it is edited: `Text`, `Multiline`, `Number`, `Select`, `Switch` or `Condition`. A `Required` field left empty frames its card in the warning colour and names the field, before the form is even sent. A select keeps a stored value none of its options names, so a value written elsewhere survives being opened.",
                "new ControlFormItemInputBlockField(\"text\", \"Words\") { Required = true, Placeholder = \"What the captain says\" }",
                new ControlForm(null, new ControlFormItemInputBlocks(null, Say()) { Placeholder = _ => "Add a step and leave its words empty." })
            );

            Stage.AddProperty
            (
                "Branches",
                "A branch is a lane of a container block. A branch that is neither optional nor repeatable exists once and cannot be removed; an `Optional` one is added and removed by the user; a `Repeatable` one may occur several times. Branches keep the order they are declared in, whatever was added last, so *Else if* always stands before *Otherwise*.",
                "when.Branches.Add(new ControlFormItemInputBlockBranch(\"elseif\", \"Else if\") { Repeatable = true, Optional = true })",
                new ControlForm(null, Configure(new ControlFormItemInputBlocks(null, Sail(), If())))
            );

            Stage.AddProperty
            (
                "Operands and operators",
                "A `Condition` field is put together from rules. The operands are the values a rule can compare, grouped in the list by their `Group`; the operators say how. An operator marked `Unary` takes no value, as *is empty* does. For what rules cannot say, a condition switches to a free expression and back.",
                "editor.Operands.Add(new ControlFormItemInputBlockOption(\"gold\", \"Gold in the hold\", \"Ship\"));\neditor.Operators.Add(new ControlFormItemInputBlockOption(\"empty\", \"is empty\") { Unary = true });",
                new ControlForm(null, Configure(new ControlFormItemInputBlocks(null, If(), Say())))
            );

            Stage.AddProperty
            (
                "Insertions",
                "A text field with `Insertions` set offers a menu of values that are placed where the caret is - the place holders a consumer fills in when it runs the step.",
                "editor.Insertions.Add(new ControlFormItemInputBlockOption(\"{{ship}}\", \"Name of the ship\"))",
                new ControlForm(null, Configure(new ControlFormItemInputBlocks(null, Say())))
            );

            Stage.AddProperty
            (
                "Value",
                "The tree travels as JSON through one hidden input named like the control: a list of blocks, each with its `type`, its `fields` and its `branches`, each branch with its `key`, its `fields` and its `blocks`. The inputs inside the editor carry no names, so a form reads only that one. A rest form that loads its record writes the value back through the control, as text or as the parsed list.",
                "Initialize(x => x.Value.Text = plan)",
                new ControlForm(null, Editor(null))
            );

            Stage.AddItem
            (
                typeof(ControlFormItemInputBlockType),
                "Hidden types",
                "A type marked `Hidden` is not offered in the palette, but blocks of it are still drawn and edited. It is the place for a step the consumer could not read into a structured block: shown as what it is rather than silently lost.",
                "new ControlFormItemInputBlockType(\"note\", \"Note in the log\") { Hidden = true, Summary = \"{text}\" }",
                new ControlForm(null, Configure(new ControlFormItemInputBlocks(null, Say(), Note()))
                    .Initialize(x => x.Value.Text = @"[{ ""type"": ""note"", ""fields"": { ""text"": ""Written by hand, kept as it is."" } }]") as IControlFormItem)
            );
        }

        /// <summary>
        /// Returns the editor with every type of the voyage and the plan it starts with.
        /// </summary>
        /// <param name="name">The name the form submits the tree under.</param>
        /// <returns>The editor.</returns>
        private static ControlFormItemInputBlocks Editor(string name)
        {
            var editor = Configure(new ControlFormItemInputBlocks(null, Sail(), Dig(), Say(), If(), Repeat(), Note())
            {
                Label = _ => "The captain's plan",
                Help = _ => "Add steps below a lane, drag them to reorder them or into a decision.",
                Placeholder = _ => "The crew waits for orders.",
                Name = _ => name
            });

            editor.Initialize(x => x.Value.Text = Plan);

            return editor;
        }

        /// <summary>
        /// Adds the operands, operators and insertions of the voyage.
        /// </summary>
        /// <param name="editor">The editor.</param>
        /// <returns>The editor.</returns>
        private static ControlFormItemInputBlocks Configure(ControlFormItemInputBlocks editor)
        {
            editor.Operands.Add(new ControlFormItemInputBlockOption("weather", "Weather", "At sea"));
            editor.Operands.Add(new ControlFormItemInputBlockOption("wind", "Wind", "At sea"));
            editor.Operands.Add(new ControlFormItemInputBlockOption("crew", "Crew on board", "Ship"));
            editor.Operands.Add(new ControlFormItemInputBlockOption("gold", "Gold in the hold", "Ship"));
            editor.Operands.Add(new ControlFormItemInputBlockOption("map", "Treasure map", "Ship"));

            editor.Operators.Add(new ControlFormItemInputBlockOption("eq", "is"));
            editor.Operators.Add(new ControlFormItemInputBlockOption("ne", "is not"));
            editor.Operators.Add(new ControlFormItemInputBlockOption("ge", "is at least"));
            editor.Operators.Add(new ControlFormItemInputBlockOption("lt", "is less than"));
            editor.Operators.Add(new ControlFormItemInputBlockOption("empty", "is empty") { Unary = true });

            editor.Insertions.Add(new ControlFormItemInputBlockOption("{{ship}}", "Name of the ship"));
            editor.Insertions.Add(new ControlFormItemInputBlockOption("{{captain}}", "Name of the captain"));
            editor.Insertions.Add(new ControlFormItemInputBlockOption("{{gold}}", "Gold in the hold"));

            return editor;
        }

        /// <summary>
        /// Returns the step that sets sail.
        /// </summary>
        /// <returns>The type.</returns>
        private static ControlFormItemInputBlockType Sail()
        {
            var type = new ControlFormItemInputBlockType("sail", "Sail to")
            {
                Description = "Sets course for an island.",
                Category = "Voyage",
                Icon = new IconSailboat(),
                Summary = "Sail to {island}"
            };
            var island = new ControlFormItemInputBlockField("island", "Island", TypeBlockField.Select) { Required = true, Placeholder = "Choose an island" };

            island.Options.Add(new ControlFormItemInputBlockOption("Skull Rock", "Skull Rock"));
            island.Options.Add(new ControlFormItemInputBlockOption("Parrot Cove", "Parrot Cove"));
            island.Options.Add(new ControlFormItemInputBlockOption("Fog Bank Reef", "Fog Bank Reef"));
            type.Fields.Add(island);
            type.Fields.Add(new ControlFormItemInputBlockField("fast", "Under full sail", TypeBlockField.Switch));

            return type;
        }

        /// <summary>
        /// Returns the step that digs for treasure.
        /// </summary>
        /// <returns>The type.</returns>
        private static ControlFormItemInputBlockType Dig()
        {
            var type = new ControlFormItemInputBlockType("dig", "Dig")
            {
                Description = "Digs for treasure, so many paces from the landing place.",
                Category = "Voyage",
                Icon = new IconGem(),
                Summary = "Dig {paces} paces inland"
            };

            type.Fields.Add(new ControlFormItemInputBlockField("paces", "Paces", TypeBlockField.Number) { Required = true, Default = "10" });

            return type;
        }

        /// <summary>
        /// Returns the step that speaks to the crew.
        /// </summary>
        /// <returns>The type.</returns>
        private static ControlFormItemInputBlockType Say()
        {
            var type = new ControlFormItemInputBlockType("say", "Say")
            {
                Description = "Speaks to the crew.",
                Category = "Crew",
                Icon = new IconComment(),
                Summary = "{tone}: {text}"
            };
            var tone = new ControlFormItemInputBlockField("tone", "Tone", TypeBlockField.Select) { Default = "loud" };

            tone.Options.Add(new ControlFormItemInputBlockOption("loud", "Shout"));
            tone.Options.Add(new ControlFormItemInputBlockOption("soft", "Whisper"));
            type.Fields.Add(tone);
            type.Fields.Add(new ControlFormItemInputBlockField("text", "Words") { Required = true, Placeholder = "What the captain says", Insertions = true });

            return type;
        }

        /// <summary>
        /// Returns the decision with its branches.
        /// </summary>
        /// <returns>The type.</returns>
        private static ControlFormItemInputBlockType If()
        {
            var type = new ControlFormItemInputBlockType("if", "If")
            {
                Description = "Does something only when a condition holds, and something else otherwise.",
                Category = "Decisions",
                Icon = new IconCodeBranch(),
                Summary = "{condition}"
            };
            var then = new ControlFormItemInputBlockBranch("if", "If");
            var otherwise = new ControlFormItemInputBlockBranch("elseif", "Else if") { Repeatable = true, Optional = true };

            then.Fields.Add(new ControlFormItemInputBlockField("condition", "Condition", TypeBlockField.Condition));
            otherwise.Fields.Add(new ControlFormItemInputBlockField("condition", "Condition", TypeBlockField.Condition));
            type.Branches.Add(then);
            type.Branches.Add(otherwise);
            type.Branches.Add(new ControlFormItemInputBlockBranch("else", "Otherwise") { Optional = true });

            return type;
        }

        /// <summary>
        /// Returns the loop.
        /// </summary>
        /// <returns>The type.</returns>
        private static ControlFormItemInputBlockType Repeat()
        {
            var type = new ControlFormItemInputBlockType("repeat", "Repeat")
            {
                Description = "Repeats its steps so many times.",
                Category = "Decisions",
                Icon = new IconRepeat(),
                Summary = "{times} times"
            };

            type.Fields.Add(new ControlFormItemInputBlockField("times", "Times", TypeBlockField.Number) { Default = "3" });
            type.Branches.Add(new ControlFormItemInputBlockBranch("do", "Do"));

            return type;
        }

        /// <summary>
        /// Returns the hidden type of steps kept as written.
        /// </summary>
        /// <returns>The type.</returns>
        private static ControlFormItemInputBlockType Note()
        {
            var type = new ControlFormItemInputBlockType("note", "Note in the log")
            {
                Category = "Crew",
                Icon = new IconBook(),
                Summary = "{text}",
                Hidden = true
            };

            type.Fields.Add(new ControlFormItemInputBlockField("text", "Entry", TypeBlockField.Multiline));

            return type;
        }
    }
}
