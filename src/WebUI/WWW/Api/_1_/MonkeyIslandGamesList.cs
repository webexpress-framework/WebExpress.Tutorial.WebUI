using System.Collections.Generic;
using System.Linq;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.WebApp.WebArrange;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebApplication;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebIndex.Queries;
using WebExpress.WebUI.WebControl;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// Represents a REST API list for managing and retrieving data about Monkey Island games.
    /// </summary>
    [Title("Monkey Island Games")]
    public sealed class MonkeyIslandGamesList : RestApiList<Game>, IPublicEndpoint
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="sitemapManager">The sitemap manager used to retrieve URIs for the application context.</param>
        /// <param name="applicationContext">The application context containing the current state of the application.</param>
        public MonkeyIslandGamesList(ISitemapManager sitemapManager, IApplicationContext applicationContext)
        {
        }

        /// <summary>
        /// Declares how a quickbar may arrange the games: by name or release year, in decades or
        /// as originals and remakes, and as a tree of each original with its remakes.
        /// </summary>
        /// <param name="definitions">The definitions to add to.</param>
        protected override void ConfigureArrange(ArrangeDefinitions<Game> definitions)
        {
            definitions
                .SortBy("name", "Name", "Name", "arrow-down-a-z")
                .SortBy("year", "ReleaseYear", "Release year", "calendar")
                .GroupBy("decade", x => $"{x.ReleaseYear / 10 * 10}s", "Decade", "calendar")
                .GroupBy("kind", x => x.IsRemake ? "Remake" : "Original", "Original or remake", "layers")
                .HierarchyBy("remake", x => OriginalOf(x)?.Id, "Remakes below their original", "sitemap");
        }

        /// <summary>
        /// Returns the games; the query of a request is applied to them.
        /// </summary>
        /// <param name="context">The query context.</param>
        /// <param name="request">The request.</param>
        /// <returns>The games.</returns>
        protected override IQueryable<Game> RetrieveSource(IQueryContext context, IRequest request)
        {
            return ViewModel.MonkeyIslandGames.AsQueryable();
        }

        /// <summary>
        /// Creates the list item of a game.
        /// </summary>
        /// <param name="item">The game.</param>
        /// <param name="context">The query context.</param>
        /// <param name="request">The request.</param>
        /// <returns>The list item.</returns>
        protected override RestApiListItem CreateListItem(Game item, IQueryContext context, IRequest request)
        {
            return new RestApiListItem
            {
                Id = item.Id.ToString(),
                Text = item.Name,
                SecondaryAction = GetSecondaryAction(request).ToJson(),
                Options = GetOptions(request).Select(option => option.ToJson())
            };
        }

        /// <summary>
        /// Finds the original a remake was made from. The data model keeps no link between them,
        /// which is the point of the demo: the hierarchy is a view the endpoint derives, here
        /// from a remake's name beginning with the name of its original.
        /// </summary>
        /// <param name="game">The game.</param>
        /// <returns>The original, or null for an original.</returns>
        private static Game OriginalOf(Game game)
        {
            return game.IsRemake
                ? ViewModel.MonkeyIslandGames
                    .Where(x => !x.IsRemake && game.Name.StartsWith(x.Name, System.StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(x => x.Name.Length)
                    .FirstOrDefault()
                : null;
        }

        /// <summary>
        /// Applies the specified filter criteria to the given query object.
        /// </summary>
        /// <param name="filter">
        /// A string representing the filter expression to apply. The format and supported 
        /// operators depend on the implementation.
        /// </param>
        /// <param name="query">
        /// The query object to which the filter will be applied.
        /// </param>
        /// <param name="request">
        /// The request that provides the operational context for resolving
        /// the appropriate REST API URI.
        /// </param>
        /// <returns>
        /// A query representing the filtered set of items that match the criteria defined by 
        /// the filter statement.
        /// </returns>
        protected override IQuery<Game> Filter(string filter, IQuery<Game> query, IRequest request)
        {
            if (string.IsNullOrEmpty(filter) || filter == "null")
            {
                return query;
            }

            // a typed term arrives as the user typed it, so an ordinal match would make the
            // search demo answer nothing for "monkey" and three games for "Monkey"
            return query.Where(x => x.Name.Contains(filter, System.StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Returns a collection of REST API options available for the specified 
        /// game and request context.
        /// </summary>
        /// <param name="row">
        /// The game entity for which to retrieve available REST API options.
        /// </param>
        /// <param name="request">
        /// The current request context that influences which options are generated.
        /// </param>
        /// <returns>
        /// An enumerable collection representing the available actions for the
        /// specified game and request. The collection may include options such as 
        /// editing, deleting, or modifying settings.
        /// </returns>
        private IEnumerable<RestApiOption> GetOptions(IRequest request)
        {
            yield return new RestApiOptionHeader(request)
            {
                Text = "webexpress.webapp:header.setting.label"
            };

            yield return new RestApiOptionEdit(request)
            {
                PrimaryAction = new ActionModal
                (
                    "modal",
                    TypeModalSize.ExtraLarge
                )
            };

            yield return new RestApiOptionSeparator(request);
            yield return new RestApiOptionDelete(request);
        }

        /// <summary>
        /// Retrieves the secondary action associated with the specified game 
        /// item, using the provided request context.
        /// </summary>
        /// <param name="request">
        /// The request context that may influence the retrieval of 
        /// the secondary action. Cannot be null.
        /// </param>
        /// <returns>
        /// An <see cref="IAction"/> representing the secondary action 
        /// for the specified game item, or null if no secondary 
        /// action is available.
        /// </returns>
        private IAction GetSecondaryAction(IRequest request)
        {
            return new ActionModal
            (
                "modal",
                TypeModalSize.ExtraLarge
            );
        }
    }
}