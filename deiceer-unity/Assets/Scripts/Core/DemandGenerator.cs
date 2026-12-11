using System.Collections.Generic;

namespace DeICEer.Core
{
    /// <summary>Escalating five-day protection demand curve for the vertical slice.</summary>
    public static class DemandGenerator
    {
        public static IReadOnlyList<ProtectionDemand> ForDay(int day)
        {
            day = System.Math.Clamp(day, 1, 5);
            var list = new List<ProtectionDemand>();

            switch (day)
            {
                case 1:
                    list.Add(new ProtectionDemand(
                        "d1-ruiz",
                        "2× Community Day Passes for the Ruiz kids’ aunt",
                        DemandTag.CommunityPass,
                        quantityRequired: 1,
                        minQuality: 1,
                        DemandSource.Community));
                    break;
                case 2:
                    list.Add(new ProtectionDemand(
                        "d2-pass",
                        "Community Day Pass for checkpoint aid (Quality ≥ 2)",
                        DemandTag.CommunityPass,
                        1, 2, DemandSource.Community));
                    list.Add(new ProtectionDemand(
                        "d2-jam",
                        "Jammer before curfew sweep",
                        DemandTag.Jammer,
                        1, 1, DemandSource.RaidPressure));
                    break;
                case 3:
                    list.Add(new ProtectionDemand(
                        "d3-badge",
                        "Work badge for warehouse lookouts",
                        DemandTag.WorkBadge,
                        1, 2, DemandSource.Community));
                    list.Add(new ProtectionDemand(
                        "d3-family",
                        "Transfer decoy crate — trail bait for Elena",
                        DemandTag.DecoyCrate,
                        1, 1, DemandSource.FamilyAid));
                    break;
                case 4:
                    list.Add(new ProtectionDemand(
                        "d4-pass2",
                        "2× Community Day Passes (Quality ≥ 2)",
                        DemandTag.CommunityPass,
                        2, 2, DemandSource.Community));
                    list.Add(new ProtectionDemand(
                        "d4-cut",
                        "Bolt cutters for Transit Pen courier",
                        DemandTag.BoltCutters,
                        1, 2, DemandSource.RaidPressure));
                    list.Add(new ProtectionDemand(
                        "d4-sofia",
                        "Family aid packet for Sofía’s transfer window",
                        DemandTag.FamilyAid,
                        1, 2, DemandSource.FamilyAid));
                    break;
                case 5:
                    list.Add(new ProtectionDemand(
                        "d5-pass3",
                        "3× Community Day Passes (Quality ≥ 2)",
                        DemandTag.CommunityPass,
                        3, 2, DemandSource.Community));
                    list.Add(new ProtectionDemand(
                        "d5-jam2",
                        "Jammer for Goldharbor dead-drop (Quality ≥ 2)",
                        DemandTag.Jammer,
                        1, 2, DemandSource.RaidPressure));
                    list.Add(new ProtectionDemand(
                        "d5-luis",
                        "Decoy crate chain for Luis — buy Transfer Timer time",
                        DemandTag.DecoyCrate,
                        1, 2, DemandSource.FamilyAid));
                    break;
            }

            return list;
        }
    }
}
