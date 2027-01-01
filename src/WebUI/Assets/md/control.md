# Controls overview

WebExpress ships a rich set of ready-to-use controls that cover everything from typography and layout to forms, data collections and live, REST-backed surfaces. Controls come in two layers: **WebUI** controls render static, server-side HTML (`ControlButton`, `ControlTable`, …), while **WebApp** controls (the `ControlData*` family) bind to a REST service and hydrate themselves on the client.

The tables below summarize the available controls and what each one is for. Pick a control from the navigation to see it live, together with its properties and code. For the full reference and more examples, visit https://webexpress-framework.github.io/WebExpress.WebUI/.

## Layout & containers

| Control | Description |
| --- | --- |
| `ControlPanel` | Generic container that groups and styles child controls. |
| `ControlCard` | Bordered card surface with optional header and footer. |
| `ControlBox` | Enclosing frame around content that belongs together, to set it apart, organize it or draw the eye to it. Draws exactly one frame chosen by layout - solid, dashed, dotted, double, a bar on the leading edge, raised, inset or none - with an optional label and accent. The body is composed from the controls added directly and from fragments registered for the box sections under the scope of the box type. Also available as an add-on of the WYSIWYG editor, whose reading view is this control. |
| `ControlFlex` | Flexbox container for one-dimensional layouts. |
| `ControlGrid` | Responsive grid container for column-based layouts. |
| `ControlGroup` | Items laid out as fields of one surface, divided by hairlines. For things read as one statement about one subject - a row of metrics, a set of entry paths, the columns of a help area - where separate framed boxes would read as separate claims. Takes any control as a field, divides the width evenly, and keeps the dividers correct when the row wraps. |
| `ControlSplit` | Two resizable panes separated by a draggable splitter. |
| `ControlMasterDetail` | List on the left, detail loaded on demand on the right, with a splitter between them and a sequential single-column mode on narrow screens. |
| `ControlCenter` | Centers its content horizontally and vertically. |
| `ControlOverflow` | Scrollable region that clips overflowing content. |
| `ControlFrame` | Bordered frame with an optional title around its content. |
| `ControlResponsive` | Shows or hides content based on the viewport breakpoint. |
| `ControlView` | Several views of one subject behind one switch, with a shared header and footer around them. The switch is the framework-wide one; the layout decides whether the active view is named beside it. Comes back in the view the user last chose. |
| `ControlAccordion` | Stack of collapsible sections, one open at a time by default. |
| `ControlSection` | Flat, collapsible section: a quiet upper-case label over a body with a vertical guide line, without the frame of a card. Carries an accent color and a badge, and lays out stacked, beside its label or on a rule. For a page that shows one subject from many angles. |
| `ControlOffcanvas` | Drawer panel that slides in from an edge of the viewport. |

## Typography & content

| Control | Description |
| --- | --- |
| `ControlText` | Text with formatting, including inline Markdown. |
| `ControlContent` | Reading view of stored text, in either of the two formats it is written in. Rich text is the working surface the editor stores - add-on frames with their headers and handles, framed tables with column resizers, the guard paragraphs around non-editable blocks - and is stripped of that scaffolding on the client, so one stored value serves both the author and the reader. Markdown is parsed on the server by the same parser that backs `ControlText`; `EditorContent.ConvertToMarkdown` brings an editor value into that format. Display only, and the read side of `ControlSmartEdit` and of the editor table template. |
| `ControlHtml` | Renders raw, trusted HTML. |
| `ControlCode` | Syntax-highlighted source code block. |
| `ControlLine` | Horizontal divider line. |
| `ControlIcon` | A single icon from the icon set. |
| `ControlImage` | Responsive image with optional link. |
| `ControlCanvas` | Raw drawing surface painted from JavaScript. |
| `ControlBarcode` | Value encoded as a scannable graphic: Code 128, Code 39, EAN-13, EAN-8 or a QR code, drawn as inline SVG. |
| `ControlLink` | A hyperlink to a route or external URL. |
| `ControlLinkList` | Group of related links under a shared heading and icon. |
| `ControlAttribute` | Inline label/value attribute chip. |
| `ControlDescriptionList` | Key/value definition list, vertical or side-by-side. |
| `ControlDate` | Formatted, read-only date display. |

## Buttons & actions

