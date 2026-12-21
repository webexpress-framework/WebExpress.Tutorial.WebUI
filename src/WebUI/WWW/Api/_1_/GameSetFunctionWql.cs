using System.Collections.Generic;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.Tutorial.WebUI.WebWql;
using WebExpress.WebApp.WebRestApi;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebIndex.Wql;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// The WQL prompt of the set function page. Its parser knows the set functions of the
    /// tutorial, so the prompt offers them after in and not in and checks their use.
    /// </summary>
    public sealed class GameSetFunctionWql : RestApiWqlPrompt<Game>, IPublicEndpoint
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public GameSetFunctionWql()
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
        /// Returns the statements the prompt lists as history, one per way to use a set function.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>The statements.</returns>
        protected override IEnumerable<string> GetHistory(IRequest request)
        {
            yield return "Name in favorites()";
            yield return "ReleaseYear in classicYears()";
            yield return "Name in ('Tales of Monkey Island', favorites())";
            yield return "Name not in favorites() and IsRemake = false";
        }
    }
}
