using System.Collections.Generic;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.WebIndex.Wql.Function;

namespace WebExpress.Tutorial.WebUI.WebWql
{
    /// <summary>
    /// The WQL set function <c>favorites()</c> of the tutorial: the names of the games the
    /// visitor marked as favorites, so that <c>Name in favorites()</c> selects them. A real
    /// application would read the marks of the signed-in account here; the tutorial keeps a
    /// fixed list, since the point is where the values go, not where they come from.
    /// </summary>
    public sealed class WqlFunctionFavorites : WqlExpressionNodeFilterFunctionSet<Game>
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public WqlFunctionFavorites()
            : base("favorites", 0, 0)
        {
        }

        /// <summary>
        /// Computes the names of the favorite games. The method runs when the query runs, not
        /// when the statement is parsed, so a stored statement always sees the current marks.
        /// </summary>
        /// <param name="arguments">No arguments.</param>
        /// <returns>The names.</returns>
        protected override IEnumerable<object> EvaluateSet(IReadOnlyList<object> arguments)
        {
            return ["The Curse of Monkey Island", "Return to Monkey Island"];
        }
    }
}
