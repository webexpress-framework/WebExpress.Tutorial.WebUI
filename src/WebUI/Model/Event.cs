namespace WebExpress.Tutorial.WebUI.Model
{
    /// <summary>
    /// Represents various events that can occur in the WebUI.
    /// </summary>
    public enum Event
    {
        /// <summary>
        /// Announces an applied cookie notice or consent decision.
        /// </summary>
        COOKIE_CHANGE_EVENT,

        /// <summary>
        /// Event triggered when the visibility of an element changes.
        /// </summary>
        CHANGE_VISIBILITY_EVENT,

        /// <summary>
        /// Event triggered when an element is clicked.
        /// </summary>
        CLICK_EVENT,

        /// <summary>
        /// Event triggered when an element is double-clicked.
        /// </summary>
        DOUBLE_CLICK_EVENT,

        /// <summary>
        /// Event triggered when a filter changes, typically in search or filter controls.
        /// </summary>
        CHANGE_FILTER_EVENT,

        /// <summary>
        /// Event triggered when the sort, grouping or hierarchy of a quickbar scope changes.
        /// </summary>
        CHANGE_ARRANGE_EVENT,

        /// <summary>
        /// Event triggered when a dropdown menu is shown.
        /// </summary>
        DROPDOWN_SHOW_EVENT,

        /// <summary>
        /// Event triggered when a dropdown menu is hidden.
        /// </summary>
        DROPDOWN_HIDDEN_EVENT,

        /// <summary>
        /// Event triggered when a favorite changes.
        /// </summary>
        CHANGE_FAVORITE_EVENT,

        /// <summary>
        /// Event triggered when columns are reordered in a table control.
        /// </summary>
        COLUMN_REORDER_EVENT,

        /// <summary>
        /// Event triggered when a search/filter is applied to a column.
        /// </summary>
        COLUMN_SEARCH_EVENT,

        /// <summary>
        /// Event triggered when rows are reordered in a table control.
        /// </summary>
        ROW_REORDER_EVENT,

        /// <summary>
        /// Event triggered when a table is sorted.
        /// </summary>
        TABLE_SORT_EVENT,

        /// <summary>
        /// Event triggered when the value of an input or control changes.
        /// </summary>
        CHANGE_VALUE_EVENT,

        /// <summary>
        /// Event triggered when a item is moved.
        /// </summary>
        MOVE_EVENT,

        /// <summary>
        /// Event triggered when items of the drag-and-drop protocol are dropped on a target.
        /// </summary>
        DROP_EVENT,

        /// <summary>
        /// Event triggered while items of the drag-and-drop protocol are over a target; cancelable.
        /// </summary>
        DROP_CHECK_EVENT,

        /// <summary>
        /// Event triggered when the chosen items of a multi-selection change.
        /// </summary>
        SELECTION_CHANGED_EVENT,

        /// <summary>
        /// Event triggered when the page changes in a pagination control.
        /// </summary>
        CHANGE_PAGE_EVENT,

        /// <summary>
        /// Event triggered when a modal is shown.
        /// </summary>
        MODAL_SHOW_EVENT,

        /// <summary>
        /// Event triggered when a modal is hidden.
        /// </summary>
        MODAL_HIDE_EVENT,

        /// <summary>
        /// Event triggered when data is requested.
        /// </summary>
        DATA_REQUESTED_EVENT,

        /// <summary>
        /// Event triggered when data has arrived.
        /// </summary>
        DATA_ARRIVED_EVENT,

        /// <summary>
        /// Event triggered when data could not be loaded or encoded.
        /// </summary>
        DATA_ERROR_EVENT,

        /// <summary>
        /// Event triggered when a task starts.
        /// </summary>
        TASK_START_EVENT,

        /// <summary>
        /// Event triggered when a task is updated.
        /// </summary>
        TASK_UPDATE_EVENT,

        /// <summary>
        /// Event triggered when a task is finished.
        /// </summary>
        TASK_FINISH_EVENT,

        /// <summary>
        /// Event triggered when the size changes.
        /// </summary>
        SIZE_CHANGE_EVENT,

        /// <summary>
        /// Event triggered when an element is hidden.
        /// </summary>
        HIDE_EVENT,

        /// <summary>
        /// Event triggered when an element is shown.
        /// </summary>
        SHOW_EVENT,

        /// <summary>
        /// Event triggered when an element is updated.
        /// </summary>
        UPDATED_EVENT,

        /// <summary>
        /// Event triggered when an element is added.
        /// </summary>
        ADD_EVENT,

        /// <summary>
        /// Event triggered when an element is removed.
        /// </summary>
        REMOVE_EVENT,

        /// <summary>
        ///  Event triggered when inline editing starts.
        /// </summary>
        START_INLINE_EDIT_EVENT,

        /// <summary>
        /// Event triggered when inline editing is saved.
        /// </summary>
        SAVE_INLINE_EDIT_EVENT,

        /// <summary>
        /// Event triggered when inline editing ends (regardless if saved or canceled).
        /// </summary>
        END_INLINE_EDIT_EVENT,

        /// <summary>
        /// Event triggered when a file is selected.
        /// </summary>
        FILE_SELECTED_EVENT,

        /// <summary>
        /// Event triggered when a file upload completes successfully.
        /// </summary>
        UPLOAD_SUCCESS_EVENT,

        /// <summary>
        /// Event triggered when a file upload fails.
        /// </summary>
        UPLOAD_ERROR_EVENT,

        /// <summary>
        /// Event triggered to indicate upload progress.
        /// </summary>
        UPLOAD_PROGRESS_EVENT,

        /// <summary>
        /// Event triggered when a tile search operation is performed.
        /// </summary>
        TILE_SEARCH_EVENT,

        /// <summary>
        /// Event triggered when tiles are sorted by a specific criterion.
        /// </summary>
        TILE_SORT_EVENT,

        /// <summary>
        /// Event triggered when a responsive layout breakpoint changes.
        /// </summary>
        BREAKPOINT_CHANGE_EVENT,

        /// <summary>
        /// Event triggered when a WebSocket connection is opened.
        /// </summary>
        WS_OPEN_EVENT,

        /// <summary>
        /// Event triggered when a WebSocket receives a message.
        /// </summary>
        WS_MESSAGE_EVENT,

        /// <summary>
        /// Event triggered when a WebSocket connection is closed.
        /// </summary>
        WS_CLOSE_EVENT,

        /// <summary>
        /// Event triggered when a WebSocket error occurs.
        /// </summary>
        WS_ERROR_EVENT,

        /// <summary>
        /// Event triggered when an item is selected.
        /// </summary>
        SELECT_ITEM_EVENT,

        /// <summary>
        /// Event triggered to notify external pagination controls about current page/total.
        UPDATE_PAGINATION_EVENT,

        /// <summary>
        /// Event triggered when a tab is selected.
        /// </summary>
        SELECTED_TAB_EVENT,

        ////////////////////////////

        /// <summary>
        /// Event triggered when the status of the MessageQueue changes
        /// </summary>
        CHANGE_STATUS_EVENT,

        /// <summary>
        /// Event triggered when UI components require a general update
        /// </summary>
        UPDATE_EVENT,

        /// <summary>
        /// Event triggered when a tab is added dynamically.
        /// </summary>
        TAB_ADDED_EVENT,

        /// <summary>
        /// Event triggered when a tab is closed dynamically.
        /// </summary>
        TAB_CLOSED_EVENT,

        /// <summary>
        /// Event triggered when a tab header is renamed.
        /// </summary>
        TAB_RENAMED_EVENT,

        /// <summary>
        /// Event triggered when the color of a tab is changed.
        /// </summary>
        TAB_RECOLORED_EVENT,

        /// <summary>
        /// Event triggered when dark mode is toggled.
        /// </summary>
        CHANGE_DARKMODE_EVENT,

        /// <summary>
        /// Event triggered when a gantt task is created.
        /// </summary>
        GANTT_TASK_CREATE_EVENT,

        /// <summary>
        /// Event triggered when a gantt task is updated.
        /// </summary>
        GANTT_TASK_UPDATE_EVENT,

        /// <summary>
        /// Event triggered when a gantt task is deleted.
        /// </summary>
        GANTT_TASK_DELETE_EVENT,

        /// <summary>
        /// Event triggered when a gantt dependency link is created.
        /// </summary>
        GANTT_LINK_CREATE_EVENT,

        /// <summary>
        /// Identifies changes to an existing Gantt dependency.
        /// </summary>
        GANTT_LINK_UPDATE_EVENT,

        /// <summary>
        /// Event triggered when a gantt dependency link is deleted.
        /// </summary>
        GANTT_LINK_DELETE_EVENT,

        /// <summary>
        /// Event triggered when a gantt task or link is selected.
        /// </summary>
        GANTT_SELECT_EVENT,

        /// <summary>
        /// Event triggered when the gantt sandbox opens.
        /// </summary>
        GANTT_SANDBOX_ENTER_EVENT,

        /// <summary>
        /// Event triggered when the gantt sandbox closes, saved or discarded.
        /// </summary>
        GANTT_SANDBOX_LEAVE_EVENT,

        /// <summary>
        /// Event triggered when a service level agreement changes its status.
        /// </summary>
        SLA_STATUS_CHANGE_EVENT,

        /// <summary>
        /// Event triggered when a service level agreement is paused, resumed or settled.
        /// </summary>
        SLA_ACTION_EVENT,

        /// <summary>
        /// Event triggered when a periodic service level agreement starts its next cycle.
        /// </summary>
        SLA_CYCLE_EVENT,

        /// <summary>
        /// Event triggered when a relation was established.
        /// </summary>
        RELATION_ADDED_EVENT,

        /// <summary>
        /// Event triggered when the state or the note of a relation changed.
        /// </summary>
        RELATION_UPDATED_EVENT,

        /// <summary>
        /// Event triggered when a relation was removed.
        /// </summary>
        RELATION_REMOVED_EVENT,

        /// <summary>
        /// Event triggered when a relation type was defined or changed.
        /// </summary>
        RELATION_TYPE_SAVED_EVENT,

        /// <summary>
        /// Event triggered when a relation type was removed.
        /// </summary>
        RELATION_TYPE_REMOVED_EVENT,

        /// <summary>
        /// Event triggered when the relation types were rearranged.
        /// </summary>
        RELATION_TYPE_REORDERED_EVENT,

        /// <summary>
        /// Event triggered when the selection or the active cell of a spreadsheet changes.
        /// </summary>
        SPREADSHEET_SELECTION_CHANGED_EVENT,
        /// <summary>
        /// Event triggered when cells of a spreadsheet changed.
        /// </summary>
        SPREADSHEET_CELL_CHANGED_EVENT,
        /// <summary>
        /// Event triggered when formulas of a spreadsheet were entered, changed or removed.
        /// </summary>
        SPREADSHEET_FORMULA_CHANGED_EVENT,
        /// <summary>
        /// Event triggered when a recalculation changed results of spreadsheet formulas.
        /// </summary>
        SPREADSHEET_CALCULATED_EVENT,
        /// <summary>
        /// Event triggered when a sheet was added to a spreadsheet.
        /// </summary>
        SPREADSHEET_SHEET_CREATED_EVENT,
        /// <summary>
        /// Event triggered when a sheet was removed from a spreadsheet.
        /// </summary>
        SPREADSHEET_SHEET_DELETED_EVENT,
        /// <summary>
        /// Event triggered when a sheet of a spreadsheet was renamed.
        /// </summary>
        SPREADSHEET_SHEET_RENAMED_EVENT,
        /// <summary>
        /// Event triggered when rows were inserted into a spreadsheet.
        /// </summary>
        SPREADSHEET_ROW_ADDED_EVENT,
        /// <summary>
        /// Event triggered when rows were deleted from a spreadsheet.
        /// </summary>
        SPREADSHEET_ROW_REMOVED_EVENT,
        /// <summary>
        /// Event triggered when columns were inserted into a spreadsheet.
        /// </summary>
        SPREADSHEET_COLUMN_ADDED_EVENT,
        /// <summary>
        /// Event triggered when columns were deleted from a spreadsheet.
        /// </summary>
        SPREADSHEET_COLUMN_REMOVED_EVENT,
        /// <summary>
        /// Event triggered when a spreadsheet undid a change.
        /// </summary>
        SPREADSHEET_UNDO_EVENT,
        /// <summary>
        /// Event triggered when a spreadsheet redid a change.
        /// </summary>
        SPREADSHEET_REDO_EVENT
    }

    /// <summary>
    /// Provides extension methods for the <see cref="Event"/> enum.
    /// </summary>
    public static class EventsExtentions
    {
        /// <summary>
        /// Returns the string representation of the event name for the specified <see cref="Event"/> type.
        /// </summary>
        /// <param name="eventType">The event type.</param>
        /// <returns>The string representation of the event name.</returns>
        public static string GetEventName(this Event eventType)
        {
            return eventType switch
            {
                Event.CHANGE_VISIBILITY_EVENT => "webexpress.webui.change.visibility",
                Event.CLICK_EVENT => "webexpress.webui.click",
                Event.DOUBLE_CLICK_EVENT => "webexpress.webui.dbclick",
                Event.CHANGE_FILTER_EVENT => "webexpress.webui.change.filter",
                Event.CHANGE_ARRANGE_EVENT => "webexpress.webui.change.arrange",
                Event.DROPDOWN_SHOW_EVENT => "webexpress.webui.dropdown.show",
                Event.DROPDOWN_HIDDEN_EVENT => "webexpress.webui.dropdown.hidden",
                Event.CHANGE_FAVORITE_EVENT => "webexpress.webui.change.favorite",
                Event.COLUMN_REORDER_EVENT => "webexpress.webui.table.column.reorder",
                Event.COLUMN_SEARCH_EVENT => "webexpress.webui.table.column.search",
                Event.ROW_REORDER_EVENT => "webexpress.webui.table.row.reorder",
                Event.TABLE_SORT_EVENT => "webexpress.webui.table.sorted",
                Event.CHANGE_VALUE_EVENT => "webexpress.webui.change.value",
                Event.MOVE_EVENT => "webexpress.webui.move",
                Event.DROP_EVENT => "webexpress.webui.drop",
                Event.DROP_CHECK_EVENT => "webexpress.webui.drop.check",
                Event.SELECTION_CHANGED_EVENT => "webexpress.webui.selection.changed",
                Event.CHANGE_PAGE_EVENT => "webexpress.webui.change.page",
                Event.COOKIE_CHANGE_EVENT => "webexpress.webui.cookie.change",
                Event.MODAL_SHOW_EVENT => "webexpress.webui.modal.show",
                Event.MODAL_HIDE_EVENT => "webexpress.webui.modal.hide",
                Event.DATA_REQUESTED_EVENT => "webexpress.webui.data.requested",
                Event.DATA_ARRIVED_EVENT => "webexpress.webui.data.arrived",
                Event.DATA_ERROR_EVENT => "webexpress.webui.data.error",
                Event.TASK_START_EVENT => "webexpress.webui.task.start",
                Event.TASK_UPDATE_EVENT => "webexpress.webui.task.update",
                Event.TASK_FINISH_EVENT => "webexpress.webui.task.finish",
                Event.SIZE_CHANGE_EVENT => "webexpress.webui.size.change",
                Event.HIDE_EVENT => "webexpress.webui.hide",
                Event.SHOW_EVENT => "webexpress.webui.show",
                Event.UPDATED_EVENT => "webexpress.webui.updated",
                Event.ADD_EVENT => "webexpress.webui.add",
                Event.REMOVE_EVENT => "webexpress.webui.remove",
                Event.START_INLINE_EDIT_EVENT => "webexpress.webui.inlineedit.start",
                Event.SAVE_INLINE_EDIT_EVENT => "webexpress.webui.inlineedit.save",
                Event.END_INLINE_EDIT_EVENT => "webexpress.webui.inlineedit.end",
                Event.FILE_SELECTED_EVENT => "webexpress.webui.file.selected",
                Event.UPLOAD_SUCCESS_EVENT => "webexpress.webui.upload.success",
                Event.UPLOAD_ERROR_EVENT => "webexpress.webui.upload.error",
                Event.UPLOAD_PROGRESS_EVENT => "webexpress.webui.upload.progress",
                Event.TILE_SEARCH_EVENT => "webexpress.webui.tile.search",
                Event.TILE_SORT_EVENT => "webexpress.webui.tile.sort",
                Event.BREAKPOINT_CHANGE_EVENT => "webexpress.webui.breakpoint.change",
                Event.WS_OPEN_EVENT => "webexpress.webui.websocket.open",
                Event.WS_MESSAGE_EVENT => "webexpress.webui.websocket.message",
                Event.WS_CLOSE_EVENT => "webexpress.webui.websocket.close",
                Event.WS_ERROR_EVENT => "webexpress.webui.websocket.error",
                Event.SELECT_ITEM_EVENT => "webexpress.webui.select.item",
                Event.UPDATE_PAGINATION_EVENT => "webexpress.webui.update.pagination",
                Event.SELECTED_TAB_EVENT => "webexpress.webui.tab.selected",
                Event.CHANGE_DARKMODE_EVENT => "webexpress.webui.change.darkmode",
                ////////
                Event.CHANGE_STATUS_EVENT => "webexpress.webapp.change.status",
                Event.UPDATE_EVENT => "webexpress.webapp.update",
                Event.TAB_ADDED_EVENT => "webexpress.webapp.tab.added",
                Event.TAB_CLOSED_EVENT => "webexpress.webapp.tab.closed",
                Event.TAB_RENAMED_EVENT => "webexpress.webapp.tab.renamed",
                Event.TAB_RECOLORED_EVENT => "webexpress.webapp.tab.recolored",
                Event.GANTT_TASK_CREATE_EVENT => "webexpress.webapp.gantt.task.create",
                Event.GANTT_TASK_UPDATE_EVENT => "webexpress.webapp.gantt.task.update",
                Event.GANTT_TASK_DELETE_EVENT => "webexpress.webapp.gantt.task.delete",
                Event.GANTT_LINK_CREATE_EVENT => "webexpress.webapp.gantt.link.create",
                Event.GANTT_LINK_UPDATE_EVENT => "webexpress.webapp.gantt.link.update",
                Event.GANTT_LINK_DELETE_EVENT => "webexpress.webapp.gantt.link.delete",
                Event.GANTT_SELECT_EVENT => "webexpress.webapp.gantt.select",
                Event.GANTT_SANDBOX_ENTER_EVENT => "webexpress.webapp.gantt.sandbox.enter",
                Event.GANTT_SANDBOX_LEAVE_EVENT => "webexpress.webapp.gantt.sandbox.leave",
                Event.SLA_STATUS_CHANGE_EVENT => "webexpress.webui.sla.status.change",
                Event.SLA_ACTION_EVENT => "webexpress.webui.sla.action",
                Event.SLA_CYCLE_EVENT => "webexpress.webui.sla.cycle",
                Event.RELATION_ADDED_EVENT => "webexpress.webapp.relation.added",
                Event.RELATION_UPDATED_EVENT => "webexpress.webapp.relation.updated",
                Event.RELATION_REMOVED_EVENT => "webexpress.webapp.relation.removed",
                Event.RELATION_TYPE_SAVED_EVENT => "webexpress.webapp.relation.type.saved",
                Event.RELATION_TYPE_REMOVED_EVENT => "webexpress.webapp.relation.type.removed",
                Event.RELATION_TYPE_REORDERED_EVENT => "webexpress.webapp.relation.type.reordered",
                Event.SPREADSHEET_SELECTION_CHANGED_EVENT => "webexpress.webui.spreadsheet.selection.changed",
                Event.SPREADSHEET_CELL_CHANGED_EVENT => "webexpress.webui.spreadsheet.cell.changed",
                Event.SPREADSHEET_FORMULA_CHANGED_EVENT => "webexpress.webui.spreadsheet.formula.changed",
                Event.SPREADSHEET_CALCULATED_EVENT => "webexpress.webui.spreadsheet.calculated",
                Event.SPREADSHEET_SHEET_CREATED_EVENT => "webexpress.webui.spreadsheet.sheet.created",
                Event.SPREADSHEET_SHEET_DELETED_EVENT => "webexpress.webui.spreadsheet.sheet.deleted",
                Event.SPREADSHEET_SHEET_RENAMED_EVENT => "webexpress.webui.spreadsheet.sheet.renamed",
                Event.SPREADSHEET_ROW_ADDED_EVENT => "webexpress.webui.spreadsheet.row.added",
                Event.SPREADSHEET_ROW_REMOVED_EVENT => "webexpress.webui.spreadsheet.row.removed",
                Event.SPREADSHEET_COLUMN_ADDED_EVENT => "webexpress.webui.spreadsheet.column.added",
                Event.SPREADSHEET_COLUMN_REMOVED_EVENT => "webexpress.webui.spreadsheet.column.removed",
                Event.SPREADSHEET_UNDO_EVENT => "webexpress.webui.spreadsheet.undo",
                Event.SPREADSHEET_REDO_EVENT => "webexpress.webui.spreadsheet.redo",
                _ => ""
            };
        }

        /// <summary>
        /// Returns the description of the event for the specified <see cref="Event"/> type.
        /// </summary>
        /// <param name="eventType">The event type.</param>
        /// <returns>The description of the event.</returns>
        public static string GetDescription(this Event eventType)
        {
            return eventType switch
            {
                Event.CHANGE_VISIBILITY_EVENT => "Event triggered when the visibility of an element changes.",
                Event.CLICK_EVENT => "Event triggered when an element is clicked.",
                Event.DOUBLE_CLICK_EVENT => "Event triggered when an element is double-clicked.",
                Event.CHANGE_FILTER_EVENT => "Event triggered when a filter changes, typically in search or filter controls.",
                Event.CHANGE_ARRANGE_EVENT => "Event triggered when the sort, grouping or hierarchy of a quickbar scope changes.",
                Event.DROPDOWN_SHOW_EVENT => "Event triggered when a dropdown menu is shown.",
                Event.DROPDOWN_HIDDEN_EVENT => "Event triggered when a dropdown menu is hidden.",
                Event.CHANGE_FAVORITE_EVENT => "Event triggered when a favorite changes.",
                Event.COLUMN_REORDER_EVENT => "Event triggered when columns are reordered in a table control.",
                Event.COLUMN_SEARCH_EVENT => "Event triggered when a search/filter is applied to a column.",
                Event.ROW_REORDER_EVENT => "Event triggered when rows are reordered in a table control.",
                Event.TABLE_SORT_EVENT => "Event triggered when a table is sorted.",
                Event.CHANGE_VALUE_EVENT => "Event triggered when the value of an input or control changes.",
                Event.MOVE_EVENT => "Event triggered when a item is moved.",
                Event.DROP_EVENT => "Event triggered when items of the drag-and-drop protocol are dropped on a target.",
                Event.DROP_CHECK_EVENT => "Event triggered while items of the drag-and-drop protocol are over a target; a listener refuses the target by preventing it.",
                Event.SELECTION_CHANGED_EVENT => "Event triggered when the chosen items of a multi-selection change.",
                Event.CHANGE_PAGE_EVENT => "Event triggered when the page changes in a pagination control.",
                Event.COOKIE_CHANGE_EVENT => "Announces an applied cookie notice or consent decision.",
                Event.MODAL_SHOW_EVENT => "Event triggered when a modal is shown.",
                Event.MODAL_HIDE_EVENT => "Event triggered when a modal is hidden.",
                Event.DATA_REQUESTED_EVENT => "Event triggered when data is requested.",
                Event.DATA_ARRIVED_EVENT => "Event triggered when data has arrived.",
                Event.DATA_ERROR_EVENT => "Event triggered when data could not be loaded or encoded.",
                Event.TASK_START_EVENT => "Event triggered when a task starts.",
                Event.TASK_UPDATE_EVENT => "Event triggered when a task is updated.",
                Event.TASK_FINISH_EVENT => "Event triggered when a task is finished.",
                Event.SIZE_CHANGE_EVENT => "Event triggered when the size changes.",
                Event.HIDE_EVENT => "Event triggered when an element is hidden.",
                Event.SHOW_EVENT => "Event triggered when an element is shown.",
                Event.UPDATED_EVENT => "Event triggered when an element is updated.",
                Event.ADD_EVENT => "Event triggered when an element is added.",
                Event.REMOVE_EVENT => "Event triggered when an element is removed.",
                Event.START_INLINE_EDIT_EVENT => "Event triggered when inline editing starts.",
                Event.SAVE_INLINE_EDIT_EVENT => "Event triggered when inline editing is saved.",
                Event.END_INLINE_EDIT_EVENT => "Event triggered when inline editing ends (regardless if saved or canceled).",
                Event.FILE_SELECTED_EVENT => "Event triggered when a file is selected.",
                Event.UPLOAD_SUCCESS_EVENT => "Event triggered when a file upload completes successfully.",
                Event.UPLOAD_ERROR_EVENT => "Event triggered when a file upload fails.",
                Event.UPLOAD_PROGRESS_EVENT => "Event triggered to indicate upload progress.",
                Event.TILE_SEARCH_EVENT => "Event triggered when a tile search operation is performed.",
                Event.TILE_SORT_EVENT => "Event triggered when tiles are sorted by a specific criterion.",
                Event.BREAKPOINT_CHANGE_EVENT => "Event triggered when a responsive layout breakpoint changes.",
                Event.WS_OPEN_EVENT => "Event triggered when a WebSocket connection is opened.",
                Event.WS_MESSAGE_EVENT => "Event triggered when a WebSocket receives a message.",
                Event.WS_CLOSE_EVENT => "Event triggered when a WebSocket connection is closed.",
                Event.WS_ERROR_EVENT => "Event triggered when a WebSocket error occurs.",
                Event.SELECT_ITEM_EVENT => "Event triggered when an item is selected.",
                Event.UPDATE_PAGINATION_EVENT => "Event triggered to notify external pagination controls about current page/total.",
                Event.SELECTED_TAB_EVENT => "Event triggered when a tab is selected.",
                Event.CHANGE_DARKMODE_EVENT => "Event triggered when dark mode is toggled.",
                ///////////////////////////////
                Event.CHANGE_STATUS_EVENT => "Event triggered when the status of the MessageQueue changes",
                Event.UPDATE_EVENT => "Event triggered when UI components require a general update",
                Event.TAB_ADDED_EVENT => "Event triggered when a tab is added dynamically.",
                Event.TAB_CLOSED_EVENT => "Event triggered when a tab is closed dynamically.",
                Event.TAB_RENAMED_EVENT => "Event triggered when a tab header is renamed.",
                Event.TAB_RECOLORED_EVENT => "Event triggered when the color of a tab is changed.",
                Event.GANTT_TASK_CREATE_EVENT => "Event triggered when a gantt task is created.",
                Event.GANTT_TASK_UPDATE_EVENT => "Event triggered when a gantt task is updated.",
                Event.GANTT_TASK_DELETE_EVENT => "Event triggered when a gantt task is deleted.",
                Event.GANTT_LINK_CREATE_EVENT => "Event triggered when a gantt dependency link is created.",
                Event.GANTT_LINK_UPDATE_EVENT => "Event triggered when a gantt dependency link is updated.",
                Event.GANTT_LINK_DELETE_EVENT => "Event triggered when a gantt dependency link is deleted.",
                Event.GANTT_SELECT_EVENT => "Event triggered when a gantt task or link is selected.",
                Event.GANTT_SANDBOX_ENTER_EVENT => "Event triggered when the gantt sandbox opens; changes stay local from now on.",
                Event.GANTT_SANDBOX_LEAVE_EVENT => "Event triggered when the gantt sandbox closes; the detail tells whether the changes were saved.",
                Event.SLA_STATUS_CHANGE_EVENT => "Event triggered when a service level agreement changes its status.",
                Event.SLA_ACTION_EVENT => "Event triggered when a service level agreement is paused, resumed or settled.",
                Event.SLA_CYCLE_EVENT => "Event triggered when a periodic service level agreement starts its next cycle.",
                Event.SPREADSHEET_SELECTION_CHANGED_EVENT => "Event triggered when the selection or the active cell of a spreadsheet changes.",
                Event.SPREADSHEET_CELL_CHANGED_EVENT => "Event triggered when cells of a spreadsheet changed.",
                Event.SPREADSHEET_FORMULA_CHANGED_EVENT => "Event triggered when formulas of a spreadsheet were entered, changed or removed.",
                Event.SPREADSHEET_CALCULATED_EVENT => "Event triggered when a recalculation changed results of spreadsheet formulas.",
                Event.SPREADSHEET_SHEET_CREATED_EVENT => "Event triggered when a sheet was added to a spreadsheet.",
                Event.SPREADSHEET_SHEET_DELETED_EVENT => "Event triggered when a sheet was removed from a spreadsheet.",
                Event.SPREADSHEET_SHEET_RENAMED_EVENT => "Event triggered when a sheet of a spreadsheet was renamed.",
                Event.SPREADSHEET_ROW_ADDED_EVENT => "Event triggered when rows were inserted into a spreadsheet.",
                Event.SPREADSHEET_ROW_REMOVED_EVENT => "Event triggered when rows were deleted from a spreadsheet.",
                Event.SPREADSHEET_COLUMN_ADDED_EVENT => "Event triggered when columns were inserted into a spreadsheet.",
                Event.SPREADSHEET_COLUMN_REMOVED_EVENT => "Event triggered when columns were deleted from a spreadsheet.",
                Event.SPREADSHEET_UNDO_EVENT => "Event triggered when a spreadsheet undid a change.",
                Event.SPREADSHEET_REDO_EVENT => "Event triggered when a spreadsheet redid a change.",
                _ => ""
            };
        }
    }
}
