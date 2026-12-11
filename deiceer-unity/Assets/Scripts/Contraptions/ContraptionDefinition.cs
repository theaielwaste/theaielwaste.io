using DeICEer.Core;
using UnityEngine;

namespace DeICEer.Contraptions
{
    [CreateAssetMenu(menuName = "DeICEer/Contraption", fileName = "Contraption_")]
    public sealed class ContraptionDefinition : ScriptableObject
    {
        public string Id = "cooler-die";
        public string DisplayName = "Cooler Die";
        public ContraptionKind Kind = ContraptionKind.CoolerDie;
        public float MagnitudePerStack = 0.15f;
        public int MaxStacks = 3;

        public ContraptionData ToData() =>
            new ContraptionData(Id, DisplayName, Kind, MagnitudePerStack, MaxStacks);
    }
}
