using Content.Shared.Examine;
using Content.Shared.Inventory;
using Robust.Shared.Containers;

namespace Content.Shared.Armor;

public sealed class ArmorPatchSystem : EntitySystem
{
    [Dependency] private readonly SharedContainerSystem _container = default!;
    [Dependency] private readonly InventorySystem _inventory = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<InventoryComponent, ExaminedEvent>(OnExamine);
        SubscribeLocalEvent<ArmorComponent, ExaminedEvent>(OnArmorExamine);
    }

    private void OnExamine(EntityUid uid, InventoryComponent component, ExaminedEvent args)
    {
        if (!_inventory.TryGetSlotEntity(uid, "outerClothing", out var armorEntity))
            return;

        if (!_container.TryGetContainer(armorEntity.Value, "patch_slot", out var patchContainer))
            return;

        foreach (var patch in patchContainer.ContainedEntities)
        {
            var patchName = Name(patch);
            args.PushMarkup(Loc.GetString("armor-patch-examine-text", ("patch", patchName)));

        }
    }

    // Add this function below OnExamine
    private void OnArmorExamine(EntityUid uid, ArmorComponent component, ExaminedEvent args)
    {
        // Try to get the patch slot on the armor entity itself
        if (!_container.TryGetContainer(uid, "patch_slot", out var patchContainer))
            return;

        foreach (var patch in patchContainer.ContainedEntities)
        {
            var patchName = Name(patch);
            args.PushMarkup(Loc.GetString("armor-patch-examine-text", ("patch", patchName)));
        }
    }
}
