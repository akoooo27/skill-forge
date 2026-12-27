public static class MembershipPolicy
{
    public static bool HasShippingBenefit(MembershipRow? row, DateOnly today) =>
        row is not null && (row.Status == "Active" ||
            (row.Status == "Expired" && today.DayNumber - row.RenewalDate.DayNumber <= 14));
}
