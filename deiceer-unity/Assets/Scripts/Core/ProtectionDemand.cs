namespace DeICEer.Core
{
    public sealed class ProtectionDemand
    {
        public string Id { get; }
        public string RecipientBlurb { get; }
        public DemandTag Tag { get; }
        public int QuantityRequired { get; }
        public int MinQuality { get; }
        public DemandSource Source { get; }
        public int QuantityFulfilled { get; private set; }

        public ProtectionDemand(
            string id,
            string recipientBlurb,
            DemandTag tag,
            int quantityRequired,
            int minQuality,
            DemandSource source)
        {
            Id = id;
            RecipientBlurb = recipientBlurb;
            Tag = tag;
            QuantityRequired = quantityRequired;
            MinQuality = minQuality;
            Source = source;
            QuantityFulfilled = 0;
        }

        public bool IsMet => QuantityFulfilled >= QuantityRequired;
        public int Remaining => System.Math.Max(0, QuantityRequired - QuantityFulfilled);

        public bool TryFulfill(CraftedItem item, out string message)
        {
            if (IsMet)
            {
                message = "That protection ticket is already cleared.";
                return false;
            }

            if (item == null || !item.CanShip)
            {
                message = "That piece cannot fulfill a protection ticket.";
                return false;
            }

            if (item.Recipe.Tag != Tag)
            {
                message = $"Wrong tag — need {Tag}, got {item.Recipe.Tag}.";
                return false;
            }

            if (item.OpQuality < MinQuality)
            {
                message = $"Op Quality {item.OpQuality} is below ticket minimum {MinQuality}.";
                return false;
            }

            QuantityFulfilled++;
            message = IsMet
                ? $"Ticket cleared: {RecipientBlurb}"
                : $"Progress {QuantityFulfilled}/{QuantityRequired}: {RecipientBlurb}";
            return true;
        }
    }

    public enum DemandSource
    {
        Community = 0,
        RaidPressure = 1,
        FamilyAid = 2
    }
}
