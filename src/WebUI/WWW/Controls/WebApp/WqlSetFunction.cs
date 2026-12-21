using System.Net.Http;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebControl;
using WebExpress.WebApp.WebData;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebApp
{
    /// <summary>
    /// Represents the tutorial page of the WQL set functions: functions whose value is a set
    /// and stands for the list of in and not in, such as currentGroups().
    /// </summary>
    [WebIcon<IconFilter>]
    [Title("WqlSetFunction")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebApp>]
    public sealed class WqlSetFunction : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page.</param>
        /// <param name="sitemapManager">The sitemap manager for managing site navigation.</param>
        public WqlSetFunction(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            Stage.Description = @"A WQL set function computes a set of values instead of one value, such as the groups of the signed-in user or the favorites of a visitor. It derives from `WqlExpressionNodeFilterFunctionSet<TIndexItem>` and stands where the list of `in` and `not in` stands: alone, as in `Name in favorites()`, or among further values, as in `Name in ('Tales of Monkey Island', favorites())`, whose list its values join. An item meets `in` when its attribute equals one of the values, compared as a literal of the list would be: a text attribute as a phrase, any other attribute by equality after converting the value into its type. An empty set adds no value, so `in` then matches nothing and `not in` everything. The values are computed when the query runs, so a stored query always sees the current ones. Below, the search opens with `Name in favorites()`; try `ReleaseYear in classicYears()` or `Name not in favorites()`. The prompt offers the set functions right after `in`.";

            var search = new ControlAdvancedSearch("mySetFunctionSearch")
            {
                Wql = _ => "Name in favorites()"
            }
                .DataService<GameSetFunctionWql>();
            search.Resource<GamesResource>().Model("search");

            // the cards sit right under the section headings of this page, so their titles are fourth-level
            var tile = new ControlDataTile("mySetFunctionTiles") { HeadingLevel = _ => 4 }.Resource<GamesResource>();

            Stage.Controls =
            [
                new ControlViewState<DataQueryState>("mySetFunctionViewState")
                    // the search opens with this statement, so the tiles start with its result
                    .State(s => s.Wql = "Name in favorites()")
                    .Service<GameSetFunctionTile>(svc => svc.Method(HttpMethod.Get).UpdateMethod(HttpMethod.Put))
                    .Resource<GamesResource>(r => r
                        .Service<GameSetFunctionTile>()
                        .Page().PageSize().Search().Wql().Filter().OrderBy().OrderDir()),
                search,
                tile
            ];

            Stage.Code = @"
            public sealed class WqlFunctionFavorites : WqlExpressionNodeFilterFunctionSet<Game>
            {
                public WqlFunctionFavorites()
                    : base(""favorites"", 0, 0)
                {
                }

                protected override IEnumerable<object> EvaluateSet(IReadOnlyList<object> arguments)
                {
                    return [""The Curse of Monkey Island"", ""Return to Monkey Island""];
                }
            }";

            Stage.AddProperty
            (
                "EvaluateSet",
                "`EvaluateSet` computes the values of the set from the values of the arguments; the constructor names the function and declares the smallest and the largest number of arguments, which the parser checks. A null value is left out. The values need not be text: `classicYears()` answers numbers, and `ReleaseYear in classicYears()` compares them with the number attribute. A value that does not convert into the type of the attribute equals nothing.",
                @"
                public sealed class WqlFunctionClassicYears : WqlExpressionNodeFilterFunctionSet<Game>
                {
                    public WqlFunctionClassicYears()
                        : base(""classicYears"", 0, 0)
                    {
                    }

                    protected override IEnumerable<object> EvaluateSet(IReadOnlyList<object> arguments)
                    {
                        return [1990, 1991];
                    }
                }"
            );

            Stage.AddProperty
            (
                "CreateWqlParser",
                "An endpoint makes the functions known by registering them with the parser it reads the WQL of its clients with. The prompt and the endpoint that runs the query have to know the same functions, otherwise the prompt accepts a statement the query refuses; this page therefore registers them in both. The prompt below offers the set functions after `in` and `not in`, and it reports a set function anywhere else, as in `Name = favorites()`, as an error: a set has no single value a comparison could use.",
                "A set function stands only after `in` or `not in`. On either side of a comparison, as a bound of `between` or as the argument of another function, the statement is refused with the error `wql.function_set_misplaced`.",
                @"
                protected override WqlParser<Game> CreateWqlParser()
                {
                    var parser = base.CreateWqlParser();
                    parser.RegisterFunction<WqlFunctionFavorites>();
                    parser.RegisterFunction<WqlFunctionClassicYears>();

                    return parser;
                }

                new ControlDataWqlPrompt(""mySetFunctionPrompt"")
                    .DataService<GameSetFunctionWql>();",
                new ControlDataWqlPrompt("mySetFunctionPrompt")
                    .DataService<GameSetFunctionWql>()
            );

            Stage.AddProperty
            (
                "RegisterWqlFunction",
                "An application that wants a function in every statement registers it once with the index manager, whose parsers every WebApp endpoint uses by default. A function written for every item type is registered as its open generic type and closed with the item type of each parser; functions of the signed-in account, such as `currentGroups()`, suit this form. A closed type serves the statements over its own item type only.",
                @"
                var indexManager = WebEx.ComponentHub.GetComponentManager<IndexManager>();

                // one item type
                indexManager.RegisterWqlFunction<WqlFunctionFavorites>();

                // every item type: public sealed class WqlCurrentGroups<TIndexItem> : WqlExpressionNodeFilterFunctionSet<TIndexItem>
                indexManager.RegisterWqlFunction(typeof(WqlCurrentGroups<>));"
            );
        }
    }
}
