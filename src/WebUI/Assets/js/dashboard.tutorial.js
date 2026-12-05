/**
 * Registers the crew widget of the dashboard tutorial in the dashboard registry. It is
 * queryable: the board hands it the query of the search box and the quickbar it is bound to,
 * and draws it again whenever the term or the selected chips change.
 */
webexpress.webui.DashboardWidgets.register("tutorial_crew", {
    title: webexpress.webui.I18N.translate("webexpress.tutorial.webui:widget.crew.title"),
    icon: "user",
    queryable: true,

    /**
     * Renders the members of the crew that match the board's query.
     * @param {HTMLElement} container - The container element to render into.
     * @param {object} data - The widget data.
     * @param {object} query - The query of the board: search, searchType, filters and revision.
     */
    render: function (container, data, query) {
        const t = (key) => webexpress.webui.I18N.translate("webexpress.tutorial.webui:" + key);

        // the crew, with the chips of the quickbar each member matches
        const crew = [
            { name: "Guybrush Threepwood", role: t("widget.crew.role.guybrush"), tags: ["crew-pirate"] },
            { name: "Elaine Marley", role: t("widget.crew.role.elaine"), tags: [] },
            { name: "LeChuck", role: t("widget.crew.role.lechuck"), tags: ["crew-pirate", "crew-ghost"] },
            { name: "Murray", role: t("widget.crew.role.murray"), tags: ["crew-ghost"] },
            { name: "Stan", role: t("widget.crew.role.stan"), tags: [] }
        ];

        // a plain term narrows by name and role, every selected chip must match
        const term = (query?.search || "").trim().toLowerCase();
        const chips = query?.filters || [];
        const members = crew.filter((member) =>
            (!term || member.name.toLowerCase().includes(term) || member.role.toLowerCase().includes(term))
            && chips.every((chip) => member.tags.includes(chip)));

        // the caption counts the members shown and the queries the widget was drawn for
        const caption = document.createElement("p");
        caption.className = "text-muted small mb-2";
        caption.textContent = t("widget.crew.caption")
            .replace("{shown}", () => members.length)
            .replace("{total}", () => crew.length)
            .replace("{revision}", () => query?.revision ?? 0);

        const list = document.createElement("ul");
        list.className = "list-unstyled mb-0";

        for (const member of members) {
            const item = document.createElement("li");
            item.textContent = member.name + " – " + member.role;
            list.appendChild(item);
        }

        container.appendChild(caption);
        container.appendChild(list);
    }
});
