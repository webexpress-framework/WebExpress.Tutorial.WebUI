using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.WebUI.WebControl;
using WebExpress.WebUI.WebIcon;

namespace WebExpress.Tutorial.WebUI.Model
{
    /// <summary>
    /// Provides a static view model containing sample table data for demonstration or testing purposes.
    /// </summary>
    public static class ViewModel
    {
        /// <summary>
        /// Gets a collection of sample table data.
        /// </summary>
        public static List<Character> MonkeyIslandCharacters { get; } = [.. GetMonkeyIslandCharacters()];

        /// <summary>
        /// Gets the list of inventories available in Monkey Island.
        /// </summary>
        public static List<Inventory> MonkeyIslandInventories { get; } = [.. GetMonkeyIslandInventories()];

        /// <summary>
        /// Gets the list of predefined locations in Monkey Island.
        /// </summary>
        public static List<Location> MonkeyIslandLocations { get; } = [.. GetMonkeyIslandLocations()];

        /// <summary>
        /// Gets a list of Monkey Island games.
        /// </summary>
        public static List<Game> MonkeyIslandGames { get; } = [.. GetMonkeyIslandGames()];

        /// <summary>
        /// Gets the documents of the Monkey Island archive, used by the file view sample.
        /// The list is mutable so the sample can show an edited description and an
        /// uploaded file coming back from the server.
        /// </summary>
        public static List<Document> MonkeyIslandDocuments { get; } = [.. GetMonkeyIslandDocuments()];

        /// <summary>
        /// Gets a read-only list of quick filter games related to the 
        /// Monkey Island series.
        /// </summary>
        public static List<QuickfilterGame> MonkeyIslandQuickfilterGames { get; } = [.. GetMonkeyIslandQuickfilterGames()];

        /// <summary>
        /// Gets the list of curses associated with Monkey Island.
        /// </summary>
        public static List<Curse> MonkeyIslandCurses { get; } = [.. GetMonkeyIslandCurses()];

        /// <summary>
        /// Gets the list of groups associated with Monkey Island.
        /// </summary>
        public static List<Group> MonkeyIslandGroups { get; } = [.. GetMonkeyIslandGroups()];

        /// <summary>
        /// Gets the list of sprints used by the Monkey Island Scrum sample.
        /// </summary>
        public static List<Sprint> MonkeyIslandSprints { get; } = [.. GetMonkeyIslandSprints()];

        /// <summary>
        /// Gets the list of scrum items used by the Monkey Island Scrum sample.
        /// </summary>
        public static List<ScrumItem> MonkeyIslandScrumItems { get; } = [.. GetMonkeyIslandScrumItems()];

        /// <summary>
        /// Retrieves a collection of Monkey Island Scrum sprints.
        /// </summary>
        /// <returns>A collection containing all configured sprints.</returns>
        private static IEnumerable<Sprint> GetMonkeyIslandSprints()
        {
            yield return new Sprint
            {
                Id = Guid.Parse("50C7A06E-0784-4A87-BFA0-70615F2F8F22"),
                Name = "Sprint Mêlée 1",
                Goal = "Recruit the crew and prepare the voyage to Monkey Island.",
                Status = "active",
                Start = "2026-05-01",
                End = "2026-05-14",
                Capacity = 34
            };

            yield return new Sprint
            {
                Id = Guid.Parse("DFF6A89E-E5A0-4787-8C95-1122031A96DA"),
                Name = "Sprint Monkey 2",
                Goal = "Reach Monkey Island and uncover the secret route through the jungle.",
                Status = "planned",
                Start = "2026-05-15",
                End = "2026-05-28",
                Capacity = 28
            };

            yield return new Sprint
            {
                Id = Guid.Parse("4C6C7AEA-2AF3-4312-BB20-422D5E6F5291"),
                Name = "Sprint LeChuck 3",
                Goal = "Storm LeChuck's fortress and rescue Elaine.",
                Status = "planned",
                Start = "2026-05-29",
                End = "2026-06-11",
                Capacity = 30
            };
        }

