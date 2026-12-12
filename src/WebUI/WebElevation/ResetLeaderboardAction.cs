using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebElevation;

namespace WebExpress.Tutorial.WebUI.WebElevation
{
    /// <summary>
    /// Resets the insult sword fighting leaderboard. Nothing is lost that could not be fought
    /// for again, so an explicit confirmation is enough: it keeps a stray click or a forged
    /// cross-site request from wiping the scores and leaves a record in the audit log.
    /// </summary>
    [Name("webexpress.tutorial.webui:elevation.leaderboard.name")]
    [Description("webexpress.tutorial.webui:elevation.leaderboard.description")]
    [Assurance(ElevationAssurance.Consent)]
    [ElevationLifetime(120)]
    public sealed class ResetLeaderboardAction : IPrivilegedAction
    {
    }
}
