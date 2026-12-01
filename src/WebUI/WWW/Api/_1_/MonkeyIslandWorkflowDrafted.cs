using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebIndex.Queries;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// The workflow behind the drafting demo, a workflow of its own so the other samples on
    /// the page do not write over its draft.
    /// </summary>
    /// <remarks>
    /// It answers the draft where one exists, so the designer opens on the work in progress,
    /// and the published workflow otherwise. A publication is checked against the published
    /// version (<see cref="RetrieveVersion"/>) rather than the draft's, and ends the draft in
    /// <see cref="Update"/> under the lock the draft endpoint shares.
    /// </remarks>
    public sealed class MonkeyIslandWorkflowDrafted : RestApiWorkflow, IPublicEndpoint
    {
        // the only workflow of the sample; any other id is a miss
        private const string WorkflowId = "monkeyisland-drafted";

        private static RestApiWorkflowResult _published;
        private static List<RestApiWorkflowState> _states;
        private static List<RestApiWorkflowTransition> _transitions;

        /// <summary>
        /// Returns the header of the workflow.
        /// </summary>
        protected override RestApiWorkflowResult Retrieve(string workflowId, IQueryContext context, IRequest request)
        {
            lock (MonkeyIslandWorkflowDraft.Sync)
            {
                // the states and transitions come through RetrieveStates and
                // RetrieveTransitions, which answer the draft where one exists
                return EnsureSeeded(workflowId) ? _published : null;
            }
        }

        /// <summary>
        /// Returns the version of the published workflow, which a publication has to present.
        /// </summary>
        protected override string RetrieveVersion(string workflowId, RestApiWorkflowResult current, IQueryContext context, IRequest request)
        {
            lock (MonkeyIslandWorkflowDraft.Sync)
            {
                return EnsureSeeded(workflowId) ? _published.Version : null;
            }
        }

        /// <summary>
        /// Publishes the workflow and ends its draft in the same step.
        /// </summary>
        protected override void Update(string workflowId, RestApiWorkflowResult workflow, IQueryContext context, IRequest request)
        {
            lock (MonkeyIslandWorkflowDraft.Sync)
            {
                if (!EnsureSeeded(workflowId))
                {
                    return;
                }

                _states = [.. workflow?.States ?? []];
                _transitions = [.. workflow?.Transitions ?? []];
                _published.Version = int.TryParse(_published.Version, out var version) ? (version + 1).ToString() : "1";

                MonkeyIslandWorkflowDraft.End(workflowId);
            }
        }

        /// <summary>
        /// Returns the states of the draft where one exists, the published ones otherwise.
        /// </summary>
        protected override IEnumerable<RestApiWorkflowState> RetrieveStates(string workflowId, IQueryContext context, IRequest request)
        {
            lock (MonkeyIslandWorkflowDraft.Sync)
            {
                return !EnsureSeeded(workflowId) ? [] : MonkeyIslandWorkflowDraft.Find(workflowId)?.Workflow?.States?.ToList() ?? _states;
            }
        }

        /// <summary>
        /// Returns the transitions of the draft where one exists, the published ones otherwise.
        /// </summary>
        protected override IEnumerable<RestApiWorkflowTransition> RetrieveTransitions(string workflowId, IQueryContext context, IRequest request)
        {
            lock (MonkeyIslandWorkflowDraft.Sync)
            {
                return !EnsureSeeded(workflowId) ? [] : MonkeyIslandWorkflowDraft.Find(workflowId)?.Workflow?.Transitions?.ToList() ?? _transitions;
            }
        }

        /// <summary>
        /// Seeds the published workflow on first use from the states of the main sample.
        /// </summary>
        /// <param name="workflowId">The id asked for.</param>
        /// <returns>True when the id is the one of the sample.</returns>
        private static bool EnsureSeeded(string workflowId)
        {
            if (!string.Equals(workflowId, WorkflowId, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (_published is null)
            {
                _published = new RestApiWorkflowResult
                {
                    Id = WorkflowId,
                    Name = "Monkey Island Quest (drafted)",
                    Version = "1",
                    Description = "Changes are drafted until they are published."
                };
                _states = [.. MonkeyIslandWorkflow.SeedStates()];
                _transitions = [.. MonkeyIslandWorkflow.SeedTransitions()];
            }

            return true;
        }
    }
}