| Control | Description |
| --- | --- |
| `ControlButton` | Clickable button that triggers an action or submits a form. |
| `ControlButtonLink` | Link styled as a button. |
| `ControlSplitButton` | Button with an attached dropdown of secondary actions. |
| `ControlSplitButtonLink` | Split button whose primary action is a link. |
| `ControlButtonGroup` | Set of buttons joined into a single segmented control. |
| `ControlToolbar` | Bar of buttons, labels, dropdowns and dividers. |
| `ControlDropdown` | Toggleable menu of links and actions. |

## Forms & input

| Control | Description |
| --- | --- |
| `ControlForm` | Form container with validation and submit handling. |
| `ControlFormItemInputText` | Single-line or multi-line text input. |
| `ControlFormItemInputPassword` | Password input with reveal and strength hints. |
| `ControlFormItemInputCheck` | Checkbox or switch. |
| `ControlFormItemInputRadio` | Radio button group. |
| `ControlFormItemInputChoice` | Segmented choice: a few mutually exclusive options as a row of buttons, optionally with an accent dot per option and narrowed to the value of another input. |
| `ControlFormItemInputCombo` | Dropdown selection input. |
| `ControlFormItemInputCascading` | Dependent selection levels where each level's options derive from the previous choice. |
| `ControlFormItemInputSlider` | Range slider for numeric input. |
| `ControlFormItemInputRating` | Star rating input. |
| `ControlFormItemInputBarcode` | Barcode value as text, with a live preview of the symbol it encodes. |
| `ControlFormItemInputTrafficLight` | Traffic light status picker (red/yellow/green). |
| `ControlFormItemInputEstimate` | Estimate picked from a configurable scale (e.g. story points). |
| `ControlFormItemInputDate` | Date input with a picker. |
| `ControlFormItemInputCalendar` | Inline calendar selection. |
| `ControlFormItemInputTile` | Selection from a grid of tile cards, with an optional search box and narrowing to the value of another input. |
| `ControlSelection` | Multi-item selection list. |
| `ControlColor` | Color picker. |
| `ControlUpload` | File upload with drag-and-drop. |
| `ControlSmartEdit` | Inline edit of a single value in place, without leaving the view: a pen on hover opens the configured editor over the value and saves it through a form action or through the host. An unset value reads as the editor's placeholder, so it stays reachable. With a WYSIWYG editor the read view is a `ControlContent`, so the value reads as a document rather than as editor markup. |
| `ControlLogin` | Ready-made sign-in form. |

## Data & collections

| Control | Description |
| --- | --- |
| `ControlTable` | Sortable, templated data table. |
| `ControlList` | Vertical list of items. |
| `ControlFileList` | List of files with icons and metadata. Files that share a name are folded into one row that unfolds to its earlier versions, and a host may take over the description column to offer an inline editor there. |
| File preview | Dialog that shows the pictures, PDF, Word, PowerPoint, Excel and CSV files of a text or a file list and pages through them. No control of its own: a link to a file opens it. |
| `ControlTile` | Grid of tile cards, each laid out as kicker, title, body and footer. |
| `ControlKanban` | Drag-and-drop kanban board. |
| `ControlDashboard` | Configurable widget dashboard. |
| `ControlTree` | Hierarchical, expandable tree. |
| `ControlPagination` | Page navigation for paged data. |
| `ControlCarousel` | Rotating slideshow of items. |
| `ControlSchedule` | Calendar of time-based items in an agenda, week or month view. |
| `ControlChart` | Line, bar, pie, doughnut, radar, polar area, bubble and scatter charts, drawn as SVG without a third-party library; theme-aware, with toggleable legend, tooltip and keyboard reading. |
| `ControlHeatMap` | Read-only grid of values coloured on a gradient. |
| `ControlGraphViewer` | Interactive node/edge graph viewer. |

## Navigation

| Control | Description |
| --- | --- |
| `ControlBreadcrumb` | Path of links to the current location. |
| `ControlSidebar` | Vertical navigation sidebar with collapsible tree items, badges, colors and per-item "..." options menus. |
| `ControlTab` | Tabbed navigation between panels. |
| `ControlNavbar` | Top navigation bar. |
| `ControlQuickbar` | The bar above a table or list: filter chips - buttons, avatars, dropdowns and multi-selects - plus a chip that creates a new filter, and items that sort, group and nest the records. |
| `ControlSearch` | Search box with suggestions. |
| `ControlSearchContent` | Search that highlights matches in the page content. |
| `ControlNavigation` | Grouped navigation menu of links and sections. |

## Feedback, status & overlays