        /// <summary>
        /// Retrieves a collection of Monkey Island Scrum items.
        /// </summary>
        /// <returns>A collection containing all configured scrum items.</returns>
        private static IEnumerable<ScrumItem> GetMonkeyIslandScrumItems()
        {
            yield return new ScrumItem
            {
                Id = Guid.Parse("C0D4900D-95D1-4656-A308-9172E5AB5D24"),
                Type = "story",
                Icon = "wx-icon-light wx-icon-light-scroll",
                Key = "MI-101",
                Title = "Convince Carla to join the crew.",
                Priority = "P1",
                Points = 8,
                SprintId = Guid.Parse("50C7A06E-0784-4A87-BFA0-70615F2F8F22"),
                Status = "todo",
                Rank = 1,
                AssigneeId = "guybrush"
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("5071E546-C6B6-4666-A575-95D1B7395BEA"),
                Type = "task",
                Icon = "wx-icon-light wx-icon-light-check",
                Key = "MI-102",
                Title = "Free Otis from the Mêlée jail.",
                Priority = "P1",
                Points = 5,
                SprintId = Guid.Parse("50C7A06E-0784-4A87-BFA0-70615F2F8F22"),
                Status = "done",
                Rank = 2
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("E1B79040-5FE0-4ECF-8FEE-BE5C84D047F8"),
                Type = "story",
                Icon = "wx-icon-light wx-icon-light-scroll",
                Key = "MI-103",
                Title = "Win the sword master trial against Carla.",
                Priority = "P2",
                Points = 13,
                SprintId = Guid.Parse("50C7A06E-0784-4A87-BFA0-70615F2F8F22"),
                Status = "todo",
                Rank = 3,
                AssigneeId = "elaine"
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("E1D1129B-3A81-4A49-BF84-2D8D73AAFB8C"),
                Type = "bug",
                Icon = "wx-icon-light wx-icon-light-spider",
                Key = "MI-104",
                Title = "Fix the leaking ghost ship map parchment.",
                Priority = "P2",
                Points = 3,
                SprintId = null,
                Status = "backlog",
                Rank = 1
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("72C8BB6B-5C10-4868-A9D7-E5A39FDF3794"),
                Type = "spike",
                Icon = "wx-icon-light wx-icon-light-bolt",
                Key = "MI-105",
                Title = "Research the fastest route through Monkey Island jungle.",
                Priority = "P3",
                Points = 5,
                SprintId = Guid.Parse("DFF6A89E-E5A0-4787-8C95-1122031A96DA"),
                Status = "todo",
                Rank = 1
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("3452B750-C36D-49C4-98BE-0EABFF38014B"),
                Type = "story",
                Icon = "wx-icon-light wx-icon-light-scroll",
                Key = "MI-106",
                Title = "Collect the voodoo root needed to defeat LeChuck.",
                Priority = "P1",
                Points = 8,
                SprintId = null,
                Status = "backlog",
                Rank = 2,
                AssigneeId = "stan"
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("5842CF55-D08C-465F-824F-62050F7D5849"),
                Type = "task",
                Icon = "wx-icon-light wx-icon-light-check",
                Key = "MI-107",
                Title = "Repair the Sea Monkey before departure.",
                Priority = "P2",
                Points = 5,
                SprintId = null,
                Status = "backlog",
                Rank = 3
            };

            // chores carry no estimate (Points stays null): "Sprint LeChuck 3" holds
            // chores only and counts its items, the product backlog mixes them with
            // estimated stories and sums the points of those that have one
            yield return new ScrumItem
            {
                Id = Guid.Parse("9B3E1F52-6C1D-4E0A-8F37-2D5A7C4E1B08"),
                Type = "chore",
                Icon = "wx-icon-light wx-icon-light-beer-mug",
                Key = "MI-108",
                Title = "Stock the Sea Monkey with grog.",
                Priority = "P3",
                Points = null,
                SprintId = Guid.Parse("4C6C7AEA-2AF3-4312-BB20-422D5E6F5291"),
                Status = "todo",
                Rank = 1
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("1F6A2C83-0B9E-4D57-A214-6E8C3B7D5F90"),
                Type = "chore",
                Icon = "wx-icon-light wx-icon-light-paintbrush",
                Key = "MI-109",
                Title = "Paint a skull on the main sail.",
                Priority = "P3",
                Points = null,
                SprintId = Guid.Parse("4C6C7AEA-2AF3-4312-BB20-422D5E6F5291"),
                Status = "todo",
                Rank = 2
            };

            yield return new ScrumItem
            {
                Id = Guid.Parse("C47D8E19-3A2B-4F65-9E01-7B4C2D8A6E35"),
                Type = "chore",
                Icon = "wx-icon-light wx-icon-light-broom",
                Key = "MI-110",
                Title = "Sweep the deck of the Sea Monkey.",
                Priority = "P3",
                Points = null,
                SprintId = null,
                Status = "backlog",
                Rank = 4
            };
        }

