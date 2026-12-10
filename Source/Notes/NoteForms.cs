namespace Markwardt.ZombieSurvival;

/// <summary>Reads what a note is written on from its title, so a ferry schedule looks like a posted bill and a jam jar label like a tag. Maps and advice keep their own look whatever they are called.</summary>
public static class NoteForms
{
    // In order: the first form with a word of the title wins, so "radio log fragment" is a book and "salvage yard gate sign" a poster.
    private static readonly (NoteForm Form, string[] Words)[] rules =
    [
        (NoteForm.Drawing, ["drawing", "sketch", "crayon"]),
        (NoteForm.Letter, ["letter", "invitation", "apology", "postcard", "programme", "pass"]),
        (NoteForm.Receipt, ["receipt", "invoice", "slip", "stub", "strip", "tab", "pad", "waybill", "order pad", "work order", "wax paper"]),
        (NoteForm.Book, ["log", "logbook", "diary", "ledger", "notebook", "book", "almanac", "manual", "minutes", "record", "entry", "page"]),
        (NoteForm.Card, ["card", "recipe"]),
        (NoteForm.Tag, ["tag", "label", "sticker", "stencil", "wrapper", "tin", "lid", "vial", "packet", "lining", "key", "holster", "rope", "mirror", "umbrella", "hat", "sleeve", "bottle", "bottles", "kettle", "jar"]),
        (NoteForm.Clipboard, ["list", "roster", "roll", "inventory", "form", "sheet", "survey", "chart", "report", "rota", "count", "tally", "inspection", "inspector's", "clipboard"]),
        (NoteForm.Poster, ["flyer", "notice", "sign", "sign-up", "signal", "warning", "order", "schedule", "rules", "board", "chalk", "chalked", "chalkboard", "headline", "announcement", "whiteboard", "menu", "carving", "wall", "complaint"]),
    ];

    private static readonly char[] breaks = [' ', ',', '.'];

    /// <summary>Returns what a note is written on.</summary>
    public static NoteForm Of(NoteDef note)
        => note.Kind switch
        {
            NoteKind.Map => NoteForm.Map,
            NoteKind.Hint => NoteForm.Advice,
            _ => FromTitle(note.Title),
        };

    /// <summary>Returns what a story note with a title is written on; a title with no telling word is a torn page.</summary>
    public static NoteForm FromTitle(string title)
    {
        string lower = title.ToLowerInvariant();
        string[] words = lower.Split(breaks, StringSplitOptions.RemoveEmptyEntries);

        // A name of two words says more than either of them: a work order is a slip, not a posted order.
        foreach ((NoteForm form, string[] names) in rules)
        {
            if (names.Any(n => n.Contains(' ') && lower.EndsWith(n, StringComparison.Ordinal)))
            {
                return form;
            }
        }

        // The thing itself is mostly named last ("shed key tag"), so the title is read from its end.
        for (int i = words.Length - 1; i >= 0; i--)
        {
            foreach ((NoteForm form, string[] names) in rules)
            {
                if (names.Contains(words[i]))
                {
                    return form;
                }
            }
        }

        return NoteForm.Page;
    }
}
