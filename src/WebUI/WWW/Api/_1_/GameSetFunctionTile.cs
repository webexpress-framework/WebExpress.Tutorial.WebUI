using System.Collections.Generic;
using System.Linq;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebWql;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebIndex.Queries;
using WebExpress.WebIndex.Wql;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// The tiles of the set function page. Its parser knows the same set functions as the
    /// prompt of the page, so a statement the prompt accepts also runs here.
    /// </summary>
    [Title("Games")]
    public sealed class GameSetFunctionTile : RestApiTile<Game>, IPublicEndpoint
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public GameSetFunctionTile()
        {
        }

        /// <summary>
        /// Creates the parser of a request with the set functions of the tutorial.
        /// </summary>
        /// <returns>The parser.</returns>
        protected override WqlParser<Game> CreateWqlParser()
        {
            return TutorialWqlFunctions.Register(base.CreateWqlParser());
        }

        /// <summary>
        /// Returns the games of the query as tiles.
        /// </summary>
        /// <param name="query">The query, filtered by the statement of the request.</param>
        /// <param name="context">The context of the query.</param>
        /// <param name="request">The request.</param>
        /// <returns>The tiles.</returns>
        protected override IEnumerable<RestApiTileItem> RetrieveItems(IQuery<Game> query, IQueryContext context, IRequest request)
        {
            return query.Apply(ViewModel.MonkeyIslandGames.AsQueryable())
                .Select(x => new RestApiTileItem()
                {
                    Id = x.Id.ToString(),
                    Title = x.Name,
                    Text = $"{x.ReleaseYear}"
                });
        }

        /// <summary>
        /// Filters by the statement of the request. A statement with errors filters nothing,
        /// since the prompt already shows the error.
        /// </summary>
        /// <param name="wqlStatement">The statement.</param>
        /// <param name="query">The query.</param>
        /// <param name="request">The request.</param>
        /// <returns>The filtered query.</returns>
        protected override IQuery<Game> Filter(IWqlStatement<Game> wqlStatement, IQuery<Game> query, IRequest request)
        {
            return wqlStatement is null || wqlStatement.HasErrors ? query : wqlStatement.ToQuery();
        }

        /// <summary>
        /// Filters by the text of the simple search mode.
        /// </summary>
        /// <param name="search">The text.</param>
        /// <param name="query">The query.</param>
        /// <param name="request">The request.</param>
        /// <returns>The filtered query.</returns>
        protected override IQuery<Game> Filter(string search, IQuery<Game> query, IRequest request)
        {
            return string.IsNullOrEmpty(search) || search == "null"
                ? query
                : query.Where(x => x.Name.Contains(search));
        }
    }
}
