using System;
using WebExpress.WebIndex;

namespace WebExpress.Tutorial.WebUI.Model
{
    /// <summary>
    /// Represents a scrum backlog item in the Monkey Island sample.
    /// </summary>
    public class ScrumItem : IIndexItem
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the item type.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the icon css class.
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Gets or sets the external key.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the priority label.
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the story points, or <see langword="null"/> when the item
        /// carries no estimate at all (its type is not estimated). <c>null</c> is
        /// not <c>0</c>: zero is an estimate, null is none, and a sprint or backlog
        /// section none of whose items carries an estimate counts its items instead.
        /// </summary>
        public int? Points { get; set; }

        /// <summary>
        /// Gets or sets the sprint identifier.
        /// </summary>
        public Guid? SprintId { get; set; }

        /// <summary>
        /// Gets or sets the workflow status.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the rank within sprint/backlog.
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// Gets or sets the id of the person the item is assigned to (a Monkey
        /// Island character id), or <see langword="null"/> when unassigned.
        /// </summary>
        public string AssigneeId { get; set; }
    }
}
