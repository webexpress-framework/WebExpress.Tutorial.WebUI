using System;
using WebExpress.Tutorial.WebUI.WebFragment.ControlPage;
using WebExpress.Tutorial.WebUI.WebPage;
using WebExpress.Tutorial.WebUI.WebScope;
using WebExpress.Tutorial.WebUI.WWW.Api._1_;
using WebExpress.WebApp.WebScope;
using WebExpress.WebCore.WebAttribute;
using WebExpress.WebCore.WebIcon;
using WebExpress.WebCore.WebPage;
using WebExpress.WebCore.WebSitemap;
using WebExpress.WebCore.WebUri;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.WWW.Controls.WebUi
{
    /// <summary>
    /// Represents the file preview for the tutorial.
    /// </summary>
    [WebIcon<IconFilePowerpoint>]
    [Title("File Preview")]
    [Scope<IScopeGeneral>]
    [Scope<IScopeControl>]
    [Scope<IScopeControlWebUI>]
    public sealed class FilePreview : PageControl
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="pageContext">The context of the page, for the addresses of the samples.</param>
        /// <param name="sitemapManager">The sitemap manager that resolves the endpoints of the samples.</param>
        public FilePreview(IPageContext pageContext, ISitemapManager sitemapManager)
        {
            IUri File(string name) => sitemapManager.GetUri<FilePreviewSample>(pageContext).Add(new UriQuery("name", name));
            IUri Pdf() => sitemapManager.GetUri<ContentPdf>(pageContext).Add(new UriQuery("format", "showcase"), new UriQuery("name", "showcase.pdf"));
            string Image(string name) => pageContext.ApplicationContext.Route.Concat("assets/img/" + name).ToString();
            string Link(string name) => $"<a href=\"{File(name)}\">{name}</a>";

            ControlFileListItem Item(string name, IUri uri, IIcon icon, string description) => new()
            {
                Name = _ => name,
                Uri = _ => uri,
                Icon = _ => icon,
                Date = _ => DateTime.Now,
                Description = _ => description
            };

            Stage.Description = @"The file preview shows a picture or a document in a dialog, without leaving the page and without an office installation. It is part of WebUI and needs no control of its own: a click on a picture or a linked file of a text in the reading view or on an entry of a file list opens it. In the editor a click selects the picture instead, and the bubble menu offers its settings. The two buttons beside the document and the arrow keys left and right change the file. The slides of a presentation turn with the wheel, the arrow keys up and down, space, page up and down, and the buttons in the footer. CSV and XLSX files are shown in the read-only spreadsheet, Word documents as their sheets and presentations as their slides; the server prepares them. Pictures and PDF files are drawn by the browser.";

            Stage.Controls = [
                new ControlContent()
                {
                    Content = _ => $"<p>Click a picture or a file: the travel report is in {Link("logbook.docx")}, the slides are in {Link("expedition.pptx")}.</p><p><img src=\"{Image("image1.png")}\" alt=\"Moon.png\" width=\"240\"> <img src=\"{Image("image2.png")}\" alt=\"Beach.png\" width=\"240\"></p>"
                },
                new ControlFileList()
                    .Add(Item("expedition.pptx", File("expedition.pptx"), new IconFilePowerpoint(), "Presentation with pictures, a chart and a table"))
                    .Add(Item("logbook.docx", File("logbook.docx"), new IconFileWord(), "Document with header, footer, picture and formula"))
                    .Add(Item("budget.xlsx", File("budget.xlsx"), new IconFileExcel(), "Workbook, shown read-only"))
                    .Add(Item("crew.csv", File("crew.csv"), new IconFileCsv(), "Values stay the texts of the file"))
                    .Add(Item("showcase.pdf", Pdf(), new IconFilePdf(), "Shown by the viewer of the browser"))
            ];

            // the dialog pages through all file lists of the page, so a second copy would only
            // repeat every file
            Stage.DarkControls = null;

            Stage.Code = @"
            // the page: a link to a file is all it takes
            new ControlFileList()
                .Add(new ControlFileListItem()
                {
                    Name = _ => ""expedition.pptx"",
                    Uri = _ => sitemapManager.GetUri<FilePreviewSample>(pageContext).Add(new UriQuery(""name"", ""expedition.pptx""))
                });

            // the resource that hands out the file: it answers the preview after the same checks
            public IResponse Process(IRequest request)
            {
                var name = request.GetParameter(""name"")?.Value;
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
                    .AddHeaderContentType(""application/octet-stream"");
                response.Header.ContentDisposition = $""attachment; filename=\""{name}\"""";

                return response;
            }";

            Stage.AddProperty
            (
                "FilePreviewResponse",
                "The dialog asks the address of a document with `preview=true`. `FilePreviewResponse.IsRequested` recognizes the question and `FilePreviewResponse.Create` answers it: a workbook for CSV and XLSX, a page without scripts for DOCX and PPTX, the file itself for PDF. Preview and download share one address, so a permission check in front of the file protects both. A resource that does not answer the question offers the download only; pictures need nothing of it.",
                "if (FilePreviewResponse.IsRequested(request))\n{\n    return FilePreviewResponse.Create(name, content);\n}"
            );

            Stage.AddProperty
            (
                "File name",
                "The type of a file is told by the ending of its name. The name is taken from the attribute `data-file-name`, from a parameter `name`, `filename` or `file` of the address, from the path, or from the text of the link. An address that carries only an id therefore names the file beside it. Files of another site are not previewed; their links are followed as before.",
                "<a href=\"/download?id=42&amp;name=logbook.docx\">Travel report</a>",
                new ControlContent()
                {
                    Content = _ => $"<p>The text of this link names no file, its address does: <a href=\"{File("logbook.docx")}\">Travel report</a></p>"
                }
            );

            Stage.AddProperty
            (
                "data-wx-preview",
                "The attribute `data-wx-preview=\"off\"` leaves the pictures of an element alone, for example where they are mere decoration. It belongs on an element around the text, because the reading view drops unknown attributes from the text itself. A picture wrapped in a link that leads to no file follows its link in the reading view as well.",
                "<div data-wx-preview=\"off\">...</div>"
            );

            Stage.AddProperty
            (
                "Script",
                "A script opens the dialog itself with `webexpress.webui.FilePreview.open`. It takes the files to page through and the position of the one shown first. The type is one of `image`, `pdf`, `csv`, `xlsx`, `docx` and `pptx`; `typeOf` tells it from a file name.",
                "webexpress.webui.FilePreview.open([\n    { type: \"pptx\", src: \"/files/expedition.pptx\", name: \"expedition.pptx\" },\n    { type: \"image\", src: \"/files/moon.png\", name: \"moon.png\" }\n], 0);"
            );
        }
    }
}
