namespace MMOSimulator
{
    /// <summary>The six archetype families. Two per broad MMO role (Fighter / Rogue / Mage).</summary>
    public enum ArchetypeFamily
    {
        // Fighter
        Chaos,
        Soldier,
        // Rogue
        Shadow,
        Hunter,
        // Mage
        Order,
        Arcane,
    }

    /// <summary>Armor weight determines the subclass variant within a family.</summary>
    public enum ArmorWeight
    {
        Light,
        Medium,
        Heavy,
    }

    /// <summary>
    /// The classic MMO trifecta each family secretly maps to.
    /// Two families per group — each is a distinct interpretation of the same role.
    /// </summary>
    public enum ArchetypeGroup
    {
        Fighter,
        Rogue,
        Mage,
    }
}
