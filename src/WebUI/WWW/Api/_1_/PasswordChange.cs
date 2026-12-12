using System;
using WebExpress.Tutorial.WebUI.WebIdentity;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore;
using WebExpress.WebCore.WebMessage;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// The password change endpoint of the tutorial, behind the dialogs of the
    /// <c>ModalPasswordChange</c> and <c>DataModalPasswordChange</c> pages.
    /// </summary>
    /// <remarks>
    /// The development administrator is the one account of the tutorial that signs in with a
    /// password, so it is the one whose password can be changed; the new password holds until
    /// the next start, when the documented one comes back. Like every endpoint without a policy
    /// it answers signed-in callers only, so the dialogs refuse the change until the
    /// administrator has signed in.
    /// </remarks>
    public sealed class PasswordChange : RestApiPasswordChange
    {
        /// <summary>
        /// Names the development administrator when they are the caller; every other caller
        /// has no password that could be changed here.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>The administrator's name, or null.</returns>
        protected override string GetAccount(IRequest request)
        {
            var identity = WebEx.ComponentHub?.IdentityManager?.GetCurrentIdentity(request);

            return string.Equals(identity?.Name, IdentityProvider.AdministratorName, StringComparison.OrdinalIgnoreCase)
                ? IdentityProvider.AdministratorName
                : null;
        }

        /// <summary>
        /// Verifies the current password of the administrator.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="account">The administrator's name.</param>
        /// <param name="password">The password entered as the current one.</param>
        /// <returns>True when it is the administrator's password.</returns>
        protected override bool VerifyPassword(IRequest request, string account, string password)
        {
            return IdentityProvider.IsAdministratorPassword(password);
        }

        /// <summary>
        /// Replaces the administrator's password until the next start, provided it is still the
        /// one confirmed: a change made in between is not overwritten but refused.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="account">The administrator's name.</param>
        /// <param name="currentPassword">The confirmed current password.</param>
        /// <param name="newPassword">The new password.</param>
        /// <returns>True when it was replaced; false when it had changed in the meantime.</returns>
        protected override bool StorePassword(IRequest request, string account, string currentPassword, string newPassword)
        {
            return IdentityProvider.ReplaceAdministratorPassword(currentPassword, newPassword);
        }
    }
}
