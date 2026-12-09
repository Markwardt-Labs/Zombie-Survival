namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private MenuShell? menu;

    /// <summary>Gets whether the game menu is open.</summary>
    public bool MenuOpen => menu != null;

    /// <summary>Gets the game menu while it is open, for automated runs.</summary>
    public MenuShell? Menu => menu;

    /// <summary>Gets the journal page showing in the menu: 0 requests, 1 notes, 2 stats, 3 awards, 4 hints, 5 radio, 6 jobs.</summary>
    public int JournalPage => journalTab;

    /// <summary>Opens the game menu on the tab it was last on, or closes it.</summary>
    public void ToggleMenu()
    {
        if (menu != null)
        {
            CloseMenu();
        }
        else if (openPanel == null && pauseMenu == null && dialogue == null && !world.Local.Dead)
        {
            OpenMenu(MenuMemory.Opening(DiscoveryRules.VisibleTabs(world.Discoveries)));
        }
    }

    /// <summary>Opens the game menu on a tab, closing any other panel; when it is open already it switches tab. The world does not pause.</summary>
    public void OpenMenu(MenuTab tab)
    {
        if (!world.IsUnlocked(tab) || dialogue != null)
        {
            return;
        }

        if (menu != null)
        {
            menu.Select(tab);
            return;
        }

        CloseModal(false);
        MenuMemory.Remember(tab);
        menu = new MenuShell(world, this, tab, () => CloseMenu());
        root.AddChild(menu);
        PlayMenuSound("menu_open");
    }

    /// <summary>Closes the game menu.</summary>
    public void CloseMenu()
        => CloseMenu(true);

    private void CloseMenu(bool sound)
    {
        if (menu != null)
        {
            UiKit.FadeOut(menu);
            menu = null;
            if (sound)
            {
                PlayMenuSound("menu_close");
            }
        }
    }

    /// <summary>Opens the character page on its appearance editor.</summary>
    public void OpenCharacter()
    {
        OpenMenu(MenuTab.Character);
        if (menu?.PageOf(MenuTab.Character) is CharacterPage page)
        {
            page.BeginCustomize();
        }
    }

    /// <summary>Opens the settings page of the menu.</summary>
    public void OpenSettings()
        => OpenMenu(MenuTab.Settings);

    /// <summary>Opens the crafting page showing only the recipes that use or make an item.</summary>
    public void OpenCraftingFor(string itemId)
    {
        OpenMenu(MenuTab.Crafting);
        if (menu?.PageOf(MenuTab.Crafting) is CraftingPage page)
        {
            page.ShowItem(itemId);
        }
    }

    /// <summary>Opens or closes the inventory page.</summary>
    public void ToggleInventory()
        => ToggleTab(MenuTab.Inventory);

    /// <summary>Opens or closes the skills page.</summary>
    public void ToggleSkills()
        => ToggleTab(MenuTab.Skills);

    /// <summary>Opens or closes the journal page.</summary>
    public void ToggleJournal()
        => ToggleTab(MenuTab.Journal);

    /// <summary>Opens or closes the map page: the survey of sources, the base and the outposts.</summary>
    public void ToggleLocations()
        => ToggleTab(MenuTab.Locations);

    /// <summary>Opens or closes the Base page: the base, its projects, the outposts and the actions to make a base or claim an outpost where the player stands.</summary>
    public void ToggleBase()
        => ToggleTab(MenuTab.Base);

    /// <summary>Opens or closes the page of recruited survivors and their roles.</summary>
    public void TogglePeople()
        => ToggleTab(MenuTab.People);

    /// <summary>Opens the journal on a page: 0 requests, 1 notes, 2 stats, 3 awards, 4 hints, 5 radio, 6 jobs, 7 pets.</summary>
    public void OpenJournalTab(int tab)
    {
        if (!world.IsUnlocked(MenuTab.Journal))
        {
            return;
        }

        journalTab = ShownSection(tab);
        OpenMenu(MenuTab.Journal);
        menu?.RefreshIf(MenuTab.Journal);
    }

    /// <summary>Opens the journal on the notes tab at a note, as when it was just read.</summary>
    public void OpenJournalNote(int index)
    {
        journalNote = index;
        OpenJournalTab(1);
    }

    /// <summary>Opens the journal on the requests tab.</summary>
    public void OpenJournalRequests()
        => OpenJournalTab(0);

    /// <summary>Redraws the journal if it is showing.</summary>
    public void RefreshJournal()
        => menu?.RefreshIf(MenuTab.Journal);

    /// <summary>Redraws the skills page if it is showing.</summary>
    public void RefreshSkills()
        => menu?.RefreshIf(MenuTab.Skills);

    /// <summary>Redraws the people page if it is showing.</summary>
    public void RefreshPeople()
        => menu?.RefreshIf(MenuTab.People);

    /// <summary>Redraws the map page if it is showing.</summary>
    public void RefreshLocations()
        => menu?.RefreshIf(MenuTab.Locations);

    internal void SetJournalPage(int tab)
    {
        journalTab = ShownSection(tab);
        menu?.RefreshIf(MenuTab.Journal);
    }

    /// <summary>Returns the journal page to show for a wish: the page itself when it is shown, otherwise the first page that is.</summary>
    internal int ShownSection(int wish)
    {
        int section = Math.Clamp(wish, 0, 7);
        return DiscoveryRules.SectionUnlocked(section, world.Discoveries) ? section : DiscoveryRules.VisibleSections(world.Discoveries).Cast<int?>().FirstOrDefault() ?? section;
    }

    private void ToggleTab(MenuTab tab)
    {
        if (!world.IsUnlocked(tab))
        {
            return;
        }

        if (menu != null)
        {
            if (menu.Tab == tab)
            {
                CloseMenu();
            }
            else
            {
                menu.Select(tab);
            }
        }
        else if (openPanel == null && pauseMenu == null && !world.Local.Dead)
        {
            OpenMenu(tab);
        }
    }

    private void RefreshOpen()
    {
        openPanel?.Refresh();
        menu?.Refresh();
    }

    private void RefreshMenuForBag()
    {
        if (menu != null && menu.Tab is MenuTab.Inventory or MenuTab.Character or MenuTab.Crafting)
        {
            menu.Refresh();
        }
    }
}
