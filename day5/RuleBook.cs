class RuleBook()
{
    private readonly List<(int, int)> rules = [];

    public void AddRule(string[] rule)
    {
        if (rule.Length != 2) return;
        if (!int.TryParse(rule[0], out int first)) return;
        if (!int.TryParse(rule[1], out int second)) return;
        rules.Add((first, second));
    }

    public bool IsValidUpdate(int[] update)
    {
        for (int i = 0; i < update.Length; i++)
        {
            int[] pagesBefore = PagesBeforeIndex(update, i);
            foreach (int page in pagesBefore)
            {
                if (ShouldBeBefore(update[i], page)) return false;
            }
        }
        return true;
    }
    public bool IsValidUpdate(List<int> update) => IsValidUpdate(update.ToArray());

    public int[] CorrectUpdate(int[] update)
    {
        List<int> correctedUpdate = [.. update];
        while (!IsValidUpdate(correctedUpdate))
        {
            for (int i = 0; i < correctedUpdate.Count; i++)
            {
                var pagesBefore = PagesBeforeIndex(correctedUpdate, i);
                var followingPages = FollowingPagesInRules(correctedUpdate[i]);
                foreach (int page in pagesBefore)
                {
                    if (!followingPages.Contains(page)) continue;
                    correctedUpdate.Remove(page);
                    correctedUpdate.Add(page);
                }
            }
        }
        return [.. correctedUpdate];
    }

    private int[] FollowingPagesInRules(int page) => rules.Where((rule) => rule.Item1 == page).Select((rule) => rule.Item2).ToArray();

    private bool ShouldBeBefore(int currentElement, int beforeElement) => rules.Any((rule) => rule.Item1 == currentElement && rule.Item2 == beforeElement);

    private int[] PagesBeforeIndex(int[] update, int index) => update.Where((element, i) => i < index).ToArray();
    private int[] PagesBeforeIndex(List<int> update, int index) => PagesBeforeIndex(update.ToArray(), index);
}