| Control | Description |
| --- | --- |
| `ControlAlert` | Prominent, optionally dismissible message box. |
| `ControlDismissible` | Panel the user can dismiss, staying hidden afterwards. |
| `ControlCallout` | Bordered note that highlights related information. |
| `ControlBadge` | Small count or status label. |
| `ControlTag` | Compact, colored keyword tag. |
| `ControlProgress` | Determinate progress bar. |
| `ControlMultipleProgressBar` | Progress bar split into several colored, labelled segments. |
| `ControlSla` | State of a service level agreement: status, consumed budget and remaining time. |
| `ControlTrafficLight` | Read-only red/yellow/green status indicator. |
| `ControlSpinner` | Indeterminate loading spinner. |
| `ControlSkeleton` | Shimmering placeholder shown while content loads. |
| `ControlEmptyState` | Icon, message and action shown when there is no data. |
| `ControlSteps` | Numbered step/progress indicator, in a row, inline beside its labels, or stacked vertically. |
| `ControlTimeline` | Chronological list of events along a rail. |
| `ControlStat` | Compact metric (KPI) tile with a trend delta. |
| `ControlCardCounter` | Counter card with an icon and a progress bar. |
| `ControlAvatar` | User avatar with image or initials. |
| `ControlAvatarGroup` | Overlapping stack of avatars with a `+N` overflow. |
| `ControlAvatarDropdown` | Avatar with an attached dropdown menu. |
| `ControlPopover` | Click/hover overlay with a title and rich content. |
| `ControlTooltip` | Short hint shown on hover or focus. |
| `ControlAttention` | Rings that run outwards from another control to draw the eye to it. |
| `ControlModalForm` | Modal dialog hosting a form. |
| `ControlModalLogin` | Modal dialog framing the login control, so signing in happens on top of the current page. |
| `ControlPasswordChange` | Form in which a signed-in user replaces their password: current, new and repeated password, posted as JSON. |
| `ControlModalPasswordChange` | Modal dialog framing the password change control, so the password is changed on top of the current page. |
| `ControlToast` | Transient toast notification. |

## WebApp controls (REST-backed)

