using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebElevation;

namespace WebExpress.Tutorial.WebUI.WebElevation
{
    /// <summary>
    /// Scuttles a ship. A sunken ship does not come back, so the caller proves again who they
    /// are, the confirmation covers exactly the one ship it was given for and is spent on the
    /// first scuttling: a second ship asks again.
    /// </summary>
    [Name("webexpress.tutorial.webui:elevation.scuttle.name")]
    [Description("webexpress.tutorial.webui:elevation.scuttle.description")]
    [Assurance(ElevationAssurance.Credential)]
    [SingleUse]
    public sealed class ScuttleShipAction : IPrivilegedAction
    {
    }
}
