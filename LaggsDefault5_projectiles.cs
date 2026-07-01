//took Lagg's new ProjectileData::onCollision function and placed it in ClassicBots\scripts\projectiles.cs
//needed it for the RPG mode

//--------------------------------------------------------------------------
//add the missiles to the missile set (thanks Capto Lamia) - Lagg...

function MissileBarrelLarge::onFire(%data,%obj,%slot)
{
   %p = Parent::onFire(%data,%obj,%slot);

   MissileSet.add(%p);//added to fix mis turret for bots

   if (%obj.getControllingClient())
   {
      // a player is controlling the turret
      %target = %obj.getLockedTarget();
   }
   else
   {
      // The ai is controlling the turret
      %target = %obj.getTargetObject();
   }
   
   if(%target)
      %p.setObjectTarget(%target);
   else if(%obj.isLocked())
      %p.setPositionTarget(%obj.getLockedPosition());
   else
      %p.setNoTarget(); // set as unguided. Only happens when itchy trigger can't wait for lock tone.    
}

//--------------------------------------------------------------------------
//Lets make sure they avoid mortar turret projectiles (thanks Capto Lamia)
function MortarBarrelLarge::onFire(%data,%obj,%slot)
{
   Parent::onFire(%data,%obj,%slot);
   %p = %obj.lastProjectile;
   AIGrenadeThrown(%p);
}

//Lets make sure they attempt to avoid plasma turret projectiles (thanks Capto Lamia)
function PlasmaBarrelLarge::onFire(%data,%obj,%slot)
{
   Parent::onFire(%data,%obj,%slot);
   %p = %obj.lastProjectile;
   AIGrenadeThrown(%p);
}