        /// <summary>
        /// Retrieves a collection of characters from the Monkey Island universe.
        /// </summary>
        /// <returns>An enumerable of objects, each representing a notable character from the Monkey Island series.</returns>
        private static IEnumerable<Character> GetMonkeyIslandCharacters()
        {
            yield return new Character
            {
                Id = Guid.Parse("72030107-08B7-42F2-BD0A-7A1984DC385B"),
                Name = "Guybrush Threepwood",
                Description = "A determined yet clumsy wannabe pirate with sharp wit.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "Monkey Island 2: LeChuck’s Revenge" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island" ||
                        x.Name == "Tales of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    ),
                Groups = GetMonkeyIslandGroups().Where(g => g.Name == "Crew of the Sea Monkey")
            };

            yield return new Character
            {
                Id = Guid.Parse("ACA83ECD-7216-42F6-8D7B-08B4FF4A7F43"),
                Name = "LeChuck",
                Description = "A vengeful ghost/zombie/demon pirate obsessed with Elaine Marley.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "Monkey Island 2: LeChuck’s Revenge" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island" ||
                        x.Name == "Tales of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("A15466E0-E5ED-4A26-8356-14EBC7AFE02E"),
                Name = "Elaine Marley",
                Description = "The intelligent and fearless governor of Mêlée Island.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "Monkey Island 2: LeChuck’s Revenge" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island" ||
                        x.Name == "Tales of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("8FB14018-7702-420E-B71C-7D9EAABA18DF"),
                Name = "Murray",
                Description = "A talking skull with sinister world domination ambitions.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island" ||
                        x.Name == "Tales of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("42540604-8384-4C08-B743-95D10C3730CD"),
                Name = "Stan S. Stanman",
                Description = "An over-the-top salesman who can sell anything, even used coffins.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "Monkey Island 2: LeChuck’s Revenge" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island" ||
                        x.Name == "Tales of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("F239022E-14B6-43CB-AD45-72E85B922849"),
                Name = "Herman Toothrot",
                Description = "An eccentric castaway who was stranded on Monkey Island for years.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "Monkey Island 2: LeChuck’s Revenge" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("E06E0CF0-F854-4993-A8F1-4ECFC3D25115"),
                Name = "Carla",
                Description = "A highly skilled swordmaster with an intimidating presence.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("84DE0F83-4C23-4206-AD17-744823BA3F6B"),
                Name = "Wally",
                Description = "A timid cartographer who often gets caught up in adventures.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("4CED9F99-6153-4177-B2E1-F8C17192DAE5"),
                Name = "Captain Madison",
                Description = "A cunning member of the pirate council in Mêlée Island.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("032DF5FB-8DFD-4C82-B1EF-6CD2BBE61610"),
                Name = "Otis",
                Description = "A jail inmate with a weakness for mint candies.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                .Where
                (
                    x =>
                    x.Name == "The Secret of Monkey Island" ||
                    x.Name == "Return to Monkey Island"
                )
            };

            yield return new Character
            {
                Id = Guid.Parse("21B39A1E-6369-4C91-8E90-052C856027D8"),
                Name = "Fester Shinetop",
                Description = "A corrupt sheriff of Mêlée Island secretly working with LeChuck.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("B5A1C852-E503-4658-B00A-130464D24A04"),
                Name = "The Voodoo Lady",
                Description = "A mysterious woman with vast knowledge of magic and prophecies.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "Monkey Island 2: LeChuck’s Revenge" ||
                        x.Name == "The Curse of Monkey Island" ||
                        x.Name == "Escape from Monkey Island" ||
                        x.Name == "Tales of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("DDB25077-4DE0-4687-AD89-4DD8974F20A5"),
                Name = "Meathook",
                Description = "A fearsome pirate with hooks instead of hands.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island" ||
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("D18784CB-E8E4-4C62-A2C9-39FDA7BABAB4"),
                Name = "Bob the Ghost Pirate",
                Description = "LeChuck’s loyal ghostly henchman.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("70C1999C-D29A-486B-BEB2-AE04BAF57883"),
                Name = "Kate Capsize",
                Description = "A sharp businesswoman and boat captain.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("7D8D604B-103E-4E74-8EF4-4706968864B7"),
                Name = "Griswold Goodsoup",
                Description = "A hotel owner with a dark family history.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("E6712AD6-CD85-438D-BC24-CF0C84B9CB87"),
                Name = "Baron Saturday",
                Description = "A mysterious character with voodoo-like abilities.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("1D74B4C5-BB00-4BB9-831A-22692E1101B1"),
                Name = "Cutthroat Bill",
                Description = "A tough and silent pirate with a menacing presence.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("6027DA44-6FF4-4DE8-93CD-53D3E6D4F32F"),
                Name = "Haggis McMutton",
                Description = "A burly Scottish pirate who prefers caber tossing over sword fights.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("4486F4CB-1368-4BF5-B943-E366376938A0"),
                Name = "Edward Van Helgen",
                Description = "A charismatic pirate who enjoys dueling and playing the banjo.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Id = Guid.Parse("24E9387C-6CF6-4EB7-B00A-07122081A378"),
                Name = "Charles L. Charles",
                Description = "LeChuck's alter ego as he runs for Governor.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Ignatius Cheese",
                Description = "An eccentric chess player and owner of the pirate museum.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Marco De Pollo",
                Description = "A skilled acrobat and champion of the Ultimate Insult contest.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "King André",
                Description = "A ruthless smuggler who sells valuable loot, including a diamond.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Kenny Falmouth",
                Description = "A young aspiring pirate who sells lemonade for a living.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };

            yield return new Character
            {
                Name = "Mad Marty",
                Description = "The energetic laundry operator who keeps the goods spinning.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };

            yield return new Character
            {
                Name = "Peepwind",
                Description = "A shipwright who specializes in customizing pirate ships.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Deadeye Dave",
                Description = "A blind jeweler who has an uncanny ability to appraise valuables.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Madame Xima",
                Description = "A fortune teller who speaks in riddles and cryptic messages.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "The Pirates of Low Moral Fiber",
                Description = "A trio of dubious pirates with questionable integrity and drinking habits.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "The Cook from Scabb Island",
                Description = "An angry tavern cook who despises Guybrush and protects his stew fiercely.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };

            yield return new Character
            {
                Name = "Hellbeard",
                Description = "A ghostly pirate captain with a sinister reputation.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Lila",
                Description = "A mischievous thief known for stealing valuable artifacts.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Deep Gut",
                Description = "A mysterious informant who helps Guybrush uncover secrets.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Tales of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Trenchant Caprice",
                Description = "A sharp-tongued pirate known for witty insults and dueling skills.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Gregory Percival",
                Description = "An eccentric historian who collects tales of legendary pirates.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Tales of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Captain Blondebeard",
                Description = "An eccentric chicken-loving pirate chef.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Lemonhead",
                Description = "A cannibal from Monkey Island with a refined sense of etiquette.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Franky",
                Description = "A ghost pirate under LeChuck’s command.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Secret of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Mr. Fossey",
                Description = "A creepy hotel manager obsessed with his establishment’s prestige.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Horatio Torquemada Marley",
                Description = "Elaine’s ancestor, a famous explorer and treasure hunter.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Brittany",
                Description = "A fierce pirate with ambitions of ruling the seas.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Slappy Cromwell",
                Description = "A playwright known for his terrible scripts.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Little LeChuck",
                Description = "A mischievous young version of LeChuck haunting Guybrush.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Tales of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Hank Plank",
                Description = "A cursed sailor doomed to sink every ship he boards.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "The Curse of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Miss Rivers",
                Description = "An outspoken bartender with extensive pirate knowledge.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Granny Weatherwax",
                Description = "A fortune teller with a knack for vague predictions.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Horrible Hector",
                Description = "A pirate who specializes in intimidation.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };

            yield return new Character
            {
                Name = "Wicked Wanda",
                Description = "A notorious pirate feared across the Caribbean.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Return to Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Captain Dread",
                Description = "A laid-back Jamaican pirate with a love for reggae.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };

            yield return new Character
            {
                Name = "Largo LaGrande",
                Description = "LeChuck’s thuggish enforcer with a mean streak.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };

            yield return new Character
            {
                Name = "Father Ignacio",
                Description = "A priest turned pirate with questionable morals.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Tales of Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Mad Monty",
                Description = "A pirate entertainer known for dangerous stunts.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Escape from Monkey Island"
                    )
            };

            yield return new Character
            {
                Name = "Rapp Scallion",
                Description = "A ghost pirate who once ran the best weenie hut in town.",
                Icon = new ImageIconWebExpress(Application.ApplicationContext),
                AppearsIn = GetMonkeyIslandGames()
                    .Where
                    (
                        x =>
                        x.Name == "Monkey Island 2: LeChuck’s Revenge"
                    )
            };
        }

        /// <summary>
        /// Retrieves a collection of inventory items.
        /// </summary>
        /// <returns>An collection containing the inventory items.</returns>
        private static IEnumerable<Inventory> GetMonkeyIslandInventories()
        {
            // preferences / key items
            yield return new Inventory
            {
                Text = "Sword",
                Description = "A cutlass used for insult swordfighting and training with the Sword Master."
            };
            yield return new Inventory
            {
                Text = "Shovel",
                Description = "A sturdy shovel used to dig up treasure at the X-marked spot."
            };
            yield return new Inventory
            {
                Text = "Treasure Map (PTA Minutes)",
                Description = "Looks like PTA minutes, but actually leads to buried treasure on Melee Island."
            };
            yield return new Inventory
            {
                Text = "Spyglass",
                Description = "A handy spyglass for distant viewing; favored by lookouts and nosy pirates."
            };

            // primary / main quest items
            yield return new Inventory
            {
                Text = "Rubber Chicken with a Pulley in the Middle",
                Description = "A rubber chicken fitted with a pulley, perfect for crossing improvised zip-lines."
            };
            yield return new Inventory
            {
                Text = "Head of the Navigator",
                Description = "A disembodied head that points the way through the ghost ship's catacombs."
            };
            yield return new Inventory
            {
                Text = "Navigator's Necklace",
                Description = "A mystical necklace that allows mingling with the ghostly realm aboard LeChuck's ship."
            };
            yield return new Inventory
            {
                Text = "Idol of Many Hands",
                Description = "A precious idol stolen from the Governor's mansion during a daring heist."
            };
            yield return new Inventory
            {
                Text = "Cooking Pot",
                Description = "A robust pot that doubles as protective headgear in questionable circus stunts."
            };
            yield return new Inventory
            {
                Text = "Gunpowder",
                Description = "Explosive powder used for making things go boom at the most inappropriate times."
            };
            yield return new Inventory
            {
                Text = "Rope",
                Description = "A length of rope that conveniently serves as a fuse and climbing aid."
            };
            yield return new Inventory
            {
                Text = "Root Beer",
                Description = "A fizzy beverage with voodoo properties effective against ghost pirates."
            };
            yield return new Inventory
            {
                Text = "Monkey Head Key",
                Description = "A peculiar key used to unlock the giant monkey head on Monkey Island."
            };
            yield return new Inventory
            {
                Text = "Directions to Monkey Island",
                Description = "Vital directions concocted via a questionable recipe to reach Monkey Island."
            };

            // secondary / optional or situational items
            yield return new Inventory
            {
                Text = "Fish",
                Description = "A slippery fish; surprisingly useful for bribes, trolls, and culinary experiments."
            };
            yield return new Inventory
            {
                Text = "Hunk of Meat",
                Description = "A chunk of meat from the SCUMM Bar kitchen; perfect for distracting vicious dogs."
            };
            yield return new Inventory
            {
                Text = "Yellow Petals",
                Description = "Alchemically potent petals used to spice meat with... unforeseen side effects."
            };
            yield return new Inventory
            {
                Text = "Red Herring",
                Description = "A cheeky nautical snack and a blatant adventure-game tradition."
            };
            yield return new Inventory
            {
                Text = "Mug",
                Description = "A sturdy mug that, when filled with grog, tends to corrode in concerning ways."
            };
            yield return new Inventory
            {
                Text = "Mug o' Grog",
                Description = "Highly corrosive grog that eats through locks and tableware alike."
            };
            yield return new Inventory
            {
                Text = "\"I beat the Sword Master\" T-Shirt",
                Description = "A brag-worthy souvenir commemorating a victory over the Sword Master of Melee Island."
            };
            yield return new Inventory
            {
                Text = "Pieces of Eight",
                Description = "Shiny pirate currency used for shopping, bribery, and impulsive purchases."
            };
            yield return new Inventory
            {
                Text = "Breath Mints",
                Description = "Minty-fresh confidence boosters; surprisingly useful in social piracy."
            };
            yield return new Inventory
            {
                Text = "Bananas",
                Description = "A bunch of bananas favored by certain simian companions."
            };
            yield return new Inventory
            {
                Text = "Note",
                Description = "A handwritten note of dubious importance; pirates love leaving messages."
            };
        }

        /// <summary>
        /// Retrieves a collection of locations.
        /// </summary>
        /// <returns>An collection containing the locations.</returns>
        private static IEnumerable<Location> GetMonkeyIslandLocations()
        {
            // locations from "The Secret of Monkey Island"
            // melee island
            yield return new Location
            {
                Id = Guid.Parse("28DF7324-0DDE-40B3-B6E4-0CDD107D324A"),
                Text = "Lookout Point",
                Description = "Clifftop vantage point where the Lookout keeps watch over Mêlée Island.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Id = Guid.Parse("64D99FDF-9828-40EB-92CA-D55DDA6BD9F4"),
                Text = "Mêlée Island Village",
                Description = "Central village street with shops and notable buildings.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Scumm Bar",
                Description = "Notorious pirate tavern by the docks.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Docks",
                Description = "Harbor area where ships moor and the Scumm Bar is located.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Jail",
                Description = "Small prison that houses characters like Otis.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "General Store",
                Description = "Village shop run by the shopkeeper.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Church",
                Description = "Chapel used for certain story events.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Alley",
                Description = "Narrow back alley with hidden goings-on.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Governor's Mansion",
                Description = "Residence of Governor Elaine Marley, guarded by piranha poodles.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Circus of the Fettuccini Brothers",
                Description = "Traveling circus for daring stunts and a few bruises.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Forest",
                Description = "Maze-like woods that hide several paths and clearings.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Fork in the Forest",
                Description = "Signposted fork that helps (or hinders) orientation.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Sword Master's House",
                Description = "Secluded home of the Sword Master, reachable through the forest.",
                Island = "Mêlée Island"
            };
            yield return new Location
            {
                Text = "Stan's Previously Owned Vessels",
                Description = "Shipyard where Stan sells second-hand ships with flair.",
                Island = "Mêlée Island"
            };

            // monkey island (key locations)
            yield return new Location
            {
                Text = "Landing Beach",
                Description = "Sandy shore where the Sea Monkey reaches Monkey Island.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Jungle",
                Description = "Dense jungle covering most of the island.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Herman Toothrot's Camp",
                Description = "Makeshift camp of castaway Herman Toothrot.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Banana Grove",
                Description = "Spot to acquire bananas for a helpful primate.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Lagoon",
                Description = "Quiet inland waterbody used in puzzle-solving.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Cannibal Village",
                Description = "Huts of the vegetarian cannibals with unique interior design.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Giant Stone Monkey Head",
                Description = "Ancient statue hiding an entrance to catacombs.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Volcano Rim",
                Description = "Fiery heart of the island visible near the catacombs.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Sea Monkey Wreck",
                Description = "The Sea Monkey in less-than-seaworthy condition on the shore.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "Catacombs",
                Description = "Underground passages leading to LeChuck's ghost ship.",
                Island = "Monkey Island"
            };
            yield return new Location
            {
                Text = "LeChuck's Ghost Ship",
                Description = "The dread pirate's vessel anchored in hidden waters.",
                Island = "Monkey Island"
            };
        }

        /// <summary>
        /// Retrieves the documents of the Monkey Island archive.
        /// </summary>
        /// <returns>A collection containing the documents.</returns>
        private static IEnumerable<Document> GetMonkeyIslandDocuments()
        {
            yield return new Document
            {
                Id = Guid.Parse("2B1D8CE9-3B67-4D0F-8E0F-2E4F2A6C4C51"),
                Name = "TreasureMap.pdf",
                Size = 2172,
                Date = new DateTime(2026, 3, 14),
                Description = "The map to the treasure of Mêlée Island"
            };

            yield return new Document
            {
                Id = Guid.Parse("5F1F0C2A-0B4A-4A20-9E86-2E3B37B4D0A2"),
                Name = "GrogRecipe.txt",
                Size = 512,
                Date = new DateTime(2026, 4, 2),
                Description = "Kerosene, propylene glycol, artificial sweeteners"
            };

            yield return new Document
            {
                Id = Guid.Parse("9E1B6D75-4F9E-4E1A-9A5C-7C4E7F2A9D3B"),
                Name = "CrewPhoto.jpg",
                Size = 524288,
                Date = new DateTime(2026, 5, 21),
                Description = "The crew of the Sea Monkey"
            };

            yield return new Document
            {
                Id = Guid.Parse("A7D4C0F1-2C5E-4C3D-8B21-1F6A9C0E5D74"),
                Name = "InsultCatalogue.xlsx",
                Size = 34816,
                Date = new DateTime(2026, 6, 8),
                Description = null
            };

            // an earlier version of the map, so the sample shows the folded entry
            // a file that was uploaded more than once produces
            yield return new Document
            {
                Id = Guid.Parse("C0A5E7B3-8D14-4F6B-93A2-6B0D5E1C8F47"),
                Name = "TreasureMap.pdf",
                Version = 2,
                Size = 2410,
                Date = new DateTime(2026, 7, 30),
                Description = "The map to the treasure of Mêlée Island, with the swamp corrected"
            };
        }

        /// <summary>
        /// Retrieves a collection of Monkey Island games.
        /// </summary>
        /// <returns>A collection containing the games.</returns>
        private static IEnumerable<Game> GetMonkeyIslandGames()
        {
            yield return new Game
            {
                Id = Guid.Parse("BB096510-1E5A-4D8D-AFE5-C42CCA06220C"),
                Name = "The Secret of Monkey Island",
                ReleaseYear = 1990,
                Description = "Guybrush Threepwood begins his pirate journey on Mêlée Island and faces the ghost pirate LeChuck.",
                IsRemake = false
            };

            yield return new Game
            {
                Id = Guid.Parse("70382EC8-CC2D-4EE5-8D13-00A04656D6DF"),
                Name = "Monkey Island 2: LeChuck’s Revenge",
                ReleaseYear = 1991,
                Description = "Guybrush searches for the legendary treasure Big Whoop while LeChuck returns as a zombie.",
                IsRemake = false
            };

            yield return new Game
            {
                Id = Guid.Parse("EAE4958B-545A-4BF6-B5E2-314D29041EB0"),
                Name = "The Curse of Monkey Island",
                ReleaseYear = 1997,
                Description = "Guybrush must lift a curse from Elaine and defeat LeChuck once again, now in skeletal form.",
                IsRemake = false
            };

            yield return new Game
            {
                Id = Guid.Parse("F858AEDD-23E9-4530-A98C-6CBA54688505"),
                Name = "Escape from Monkey Island",
                ReleaseYear = 2000,
                Description = "Guybrush battles corporate villain Ozzie Mandrill to save the pirate way of life.",
                IsRemake = false
            };

            yield return new Game
            {
                Id = Guid.Parse("7A700FA5-B12D-4F0B-9B35-5F87226F6591"),
                Name = "Tales of Monkey Island",
                ReleaseYear = 2009,
                Description = "Episodic adventure where Guybrush accidentally unleashes a voodoo plague and must stop it.",
                IsRemake = false
            };

            yield return new Game
            {
                Id = Guid.Parse("6C06AC88-A774-4D68-9A70-4BBF30B97351"),
                Name = "Return to Monkey Island",
                ReleaseYear = 2022,
                Description = "Guybrush finally uncovers the true secret of Monkey Island in a modern, stylized adventure.",
                IsRemake = false
            };

            yield return new Game
            {
                Id = Guid.Parse("6D5E3C72-3C98-47DF-B36A-B5400670185F"),
                Name = "The Secret of Monkey Island: Special Edition",
                ReleaseYear = 2009,
                Description = "Remake of the original with updated graphics, voice acting, and music.",
                IsRemake = true
            };

            yield return new Game
            {
                Id = Guid.Parse("6BF821CC-B89C-43AC-9ACD-9AC98B7DE2DC"),
                Name = "Monkey Island 2: LeChuck’s Revenge – Special Edition",
                ReleaseYear = 2010,
                Description = "Remake of the second game with enhanced visuals and audio, plus commentary.",
                IsRemake = true
            };
        }

        /// <summary>
        /// Returns all available quickfilters for Monkey Island games.
        /// </summary>
        /// <returns>
        /// A collection of quickfilters for categorizing Monkey Island games.
        /// </returns>
        private static IEnumerable<QuickfilterGame> GetMonkeyIslandQuickfilterGames()
        {
            yield return new QuickfilterGame
            {
                Id = Guid.Parse("3E51F156-69D7-41B2-A5D3-EDE5ED0825E9"),
                Name = "Classics",
                Icon = new IconClockRotateLeft(),
                Predicate = g => g.ReleaseYear < 2000
            };

            yield return new QuickfilterGame
            {
                Id = Guid.Parse("7AB3DD46-A6A1-419B-AE1E-5C499F6A1203"),
                Name = "Modern",
                Icon = new IconWandMagicSparkles(),
                Predicate = g => g.ReleaseYear >= 2000
            };

            yield return new QuickfilterGame
            {
                Id = Guid.Parse("F82A8737-5115-4455-A237-38EE5D0DCC46"),
                Name = "Remakes",
                Icon = new IconArrowsRotate(),
                Predicate = g => g.IsRemake
            };

            yield return new QuickfilterGame
            {
                Id = Guid.Parse("E9B45CDB-C05B-4B8B-AF48-0DC68503CC42"),
                Name = "Originals",
                Icon = new IconCompactDisc(),
                Predicate = g => !g.IsRemake
            };

            yield return new QuickfilterGame
            {
                Id = Guid.Parse("CB37B02F-3D21-42E5-B467-A83AB5F4820B"),
                Name = "Latest",
                Icon = new IconStar(),
                // the colored chip makes the freshest filter stand out in the bar
                Color = new PropertyColorButton(TypeColorButton.Warning),
                Predicate = g => g.ReleaseYear >= 2020
            };
        }

        /// <summary>
        /// Retrieves a complete collection of curses from the Monkey Island universe.
        /// </summary>
        /// <returns>A collection containing all known curses.</returns>
        private static IEnumerable<Curse> GetMonkeyIslandCurses()
        {
            yield return new Curse
            {
                Name = "LeChuck's Ghost Curse",
                Description = "LeChuck returns from the dead as a ghost pirate, haunting Mêlée Island and seeking revenge.",
                Origin = "Voodoo resurrection",
                Effect = "Immortality and spectral terror",
                Cure = "Root beer exorcism",
                AppearsIn = "The Secret of Monkey Island"
            };

            yield return new Curse
            {
                Name = "Zombie LeChuck Curse",
                Description = "LeChuck is revived as a zombie, spreading decay and fear across the Caribbean.",
                Origin = "Dark voodoo ritual",
                Effect = "Undead persistence and decomposition",
                Cure = "Voodoo doll destruction",
                AppearsIn = "Monkey Island 2: LeChuck’s Revenge"
            };

            yield return new Curse
            {
                Name = "Elaine's Statue Curse",
                Description = "Elaine is turned into a gold statue by a cursed engagement ring Guybrush finds on LeChuck’s ship.",
                Origin = "Cursed artifact",
                Effect = "Transformation into immobile gold",
                Cure = "Replace with a genuine, uncursed engagement ring",
                AppearsIn = "The Curse of Monkey Island"
            };

            yield return new Curse
            {
                Name = "Big Whoop Curse",
                Description = "A mysterious portal distorts reality and traps Guybrush in a surreal childhood illusion.",
                Origin = "Dimensional artifact",
                Effect = "Temporal confusion and identity distortion",
                Cure = "Escape through narrative resolution",
                AppearsIn = "Monkey Island 2 & Escape from Monkey Island"
            };

            yield return new Curse
            {
                Name = "Pox of LeChuck",
                Description = "A voodoo plague infects Guybrush’s hand and spreads chaos across the seas.",
                Origin = "Voodoo contamination",
                Effect = "Possessed hand and spreading corruption",
                Cure = "La Esponja Grande",
                AppearsIn = "Tales of Monkey Island"
            };

            yield return new Curse
            {
                Name = "Trial Curse",
                Description = "To become a pirate, one must pass three absurd trials: sword fighting, treasure hunting, and thievery.",
                Origin = "Pirate tradition",
                Effect = "Initiation pressure and public humiliation",
                Cure = "Complete all three trials",
                AppearsIn = "The Secret of Monkey Island"
            };

            yield return new Curse
            {
                Name = "Voodoo Doll Backlash",
                Description = "Guybrush creates a voodoo doll of LeChuck, but the magic backfires and distorts reality.",
                Origin = "Improvised voodoo",
                Effect = "Reality collapse and identity confusion",
                Cure = "Unclear - possibly narrative reset",
                AppearsIn = "Monkey Island 2: LeChuck’s Revenge"
            };

            yield return new Curse
            {
                Name = "Possessed Hand Curse",
                Description = "Guybrush’s hand becomes sentient and malevolent after exposure to LeChuck’s pox.",
                Origin = "Voodoo infection",
                Effect = "Loss of control and unintended actions",
                Cure = "Purification via La Esponja Grande",
                AppearsIn = "Tales of Monkey Island"
            };

            yield return new Curse
            {
                Name = "Giant Monkey Head Curse",
                Description = "A massive stone monkey head guards the entrance to LeChuck’s lair, sealed by ancient magic.",
                Origin = "Island ritual",
                Effect = "Blocked access and spiritual intimidation",
                Cure = "Unlock with sacred items and rituals",
                AppearsIn = "The Secret of Monkey Island & Monkey Island 2"
            };

            yield return new Curse
            {
                Name = "Voodoo Lady's Narrative Curse",
                Description = "The Voodoo Lady’s guidance always seems to lead Guybrush back to LeChuck.",
                Origin = "Mystical manipulation",
                Effect = "Eternal entanglement with LeChuck",
                Cure = "Break narrative dependency",
                AppearsIn = "All Monkey Island games"
            };
        }

        /// <summary>
        /// Retrieves a complete collection of boats from the Monkey Island universe.
        /// </summary>
        /// <returns>A collection containing all known boats.</returns>
        private static IEnumerable<Boat> GetMonkeyIslandBoats()
        {
            yield return new Boat
            {
                Name = "Sea Monkey",
                BoatType = "Sailing Ship",
                Affiliation = "Guybrush Threepwood",
                Description = "A small but surprisingly resilient ship used by Guybrush on his early adventures.",
                IsSupernatural = false,
                AppearsIn = "The Secret of Monkey Island",
                Crew = "Guybrush Threepwood and assorted temporary helpers"
            };

            yield return new Boat
            {
                Name = "Mad Monkey",
                BoatType = "Galleon",
                Affiliation = "Unknown Pirate Crew",
                Description = "A large pirate vessel rumored to be cursed with terrible luck.",
                IsSupernatural = true,
                AppearsIn = "Monkey Island 2: LeChuck's Revenge",
                Crew = "A superstitious pirate crew that abandoned ship after repeated misfortune"
            };

            yield return new Boat
            {
                Name = "Limping LeChuck",
                BoatType = "Ghost Ship",
                Affiliation = "LeChuck",
                Description = "A spectral vessel that glows with eerie green flames.",
                IsSupernatural = true,
                AppearsIn = "The Secret of Monkey Island",
                Crew = "LeChuck’s undead ghost pirates"
            };

            yield return new Boat
            {
                Name = "S.S. Pretentious Seagull",
                BoatType = "Merchant Ship",
                Affiliation = "Stan's Used Boats",
                Description = "A flashy, overpriced ship with questionable seaworthiness.",
                IsSupernatural = false,
                AppearsIn = "Non‑canonical (Stan’s advertising fleet)",
                Crew = "Rotating sales interns hired by Stan"
            };

            yield return new Boat
            {
                Name = "The Rum Runner",
                BoatType = "Sloop",
                Affiliation = "Rum Smugglers Guild",
                Description = "Fast, agile, and always smelling faintly of spilled grog.",
                IsSupernatural = false,
                AppearsIn = "Monkey Island 2: LeChuck's Revenge",
                Crew = "Three highly motivated rum smugglers"
            };

            yield return new Boat
            {
                Name = "The Salty Barnacle",
                BoatType = "Fishing Boat",
                Affiliation = "Mêlée Island Fishermen",
                Description = "A weathered vessel used for deep‑sea fishing and occasional treasure hunting.",
                IsSupernatural = false,
                AppearsIn = "The Secret of Monkey Island",
                Crew = "Two grumpy fishermen and one lazy deckhand"
            };

            yield return new Boat
            {
                Name = "The Screaming Oyster",
                BoatType = "Warship",
                Affiliation = "Pirate Brotherhood",
                Description = "Known for its terrifying battle horn that sounds like a screaming mollusk.",
                IsSupernatural = false,
                AppearsIn = "Escape from Monkey Island",
                Crew = "A disciplined crew of battle‑hardened pirates"
            };

            yield return new Boat
            {
                Name = "The Ghostly Pelican",
                BoatType = "Phantom Ship",
                Affiliation = "Wandering Spirits",
                Description = "A translucent ship that appears only during foggy nights.",
                IsSupernatural = true,
                AppearsIn = "Return to Monkey Island",
                Crew = "Silent spirits doomed to sail forever"
            };

            yield return new Boat
            {
                Name = "The Voodoo Canoe",
                BoatType = "Canoe",
                Affiliation = "Voodoo Lady",
                Description = "A mystical canoe that moves without paddles when the spirits approve.",
                IsSupernatural = true,
                AppearsIn = "Curse of Monkey Island",
                Crew = "The Voodoo Lady (when she feels like traveling)"
            };

            yield return new Boat
            {
                Name = "The Eternal Drifter",
                BoatType = "Derelict Ship",
                Affiliation = "Unknown",
                Description = "A ship that endlessly drifts between islands with no crew aboard.",
                IsSupernatural = true,
                AppearsIn = "Monkey Island 2: LeChuck's Revenge",
                Crew = "None - though eerie footsteps are sometimes heard"
            };

            yield return new Boat
            {
                Name = "The Moldy Mermaid",
                BoatType = "Cargo Ship",
                Affiliation = "Port of Phatt Island",
                Description = "A damp and smelly vessel used for transporting questionable goods.",
                IsSupernatural = false,
                AppearsIn = "Monkey Island 2: LeChuck's Revenge",
                Crew = "A bored cargo crew with low hygiene standards"
            };

            yield return new Boat
            {
                Name = "The Kraken’s Nap",
                BoatType = "Exploration Vessel",
                Affiliation = "Deep Sea Cartographers",
                Description = "A sturdy ship built to map dangerous waters and avoid giant sea creatures.",
                IsSupernatural = false,
                AppearsIn = "Return to Monkey Island",
                Crew = "A team of fearless cartographers"
            };

            yield return new Boat
            {
                Name = "The Soggy Biscuit",
                BoatType = "Raft",
                Affiliation = "Shipwreck Survivors",
                Description = "Barely seaworthy, but surprisingly comfortable for short trips.",
                IsSupernatural = false,
                AppearsIn = "Escape from Monkey Island",
                Crew = "Whoever is unlucky enough to be stranded"
            };

            yield return new Boat
            {
                Name = "The Unreliable Compass",
                BoatType = "Schooner",
                Affiliation = "Lost Navigators Guild",
                Description = "A ship infamous for always ending up somewhere unexpected.",
                IsSupernatural = false,
                AppearsIn = "Curse of Monkey Island",
                Crew = "Navigators who insist the ship is not the problem"
            };

            yield return new Boat
            {
                Name = "The Whispering Galleon",
                BoatType = "Galleon",
                Affiliation = "Ghostly Armada",
                Description = "Its wooden hull whispers ancient pirate secrets during the night.",
                IsSupernatural = true,
                AppearsIn = "Return to Monkey Island",
                Crew = "A cursed crew bound to eternal whispering"
            };

            yield return new Boat
            {
                Name = "The Flaming Manatee",
                BoatType = "War Barge",
                Affiliation = "Manatee Warriors",
                Description = "A heavily armored vessel decorated with flaming manatee symbols.",
                IsSupernatural = false,
                AppearsIn = "Escape from Monkey Island",
                Crew = "A proud clan of manatee‑themed warriors"
            };

            yield return new Boat
            {
                Name = "The Drunken Albatross",
                BoatType = "Trading Ship",
                Affiliation = "Traveling Merchants",
                Description = "A ship that always seems to tilt slightly, even in calm waters.",
                IsSupernatural = false,
                AppearsIn = "Monkey Island 2: LeChuck's Revenge",
                Crew = "Merchants who drink more than they trade"
            };

            yield return new Boat
            {
                Name = "The Coral Widow",
                BoatType = "Reef Ship",
                Affiliation = "Coral Cult",
                Description = "A vessel grown from living coral, maintained through strange rituals.",
                IsSupernatural = true,
                AppearsIn = "Return to Monkey Island",
                Crew = "Coral‑priests devoted to oceanic mysteries"
            };

            yield return new Boat
            {
                Name = "The Phantom Dinghy",
                BoatType = "Dinghy",
                Affiliation = "Unknown Spirit",
                Description = "A tiny ghost boat that silently follows larger ships.",
                IsSupernatural = true,
                AppearsIn = "Curse of Monkey Island",
                Crew = "A single lonely spirit"
            };

            yield return new Boat
            {
                Name = "The Barnacle Queen",
                BoatType = "Flagship",
                Affiliation = "Pirate Queen’s Fleet",
                Description = "A majestic vessel covered in golden barnacles said to bring good fortune.",
                IsSupernatural = false,
                AppearsIn = "Return to Monkey Island",
                Crew = "Elite pirates loyal to the Pirate Queen"
            };
        }

        /// <summary>
        /// Retrieves a collection of all known groups from the Monkey Island universe,
        /// including crews, factions, island communities, and special organizations.
        /// </summary>
        /// <returns>A collection containing all Monkey Island groups.</returns>
        private static IEnumerable<Group> GetMonkeyIslandGroups()
        {
            yield return new Group
            {
                Id = Guid.Parse("A1A3F8C7-0F3E-4F1E-9C1C-1A2B3C4D5E6F"),
                Name = "Crew of the Sea Monkey",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("B2B4E9D8-1A4F-4A2E-8D2D-2B3C4D5E6F70"),
                Name = "Crew of the Sea Cucumber",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("C3C5F0E9-2B5F-4B3E-9E3E-3C4D5E6F7081"),
                Name = "International Pirate Association (IPA)",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("D4D601FA-3C6F-4C4E-A04F-4D5E6F708192"),
                Name = "Monkey Island Cannibals",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("E5E7120B-4D7F-4D5E-B15F-5E6F708192A3"),
                Name = "Scumm Bar Pirates",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("F6F8231C-5E80-4E6E-C26F-6F708192A3B4"),
                Name = "Booty Island Pirates",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("07A9342D-6F91-4F7E-D37F-708192A3B4C5"),
                Name = "Phatt Island Pirates",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("18BA453E-70A2-408E-E48F-8192A3B4C5D6"),
                Name = "Plunder Island Pirates",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("29CB564F-81B3-419E-F59F-92A3B4C5D6E7"),
                Name = "LeChuck's Ghost Pirates",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("3ADC6750-92C4-42AE-069F-A3B4C5D6E7F8"),
                Name = "LeChuck's Zombie Pirates",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("4BED7861-A3D5-43BE-17AF-B4C5D6E7F809"),
                Name = "LeChuck's Demon Pirates",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("5CFE8972-B4E6-44CE-28BF-C5D6E7F8091A"),
                Name = "Mêlée Island Guards",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("6D0F9A83-C5F7-45DE-39CF-D6E7F8091A2B"),
                Name = "Citizens of Mêlée Island",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("7E10AB94-D608-46EE-4ADF-E7F8091A2B3C"),
                Name = "Fettuccini Brothers Circus",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("8F21BCA5-E719-47FE-5BEF-F8091A2B3C4D"),
                Name = "Men of Low Moral Fiber",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };

            yield return new Group
            {
                Id = Guid.Parse("9032CDB6-F82A-480E-6CFF-091A2B3C4D5E"),
                Name = "Spitting Contest Competitors",
                Policies = [new WebCore.WebPolicies.AuthenticatedAccessPolicy()]
            };
        }
    }
}
