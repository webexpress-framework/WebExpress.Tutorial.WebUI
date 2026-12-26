using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using WebExpress.Tutorial.WebUI.Model;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebEndpoint;
using WebExpress.WebCore.WebMessage;
using WebExpress.WebCore.WebResource;
using WebExpress.WebUI.WebPreview;
using WebExpress.WebUI.WebXlsx;

namespace WebExpress.Tutorial.WebUI.WWW.Api._1_
{
    /// <summary>
    /// Hands out the files of the file preview tutorial, as a download and as their preview.
    /// </summary>
    /// <remarks>
    /// The file is named by the parameter <c>name</c>, which is also where the preview dialog
    /// reads the type of the file from. Preview and download share one address, so whatever an
    /// application checks before it hands out a file holds for both.
    /// </remarks>
    [Segment("file-preview-sample")]
    [Title("File preview sample")]
    public sealed class FilePreviewSample : IResource, IPublicEndpoint
    {
        /// <summary>
        /// Returns the named file, or its preview when the dialog asks for it.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>The file, its preview, or not found for an unknown name.</returns>
        public IResponse Process(IRequest request)
        {
            var name = request?.GetParameter("name")?.Value;
            var content = Load(name);

            if (content is null)
            {
                return new ResponseNotFound();
            }

            if (FilePreviewResponse.IsRequested(request))
            {
                return FilePreviewResponse.Create(name, content);
            }

            var response = new ResponseOK { Content = content }
                .AddHeaderContentType("application/octet-stream");
            response.Header.ContentDisposition = $"attachment; filename=\"{name}\"";

            return response;
        }

        /// <summary>
        /// Releases the resources of the endpoint.
        /// </summary>
        public void Dispose()
        {
        }

        /// <summary>
        /// Loads one of the samples. Only the names listed here are answered, so a request cannot
        /// reach any other resource of the assembly.
        /// </summary>
        /// <param name="name">The file name.</param>
        /// <returns>The file, or null.</returns>
        private static byte[] Load(string name)
        {
            return name switch
            {
                "logbook.docx" or "expedition.pptx" => LoadAsset(name),
                "budget.xlsx" => XlsxWorkbook.FromSpreadsheet(SpreadsheetSamples.Budget()).ToArray(),
                "crew.csv" => Encoding.UTF8.GetBytes("Name;Role;Cabin\nGuybrush;Captain;007\nElaine;Governor;001\nMurray;\"Skull; evil\";-\n"),
                _ => null
            };
        }

        /// <summary>
        /// Reads a file embedded in the plugin.
        /// </summary>
        /// <param name="name">The file name.</param>
        /// <returns>The file, or null.</returns>
        private static byte[] LoadAsset(string name)
        {
            // the resource name keeps the folder separator of the build machine
            var assembly = Assembly.GetExecutingAssembly();
            var resource = assembly.GetManifestResourceNames()
                .FirstOrDefault(x => x.Replace('\\', '.').Replace('/', '.').EndsWith(".Assets.files." + name, StringComparison.Ordinal));

            if (resource is null)
            {
                return null;
            }

            using var stream = assembly.GetManifestResourceStream(resource);
            using var memory = new MemoryStream();
            stream.CopyTo(memory);

            return memory.ToArray();
        }
    }
}
