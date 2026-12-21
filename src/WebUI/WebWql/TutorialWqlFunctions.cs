using WebExpress.Tutorial.WebUI.Model;
using WebExpress.WebIndex.Wql;

namespace WebExpress.Tutorial.WebUI.WebWql
{
    /// <summary>
    /// Registers the set functions of the tutorial with a parser. The prompt and the tile
    /// endpoint of the set function page both call it, because a statement has to be read
    /// with the same functions where it is suggested and where it is run; an application
    /// that wants them everywhere registers them once with the index manager instead.
    /// </summary>
    public static class TutorialWqlFunctions
    {
        /// <summary>
        /// Adds <c>favorites()</c> and <c>classicYears()</c> to a parser over games.
        /// </summary>
        /// <param name="parser">The parser.</param>
        /// <returns>The same parser.</returns>
        public static WqlParser<Game> Register(WqlParser<Game> parser)
        {
            parser.RegisterFunction<WqlFunctionFavorites>();
            parser.RegisterFunction<WqlFunctionClassicYears>();

            return parser;
        }
    }
}
