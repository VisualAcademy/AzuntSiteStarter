namespace Azunt.Web.Models;

public sealed record SampleNotification(int Id, string Kind, string Details, string Name,
    string Description, DateTimeOffset Created);

public sealed class NotificationOptions
{
    public string? Search { get; set; }
    public string? Details { get; set; }
    public string? Name { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public string? Group { get; set; }
    public string? Sort { get; set; }
    public bool Desc { get; set; } = true;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public sealed record NotificationDemo(NotificationOptions Query, SampleNotification[] Rows, int Total)
{
    public int Pages => Math.Max(1, (int)Math.Ceiling((double)Total / Query.PageSize));
    public int Offset => (Query.PageNumber - 1) * Query.PageSize;

    // A stable snapshot shared by the header and every page of the demo.
    private static readonly SampleNotification[] Items = CreateItems();
    public static IEnumerable<SampleNotification> Recent => Items.Take(50);

    private static SampleNotification[] CreateItems()
    {
        var events = new (string Kind, string Title, string Description)[]
        {
            ("approved", "Application accepted", "The application passed initial review and is ready for the next step."),
            ("complete", "Review completed", "The reviewer finished the checklist and saved the final notes."),
            ("received", "Documents received", "Two supporting documents were added to the application."),
            ("info", "Assignment updated", "The request moved to the operations team for review."),
            ("approved", "Report approved", "The final report was approved and is ready to share."),
            ("received", "New application", "A new application is waiting in the review queue."),
            ("complete", "File upload completed", "All files were uploaded and checked successfully."),
            ("info", "Renewal reminder", "The renewal window opens in seven days.")
        };
        string[] names = ["Juniper Bay Studio", "Mira Chen", "Linden Arc Labs", "Evan Brooks",
            "Solstice Paper Co.", "Nora Ellis", "Aster Cove Design", "Leo Kim", "Cedar Hill Works"];
        var now = DateTimeOffset.UtcNow;
        return Enumerable.Range(0, 192).Select(i =>
        {
            var entry = events[i % events.Length];
            var minutes = i < 4 ? new[] { 4, 27, 83, 145 }[i] : i * 347;
            return new SampleNotification(192 - i, entry.Kind, entry.Title, names[i % names.Length],
                entry.Description, now.AddMinutes(-minutes));
        }).ToArray();
    }

    public static NotificationDemo Create(NotificationOptions q)
    {
        if (q.PageSize is not (10 or 15 or 20 or 50 or 100)) q.PageSize = 50;
        if (q.Group is not ("details" or "name" or "date")) q.Group = null;
        if (q.Sort is not ("details" or "name" or "date")) q.Sort = null;
        static bool Matches(string value, string? term) =>
            string.IsNullOrWhiteSpace(term) || value.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase);

        var rows = Items.Where(item =>
        {
            var day = DateOnly.FromDateTime(item.Created.UtcDateTime);
            return (q.From == null || day >= q.From) && (q.To == null || day <= q.To)
                && Matches(item.Details, q.Details) && Matches(item.Name, q.Name)
                && (Matches(item.Details, q.Search) || Matches(item.Name, q.Search));
        });

        IComparable Key(SampleNotification item) => q.Sort switch
        {
            "details" => item.Details, "name" => item.Name, _ => item.Created
        };
        IComparable GroupKey(SampleNotification item) => q.Group switch
        {
            "details" => item.Details, "name" => item.Name, "date" => item.Created.UtcDateTime.Date, _ => 0
        };
        var descending = q.Group == q.Sort ? q.Desc : q.Group == "date";
        var grouped = descending ? rows.OrderByDescending(GroupKey) : rows.OrderBy(GroupKey);
        var sorted = q.Desc ? grouped.ThenByDescending(Key) : grouped.ThenBy(Key);
        var results = sorted.ThenByDescending(item => item.Id).ToArray();
        q.PageNumber = Math.Clamp(q.PageNumber, 1, Math.Max(1, (results.Length + q.PageSize - 1) / q.PageSize));
        return new(q, results.Skip((q.PageNumber - 1) * q.PageSize).Take(q.PageSize).ToArray(), results.Length);
    }
}
