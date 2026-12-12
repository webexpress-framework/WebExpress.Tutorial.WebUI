using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebCore;
using WebExpress.WebCore.WebIdentity;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebPolicies;

namespace WebExpress.Tutorial.WebUI.WebIdentity
{
    /// <summary>
    /// Supplies the tutorial's explicit development administrator and its example identity directory.
    /// The published demo credentials must never be used by a production application.
    /// </summary>
    public class IdentityProvider : WebApp.WebIdentity.IdentityProvider
    {
        private static readonly IIdentity _administrator = new Identity
        (
            new Guid("0a229b58-c679-4c5c-a8d2-1c7259e2a077"),
            "admin",
            roles: ["Administrators"],
            policyNames: [typeof(SystemAccessPolicy).FullName]
        );

        // the password of the development administrator; the password change dialog of the
        // tutorial replaces it until the next start, so the documented one comes back then
        private static volatile string _administratorPassword = DefaultPassword;
        private static readonly Lock _administratorPasswordLock = new();

        /// <summary>
        /// The documented password of the development administrator.
        /// </summary>
        public const string DefaultPassword = "password";

        /// <summary>
        /// Gets the name of the development administrator, the one account of the tutorial
        /// that signs in with a password.
        /// </summary>
        public static string AdministratorName => _administrator.Name;

        /// <summary>
        /// Tells whether a password is the current one of the development administrator.
        /// </summary>
        /// <param name="password">The password to check.</param>
        /// <returns>True when it is the administrator's password.</returns>
        public static bool IsAdministratorPassword(string password) => password == _administratorPassword;

        /// <summary>
        /// Replaces the password of the development administrator until the next start, which
        /// is what the password change dialog of the tutorial stores - but only while it is
        /// still the one the caller confirmed.
        /// </summary>
        /// <remarks>
        /// Confirming and storing are one step: two changes sent at once could otherwise both
        /// confirm the same password, both report success and leave only the later one in force.
        /// </remarks>
        /// <param name="currentPassword">The password the caller confirmed as the current one.</param>
        /// <param name="newPassword">The new password.</param>
        /// <returns>True when it was replaced; false when it had changed in the meantime.</returns>
        public static bool ReplaceAdministratorPassword(string currentPassword, string newPassword)
        {
            lock (_administratorPasswordLock)
            {
                if (_administratorPassword != currentPassword)
                {
                    return false;
                }

                _administratorPassword = newPassword;

                return true;
            }
        }

        /// <summary>
        /// Keeps the demonstration administrator visible without granting its policies to editable example characters.
        /// </summary>
        /// <returns>The development administrator followed by the example character identities.</returns>
        public override IEnumerable<IIdentity> GetIdentities()
        {
            return ViewModel.MonkeyIslandCharacters.Cast<IIdentity>().Prepend(_administrator);
        }

        /// <summary>
        /// Preserves the tutorial's example groups independently of the administrator's explicit policy claims.
        /// </summary>
        /// <returns>The example groups used by identity and permission controls.</returns>
        public override IEnumerable<IIdentityGroup> GetGroups()
        {
            return ViewModel.MonkeyIslandGroups;
        }

        /// <summary>
        /// Verifies the documented development credentials before issuing an identity with system access.
        /// </summary>
        /// <param name="username">The submitted name of the tutorial's development account.</param>
        /// <param name="password">The submitted password, which must match the current one exactly.</param>
        /// <returns>The administrator for the documented credentials, or null for every other combination.</returns>
        public override IIdentity Authenticate(string username, string password)
        {
            return string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase) && IsAdministratorPassword(password)
                ? _administrator
                : null;
        }

        /// <summary>
        /// Displays a login dialog using the specified request and identity information.
        /// </summary>
        /// <param name="request">
        /// The request containing parameters and context for the login operation. Cannot be null.
        /// </param>
        /// <param name="initiator">
        /// The endpoint that triggered the authentication process. Used to determine the origin and
        /// context of the authentication requirement.
        /// </param>
        /// <param name="identity">
        /// The identity information to be used for authentication. Cannot be null.
        /// </param>
        /// <returns>
        /// An object that represents the response to the login dialog, including authentication results and any
        /// relevant status information.
        /// </returns>
        public override IResponse CreateAuthenticationPrompt(IRequest request, IPageContext initiator, IIdentity identity)
        {
            var sessionUri = WebEx.ComponentHub.SitemapManager.GetUri<Session>(initiator);

            return base.CreateAuthenticationPrompt(request, initiator, identity, sessionUri);
        }
    }
}
