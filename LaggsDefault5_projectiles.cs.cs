// Refactored for Stability and Render Integrity
function ProjectileData::onCollision(%data, %projectile, %targetObject, %modifier, %position, %normal)
{
   // 1. Maintain Rendering Pipeline
   Parent::onCollision(%data, %projectile, %targetObject, %modifier, %position, %normal);

   // 2. Validate object handles before processing RPG/Stats logic
   if (!isObject(%projectile) || !isObject(%targetObject))
      return;

   %sourceObj = %projectile.sourceObject;
   if (!isObject(%sourceObj))
      return;

   // 3. Conditional RPG Logic (Safe execution)
   if ($Host::RPG_Active)
   {
      %newMultiplier = rpgReturnDmgMultiplier(%sourceObj, %targetObject);
      %damage = %data.directDamage * %modifier * %newMultiplier;
      %targetObject.damage(%sourceObj, %position, %damage, %data.directDamageType);
   }
}

function ShapeBaseImageData::onFire(%data, %obj, %slot)
{
   if (%obj.cantFire !$= "") return 0;

   %vector = %data.projectileSpread ? getSpreadVector(%data, %obj, %slot) : %obj.getMuzzleVector(%slot);

   %p = new (%data.projectileType)() {
      dataBlock        = %data.projectile;
      initialDirection = %vector;
      initialPosition  = %obj.getMuzzlePoint(%slot);
      sourceObject     = %obj;
      sourceSlot       = %slot;
      vehicleObject    = (%data.useMountEnergy) ? %obj.getObjectMount() : 0;
   };

   if (isObject(%p)) {
      MissionCleanup.add(%p);
      %obj.lastProjectile = %p;
      %obj.deleteLastProjectile = %data.deleteLastProjectile;
      if(%obj.client) %obj.client.projectile = %p;
   }

   // Handle energy/ammo consumption
   if(%data.usesEnergy) {
       %energy = %data.useMountEnergy ? %obj.getObjectMount().getEnergyLevel() : %obj.getEnergyLevel();
       if(%data.useCapacitor) %obj.getObjectMount().turretObject.setCapacitorLevel(%obj.getObjectMount().turretObject.getCapacitorLevel() - %data.fireEnergy);
       else if(%data.useMountEnergy) %obj.getObjectMount().setEnergyLevel(%energy - %data.fireEnergy);
       else %obj.setEnergyLevel(%energy - %data.fireEnergy);
   }
   else %obj.decInventory(%data.ammo, 1);

   return %p;
}