| Control | Description |
| --- | --- |
| `ControlDataList` | List bound to a REST endpoint. |
| `ControlDataTable` | Table bound to a REST endpoint, with server paging. |
| `ControlDataTab` | Tabs whose content is loaded on demand. |
| `ControlDataTile` | Tile grid bound to a REST endpoint. |
| `ControlDataFeed` | Entries stacked newest first — heading, a quiet line of context, the text, and beside it the pictures the entry brought, several of which become a slideshow — with tags and figures at the foot and a button under the column that fetches the next page and appends it. The counterpart of the list for content that is read rather than scanned: a list pages and replaces its rows, a feed grows and keeps what has been read. |
| `ControlDataFileView` | One set of files in several interchangeable presentations: the tabular file list and a tile board are built in, further ones are added by the page, and all of them render the same files, so switching never re-queries. Descriptions are edited in place, an upload control bound to the view makes a finished upload show up without a reload, and a name that is already there becomes a new version of that file rather than a second entry. |
| `ControlDataKanban` | Kanban board persisted through a REST service. |
| `ControlDataGantt` | Interactive gantt chart with drag-and-drop scheduling and dependency links, persisted via REST; an optional sandbox keeps changes local until they are saved or discarded. |
| `ControlDataDashboard` | Dashboard of widget columns, loaded and saved via REST: add / rename / resize / recolor / reorder / delete columns and add / configure / delete widgets through "…" menus, with the addable widget types supplied by the server. |
| `ControlDataForm` | Form that loads and submits against a REST endpoint. |
| `ControlDataFormEditor` | Visual editor for building form definitions. |
| `ControlDataModalEditor` | Fullscreen dialog for writing one document — a title on the dialog's own title bar and a rich-text body filling its content. It separates the two things a single save button normally has to pretend are one: every change is written to a draft endpoint within a second of the typing stopping, and the submit publishes through the record endpoint, which applies the text and ends the draft in its own transaction. The footer bar carries a switch to the reading view of the body (what publishing would show, built by `ControlContent`), the save state, who else is in the document, and an overflow menu holding the discard. Without a draft endpoint — or with `Draft` turned off — it is an ordinary edit dialog with save and cancel. |
| `ControlDataModalSpreadsheet` | Fullscreen dialog for working on one workbook — the workbook kind of the same document dialog: a name on the title bar and a spreadsheet filling the content. Every change goes to a draft endpoint while the author works, the submit publishes through the record endpoint, which applies the workbook and ends the draft. The workbook travels as its JSON under the body field name and is read on the server with `SpreadsheetWorkbook.Parse`. The reading view on the footer bar is the same workbook read-only, without toolbar and formula bar; sharing, save state and the overflow menu with the discard are those of `ControlDataModalEditor`. |
| `ControlDataWizard` | Multi-step wizard backed by a REST service: a step indicator that reads back the answers, per-step validation, and steps that the server renders on demand or skips. |
| `ControlDataWorkflow` | Visual workflow/state-machine editor. |
| `ControlDataDropdown` | Dropdown whose items are queried from a service. |
| `ControlDataSearch` | Search box whose suggestions come from a REST endpoint, each one a link that opens its target; an empty term offers what the endpoint suggests up front. |
| `ControlDataFormItemInputCascading` | Cascading selection whose levels are fetched from a REST endpoint on demand. |
| `ControlDataAvatarDropdown` | User picker that searches a directory service. |
| `ControlDataSelectionTheme` | Theme picker loaded and persisted via REST. |
| `ControlDataTag` | Tag surface with live add, remove and suggestions. |
| `ControlDataTrafficLight` | Traffic light status loaded and persisted via REST. |
| `ControlDataQuickbar` | Quickbar whose filter definitions come from a service and whose sort, group and hierarchy items take their options from the endpoint of the records. |
| `ControlDataWqlPrompt` | WQL query prompt with suggestions and history. |
| `ControlAdvancedSearch` | Advanced search built on the WQL prompt. |
| `ControlDataLogin` | Sign-in form that submits credentials via REST. |
| `ControlDataModalLogin` | Login dialog framing the REST sign-in form, so signing in happens on top of the current page. |
| `ControlDataPasswordChange` | Password change form that posts through a data service to a `RestApiPasswordChange` endpoint. |
| `ControlDataModalPasswordChange` | Password change dialog framing the REST-backed form. |
| `ControlDataComment` | Comment thread loaded from a REST endpoint. |
| `ControlDataWatcher` | Avatar group of an object's watchers, with live add/remove. |
| `ControlDataAssignment` | The person responsible for an object as one row, rendered on the server; assign to me, unassign and assign to someone else are stored via REST and redraw the row without reloading the page. |
| `ControlLike` | A like: how many have joined it, and a way for the reader to join it too. The count is rendered by the server and the click posts a toggle, repainting the figure from the answer rather than counting up locally - two readers clicking at once would otherwise each see only their own. Without an address it stays a plain number, which is what a reader who is not signed in gets. The figures under a `ControlDataFeed` entry are the same control. |
| `ControlDataPermission` | Group-to-policy assignments of a protected resource (identity model) as a table of groups with inline editable policy chips, an assign dialog, paging and revoke; the toolbar above it carries an optional title and the tools fragments contribute. |
| `ControlDataRelationView` | The semantic relations of one object — *blocks*, *causes*, *references*, *duplicate of*, … — grouped by what the relation says and rendered as a list or as a graph, plus web links to addresses outside the application. Both categories share one generic entity. The add dialog lists the registered link systems, so a system or a relation a plugin contributes appears without a change to the page. |
| `ControlDataRelationEditor` | Administers the relation types of a class: both labels of the relation, the classes it accepts, its cardinality, its effect on the workflow, its usage and whether it may still be used, with an editor that previews the relation from either end and drag-and-drop ordering. |
| `ControlDataScrumBacklog` | Scrum backlog with sprints and drag-and-drop ranking. |
| `ControlDataScrumSprint` | Active sprint overview with a burndown chart. |
| `ControlDataScrumTeam` | Sprint team as an avatar group with a modal of story points or items. |
| `ControlDataScrumVelocity` | Velocity of the last few sprints as a bar chart. |
| `ControlChat` | Real-time chat surface. |
| `ControlCollaborative` | Live presence and collaborative editing indicators. |
| `ControlProgressTask` | Progress of a long-running background task. |
| `ControlStatusTask` | Status of a long-running background task as a single colored dot (red error, green done, yellow warning, blue running). |
| `ControlSystemMetric` | Live gauge for one system metric of the server (CPU load or memory usage) as a bar or a sparkline chart, pushed over the message queue WebSocket. |
| `ControlMessageQueueStatus` | Live status of the message queue. |
| `ControlPopupNotification` | Toast-style popup notifications. |
