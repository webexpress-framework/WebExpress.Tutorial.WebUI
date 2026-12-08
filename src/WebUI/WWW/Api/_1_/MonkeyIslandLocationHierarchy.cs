using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebIndex.Queries;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// The endpoint of the hierarchy editor tutorial: the islands of Monkey Island as the top level
    /// and their locations below them. The hierarchy is kept in memory, apart from the one of the
    /// data tree tutorial, so the moves made on the tutorial page last until the server restarts
    /// and every visitor sees the same hierarchy.
    /// </summary>
    [Title("Monkey Island location hierarchy")]
    public sealed class MonkeyIslandLocationHierarchy : RestApiHierarchyEditor<Location>, IPublicEndpoint
    {
        private static readonly object _gate = new();
        private static Dictionary<string, string> _parents;
        private static Dictionary<string, Location> _locations;
        private static Dictionary<string, string> _islands;

        /// <summary>
        /// Returns a page of a level: the islands, or the locations below a node, by name.
        /// </summary>
        /// <param name="parentId">The parent, or null for the top level.</param>
        /// <param name="offset">The position of the first node of the page.</param>
        /// <param name="limit">The size of the page.</param>
        /// <param name="context">The query context.</param>
        /// <param name="request">The request.</param>
        /// <returns>The page.</returns>
        protected override RestApiHierarchyEditorPage RetrieveLevel(string parentId, int offset, int limit, IQueryContext context, IRequest request)
        {
            lock (_gate)
            {
                Seed();

                var level = _parents.Where(x => x.Value == parentId).Select(x => x.Key).OrderBy(Label, StringComparer.CurrentCultureIgnoreCase).ToList();

                return new RestApiHierarchyEditorPage
                {
                    Items = [.. level.Skip(offset).Take(limit).Select(Node)],
                    Total = level.Count
                };
            }
        }

        /// <summary>
        /// Returns a page of the nodes whose name or description contains the text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="offset">The position of the first match of the page.</param>
        /// <param name="limit">The size of the page.</param>
        /// <param name="context">The query context.</param>
        /// <param name="request">The request.</param>
        /// <returns>The page; the base adds the path of every match.</returns>
        protected override RestApiHierarchyEditorPage Search(string text, int offset, int limit, IQueryContext context, IRequest request)
        {
            lock (_gate)
            {
                Seed();

                var matches = _parents.Keys
                    .Where(x => Label(x).Contains(text, StringComparison.CurrentCultureIgnoreCase)
                        || (Description(x)?.Contains(text, StringComparison.CurrentCultureIgnoreCase) ?? false))
                    .OrderBy(Label, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();

                return new RestApiHierarchyEditorPage
                {
                    Items = [.. matches.Skip(offset).Take(limit).Select(Node)],
                    Total = matches.Count
                };
            }
        }

        /// <summary>
        /// Returns a node with its parent.
        /// </summary>
        /// <param name="id">The node.</param>
        /// <param name="context">The query context.</param>
        /// <param name="request">The request.</param>
        /// <returns>The node, or null when it is unknown.</returns>
        protected override RestApiHierarchyEditorNode RetrieveNode(string id, IQueryContext context, IRequest request)
        {
            lock (_gate)
            {
                Seed();

                return _parents.ContainsKey(id) ? Node(id) : null;
            }
        }

        /// <summary>
        /// Stores a move in the in-memory hierarchy. Every node may go anywhere: the base has already
        /// kept the node out of its own subtree, which is the one move it refuses.
        /// </summary>
        /// <param name="node">The node to move.</param>
        /// <param name="parent">The new parent, or null for the top level.</param>
        /// <param name="context">The query context.</param>
        /// <param name="request">The request.</param>
        /// <returns>Null when the node was moved; otherwise the reason.</returns>
        protected override string MoveNode(RestApiHierarchyEditorNode node, RestApiHierarchyEditorNode parent, IQueryContext context, IRequest request)
        {
            lock (_gate)
            {
                Seed();

                _parents[node.Id] = parent?.Id;

                return null;
            }
        }

        /// <summary>
        /// Builds the node of an id.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>The node.</returns>
        private static RestApiHierarchyEditorNode Node(string id)
        {
            var island = _islands.ContainsKey(id);

            return new RestApiHierarchyEditorNode
            {
                Id = id,
                Label = Label(id),
                Description = Description(id),
                Icon = island ? "wx-icon-light wx-icon-light-map" : "wx-icon-light wx-icon-light-location-dot",
                Parent = _parents[id],
                Children = _parents.Count(x => x.Value == id)
            };
        }

        /// <summary>
        /// Returns the name of a node.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>The name.</returns>
        private static string Label(string id)
        {
            return _islands.TryGetValue(id, out var island) ? island : _locations[id].Text;
        }

        /// <summary>
        /// Returns the description of a node.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>The description, or null for an island.</returns>
        private static string Description(string id)
        {
            return _locations.TryGetValue(id, out var location) ? location.Description : null;
        }

        /// <summary>
        /// Turns a name into an id that an address carries without escaping.
        /// </summary>
        /// <param name="name">The name, such as Mêlée Island.</param>
        /// <returns>The id, such as melee-island.</returns>
        private static string Slug(string name)
        {
            var letters = name.Normalize(NormalizationForm.FormD)
                .Where(x => CharUnicodeInfo.GetUnicodeCategory(x) != UnicodeCategory.NonSpacingMark)
                .ToArray();

            return new string(letters).ToLowerInvariant().Replace(' ', '-');
        }

        /// <summary>
        /// Builds the hierarchy from the locations of the view model on first use.
        /// </summary>
        private static void Seed()
        {
            if (_parents is not null)
            {
                return;
            }

            _parents = [];
            _locations = [];
            _islands = [];

            foreach (var location in ViewModel.MonkeyIslandLocations)
            {
                var island = "island-" + Slug(location.Island);
                if (!_islands.ContainsKey(island))
                {
                    _islands[island] = location.Island;
                    _parents[island] = null;
                }

                var id = location.Id.ToString();
                _locations[id] = location;
                _parents[id] = island;
            }
        }
    }
}
