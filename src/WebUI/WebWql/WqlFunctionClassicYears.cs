using System.Collections.Generic;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.WebIndex.Wql.Function;

namespace WebExpress.Tutorial.WebUI.WebWql
{
    /// <summary>
    /// The WQL set function <c>classicYears()</c> of the tutorial: the release years counted
    /// as classic. It shows that the values of a set need not be text: compared with a number
    /// attribute such as <c>ReleaseYear</c>, each value is converted into the type of the
    /// attribute and compared for equality, as a literal of an <c>in</c> list would be.
    /// </summary>
    public sealed class WqlFunctionClassicYears : WqlExpressionNodeFilterFunctionSet<Game>
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public WqlFunctionClassicYears()
            : base("classicYears", 0, 0)
        {
        }

        /// <summary>
        /// Computes the classic release years.
        /// </summary>
        /// <param name="arguments">No arguments.</param>
        /// <returns>The years.</returns>
        protected override IEnumerable<object> EvaluateSet(IReadOnlyList<object> arguments)
        {
            return [1990, 1991];
        }
    }
}
