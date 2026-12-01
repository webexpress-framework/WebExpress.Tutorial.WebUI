using System;
using System.Collections.Generic;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebIndex.Queries;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// The draft endpoint behind the drafting workflow demo: the unpublished workflow,
    /// written after every change and never seen by the processes that run on it.
    /// </summary>
    /// <remarks>
    /// The revision check comes from <see cref="RestApiWorkflowDraft"/>: a save edited on top
    /// of another revision is answered with 409, so two designers drafting the same workflow -
    /// two browser sessions on this page - cannot overwrite each other's drafts. Nothing
    /// publishes here; ending a draft is the job of <see cref="MonkeyIslandWorkflowDrafted"/>,
    /// inside the lock that applies the workflow.
    /// </remarks>
    [Title("Workflow draft")]
    public sealed class MonkeyIslandWorkflowDraft : RestApiWorkflowDraft, IPublicEndpoint
    {
        private static readonly Dictionary<string, RestApiWorkflowDraftItem> _drafts = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Returns the lock the draft and the drafted workflow share, so a publication and a
        /// draft save never interleave.
        /// </summary>
        internal static object Sync { get; } = new();

        /// <summary>
        /// Returns the draft of a workflow, or null. The drafted workflow endpoint reads it to
        /// open the designer on the draft.
        /// </summary>
        /// <param name="workflowId">The id of the workflow.</param>
        /// <returns>The draft, or null.</returns>
        internal static RestApiWorkflowDraftItem Find(string workflowId)
        {
            lock (Sync)
            {
                return _drafts.TryGetValue(workflowId, out var draft) ? draft : null;
            }
        }

        /// <summary>
        /// Ends the draft of a workflow, which a publication does.
        /// </summary>
        /// <param name="workflowId">The id of the workflow.</param>
        internal static void End(string workflowId)
        {
            lock (Sync)
            {
                _drafts.Remove(workflowId);
            }
        }

        /// <summary>
        /// Returns the draft of a workflow.
        /// </summary>
        protected override RestApiWorkflowDraftItem RetrieveDraft(string workflowId, IQueryContext context, IRequest request)
        {
            return Find(workflowId);
        }

        /// <summary>
        /// Stores a draft and advances its revision.
        /// </summary>
        protected override RestApiWorkflowDraftItem StoreDraft(string workflowId, RestApiWorkflowResult workflow, IQueryContext context, IRequest request)
        {
            lock (Sync)
            {
                var current = _drafts.TryGetValue(workflowId, out var draft) ? draft.Revision : 0;

                // two saves may pass the check of the base class at the same moment; under the
                // lock only the first one is stored, the second answers a conflict
                if (workflow.DraftRevision != current)
                {
                    return null;
                }

                return _drafts[workflowId] = new RestApiWorkflowDraftItem
                {
                    Workflow = workflow,
                    Updated = DateTime.UtcNow,
                    Revision = current + 1
                };
            }
        }

        /// <summary>
        /// Discards a draft.
        /// </summary>
        protected override void DeleteDraft(string workflowId, IQueryContext context, IRequest request)
        {
            End(workflowId);
        }
    }
}
