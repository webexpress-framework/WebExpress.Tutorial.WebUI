using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebIndex.Queries;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// Provides a Monkey Island themed active sprint whose items carry no estimate.
    /// Backs the unit example of the <c>ControlDataScrumSprint</c> control: since
    /// no item has <see cref="RestApiScrumItem.Points"/>, the overview answers the
    /// unit <see cref="RestApiScrumEstimate.Items"/> and counts every item as one,
    /// the capacity of the sprint included.
    /// </summary>
    [Segment("scrum-sprint-items")]
    [IncludeSubPaths(true)]
    [Title("Monkey Island Scrum Sprint (items)")]
    public sealed class MonkeyIslandScrumSprintItems : RestApiScrumSprint<Sprint, ScrumItem>, IPublicEndpoint
    {
        private static readonly Guid _sprintId = Guid.Parse("8E2B6D41-5F3C-4A97-B0D8-1C7E9A2F4B63");

        // a sprint of chores: the capacity is a number of items, because the
        // sprint is counted in items
        private static readonly IReadOnlyList<Sprint> _sprints =
        [
            new()
            {
                Id = _sprintId,
                Name = "Sprint Grog 1",
                Goal = "Get the Sea Monkey shipshape before the crew comes aboard.",
                Status = "active",
                Start = "2026-05-01",
                End = "2026-05-14",
                Capacity = 6
            }
        ];

        // the chores of the sprint; none carries an estimate (Points is null)
        private static readonly IReadOnlyList<ScrumItem> _items =
        [
            Chore("0A4C7E21-9D3B-4F58-8B16-5E2A7C9D1F04", "MI-201", "Stock the Sea Monkey with grog.", "beer-mug", "done", 1),
            Chore("3B5D8F32-0E4C-4A69-9C27-6F3B8D0E2A15", "MI-202", "Paint a skull on the main sail.", "paintbrush", "done", 2),
            Chore("6C7E9A43-1F5D-4B70-AD38-7A4C9E1F3B26", "MI-203", "Sweep the deck of the Sea Monkey.", "broom", "todo", 3),
            Chore("9D8FAB54-2A6E-4C81-BE49-8B5DAF2A4C37", "MI-204", "Polish the cannons.", "brush", "todo", 4),
            Chore("CE90BC65-3B7F-4D92-8F5A-9C6EB03B5D48", "MI-205", "Cook a stew for the crew.", "bowl-food", "todo", 5)
        ];

        /// <summary>
        /// Retrieves a collection of sprints.
        /// </summary>
        /// <param name="query">The query that defines the criteria for selecting sprints.</param>
        /// <param name="context">The context in which the query is executed.</param>
        /// <param name="request">The request information associated with the operation.</param>
        /// <returns>An enumerable collection of sprints.</returns>
        protected override IEnumerable<Sprint> RetrieveSprints(IQuery<Sprint> query, IQueryContext context, IRequest request)
        {
            return _sprints;
        }

        /// <summary>
        /// Retrieves a collection of scrum items.
        /// </summary>
        /// <param name="query">The query used to filter or select items.</param>
        /// <param name="context">The context in which the query is executed.</param>
        /// <param name="request">The request information associated with the current operation.</param>
        /// <returns>An enumerable collection of scrum items.</returns>
        protected override IEnumerable<ScrumItem> RetrieveItems(IQuery<ScrumItem> query, IQueryContext context, IRequest request)
        {
            return _items;
        }

        /// <summary>
        /// Converts a sprint model instance into the REST sprint DTO.
        /// </summary>
        /// <param name="sprint">The sprint model.</param>
        /// <returns>The REST sprint DTO.</returns>
        protected override RestApiScrumSprintItem ToRestSprint(Sprint sprint)
        {
            return new RestApiScrumSprintItem
            {
                Id = sprint.Id.ToString(),
                Name = sprint.Name,
                Goal = sprint.Goal,
                Status = sprint.Status,
                Start = sprint.Start,
                End = sprint.End,
                Capacity = sprint.Capacity
            };
        }

        /// <summary>
        /// Converts an item model instance into the REST item DTO. The points are
        /// passed on as they are: <c>null</c>, so the sprint counts in items.
        /// </summary>
        /// <param name="item">The item model.</param>
        /// <returns>The REST item DTO.</returns>
        protected override RestApiScrumItem ToRestItem(ScrumItem item)
        {
            return new RestApiScrumItem
            {
                Id = item.Id.ToString(),
                Type = item.Type,
                Icon = item.Icon,
                Key = item.Key,
                Title = item.Title,
                Priority = item.Priority,
                Points = item.Points,
                SprintId = item.SprintId?.ToString(),
                Status = item.Status,
                Rank = item.Rank
            };
        }

        /// <summary>
        /// Creates a chore of the sprint, an item without estimate.
        /// </summary>
        /// <param name="id">The id of the item.</param>
        /// <param name="key">The key of the item.</param>
        /// <param name="title">The title of the item.</param>
        /// <param name="icon">The name of the light icon of the item.</param>
        /// <param name="status">The workflow status of the item.</param>
        /// <param name="rank">The rank of the item within the sprint.</param>
        /// <returns>The item.</returns>
        private static ScrumItem Chore(string id, string key, string title, string icon, string status, int rank)
        {
            return new ScrumItem
            {
                Id = Guid.Parse(id),
                Type = "chore",
                Icon = "wx-icon-light wx-icon-light-" + icon,
                Key = key,
                Title = title,
                Priority = "P3",
                Points = null,
                SprintId = _sprintId,
                Status = status,
                Rank = rank
            };
        }
    }
}
