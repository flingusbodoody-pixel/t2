//------------------------------------------------------------------------------
// Find closest enemy vehicle targeting loops
//------------------------------------------------------------------------------
function aiFindClosestEnemyVehicle(%client)
{
   if (!isObject(%client) || !isObject(%client.player) || !AIClientIsAlive(%client))
      return "-1 32767";

   %player = %client.player;
   %closestVehicle = -1;
   %closestDist = 32767;

   if (!isObject($AIVehicleSet))
      return "-1 32767";

   %vehicleCount = $AIVehicleSet.getCount();
   for (%i = 0; %i < %vehicleCount; %i++)
   {
      %vehicle = $AIVehicleSet.getObject(%i);
      if (isObject(%vehicle) && %vehicle.getDamageState() !$= "Destroyed")
      {
         %enOnBoard = false;
         %numMounts = %vehicle.getDataBlock().numMountPoints;
         for (%m = 0; %m < %numMounts; %m++)
         {
            %mount = %vehicle.getMountNodeObject(%m);
            if (isObject(%mount) && %mount.team != %client.team)
               %enOnBoard = true;
         }

         if ((%vehicle.team != %client.team && %vehicle.team != 0) || %enOnBoard)
         {
            %vehiclePos = %vehicle.getWorldBoxCenter();
            %clPos = %player.getWorldBoxCenter();

            %mask = $TypeMasks::TerrainObjectType | $TypeMasks::InteriorObjectType | $TypeMasks::TSStaticShapeObjectType;
            if (!containerRayCast(%clPos, %vehiclePos, %mask, 0))
            {
               %vehicleDist = VectorDist(%vehiclePos, %clPos);
               if (%vehicleDist < %closestDist)
               {
                  %closestVehicle = %vehicle;
                  %closestDist = %vehicleDist;
               }
            }
         }
      }
   }

   return %closestVehicle @ " " @ %closestDist;
}

//------------------------------------------------------------------------------
// Purchase platform mechanics handler logic
//------------------------------------------------------------------------------
function aiBuyVehicle(%vehicleType, %client, %closestVs)
{
   if (!isObject(%client) || !isObject(%client.player) || !AIClientIsAlive(%client))
      return "Failed";

   %player = %client.player;

   if (%player.getArmorSize() $= "Heavy" || (%vehicleType $= "ScoutVehicle" && %player.getArmorSize() !$= "Light"))
      return "Failed";

   if (!isObject(%closestVs) || %closestVs <= 0)
      return "Failed";

   if (!vehicleCheck(%vehicleType, %client.team) && !%player.lastVehicle)
      return "Failed";

   if (%closestVs.isPowered() && !%closestVs.isDisabled())
   {
      // Platform clear pass validation scans
      InitContainerRadiusSearch(%closestVs.getWorldBoxCenter(), 1.5, $TypeMasks::PlayerObjectType);
      %objSrch = containerSearchNext();
      if (%objSrch == %player)
         %objSrch = containerSearchNext();

      %position = isObject(%closestVs.pad) ? %closestVs.pad.position : "0 0 0";
      InitContainerRadiusSearch(%position, 20, $TypeMasks::VehicleObjectType);
      %posSrch = containerSearchNext();

      if (isObject(%posSrch))
      {
         %pilot = %posSrch.getMountNodeObject(0);
         if (%posSrch.lastPilot != %player && !%pilot && !%posSrch.inStation)
            %posSrch = -1;
         else if (%player.isMounted())
         {
            %client.needVehicle = false;
            return "Finished";
         }
      }

      if (isObject(%objSrch))
      {
         %vsCenter = %closestVs.getWorldBoxCenter();
         if (VectorDist(%player.getWorldBoxCenter(), %vsCenter) > 8)
            %client.stepRangeObject(%closestVs, "DefaultRepairBeam", 3, 6);
         else
         {
            if (%client.vsWaitTime $= "")
               %client.vsWaitTime = getSimTime() + 6000 + (getRandom() * 1000);
            else if (getSimTime() > %client.vsWaitTime)
            {
               schedule(250, %client, "AIPlayAnimSound", %client, %objSrch.getWorldBoxCenter(), "vqk.move", -1, -1, 0);
               %client.vsWaitTime = getSimTime() + 6000 + (getRandom() * 1000);
               %client.setDangerLocation(%player.getWorldBoxCenter(), 10);
            }
         }
      }
      else if (%client.needVehicle && isObject(%closestVs.trigger) && VectorDist(%closestVs.trigger.getWorldBoxCenter(), %player.getWorldBoxCenter()) < 1.5)
      {
         %client.stop();
         if (isObject(%closestVs.pad))
            %client.aimAt(%closestVs.pad.getWorldBoxCenter(), 2500);

         if (%client.vsWaitTime $= "")
            %client.vsWaitTime = getSimTime() + 5000;
         else if (getSimTime() > %client.vsWaitTime)
         {
            %client.pilotVehicle = true;
            schedule(1500, 0, "serverCmdBuyVehicle", %client, %vehicleType);
            %client.justBought = true;
            %client.vsWaitTime = getSimTime() + 15000;
            %client.pressJump();
            %client.pressJet();
         }

         if (hasLargePack(%player))
            %player.throwPack();
      }
      else if (isObject(%closestVs) && isObject(%closestVs.trigger))
      {
         if (%client.inWater)
            %client.stepRangeObject(%closestVs, "DefaultRepairBeam", 3, 6);
         else
         {
            %aprchDirection = MatrixMulVector("0 0 0 " @ getWords(%closestVs.getTransform(), 3, 6), "0 1 0");
            %aprchDirection = VectorNormalize(%aprchDirection);
            %aprchFromLocation = VectorAdd(%closestVs.getWorldBoxCenter(), VectorScale(%aprchDirection, 1));
            %client.stepMove(%aprchFromLocation);
         }
      }
      return "InProgress";
   }
   return "Failed";
}

//------------------------------------------------------------------------------
// Find closest Vehicle station lookup tables
//------------------------------------------------------------------------------
function AIFindClosestVStation(%client, %loc, %closestDist)
{
   %closestVStation = -1;
   if (%closestDist $= "") %closestDist = 32767;

   if (!isObject($AIVehiclePadSet) || !isObject(%client))
      return "-1 32767";

   %vsCount = $AIVehiclePadSet.getCount();
   for (%i = 0; %i < %vsCount; %i++)
   {
      %VStation = $AIVehiclePadSet.getObject(%i);
      if (isObject(%VStation) && (%VStation.team == 0 || %VStation.team == %client.team))
      {
         if (!%VStation.isDisabled() && %VStation.isPowered())
         {
            %dist = VectorDist(%VStation.getWorldBoxCenter(), %loc);
            if (%dist < %closestDist)
            {
               %closestVStation = %VStation;
               %closestDist = %dist;
            }
         }
      }
   }
   return %closestVStation @ " " @ %closestDist;
}

//------------------------------------------------------------------------------
// Locate nearest live deployed mobile outposts
//------------------------------------------------------------------------------
function AIFindDeployedMPB(%client)
{
   %closestVeh = -1;
   %closestDist = 32767;

   if (!isObject($AIVehicleSet) || !isObject(%client))
      return "-1 32767";

   %vehCount = $AIVehicleSet.getCount();
   for (%i = 0; %i < %vehCount; %i++)
   {
      %vehicle = $AIVehicleSet.getObject(%i);
      if (isObject(%vehicle) && !%vehicle.respawn && %vehicle.team == %client.team)
      {
         if (%vehicle.getDataBlock().getName() $= "mobileBaseVehicle" && %vehicle.fullyDeployed)
         {
            if (%vehicle.getDamageState() !$= "Destroyed")
            {
               %dist = %client.getPathDistance(%vehicle.getTransform());
               if (%dist > 0 && %dist < %closestDist)
               {
                  %closestVeh = %vehicle;
                  %closestDist = %dist;
               }
            }
         }
      }
   }
   return %closestVeh @ " " @ %closestDist;
}

//------------------------------------------------------------------------------
// Teleporter Registry Scans
//------------------------------------------------------------------------------
function SweepForTeleporters(%client)
{
   %closestTel = -1;
   %closestDist = 32767;

   if (!isObject($AIMPBTeleportSet) || !isObject(%client))
      return "-1 32767";

   %telCount = $AIMPBTeleportSet.getCount();
   for (%i = 0; %i < %telCount; %i++)
   {
      %teleport = $AIMPBTeleportSet.getObject(%i);
      if (isObject(%teleport) && %teleport.team == %client.team && !%teleport.isDisabled() && %teleport.isPowered())
      {
         %dist = %client.getPathDistance(%teleport.getTransform());
         if (%dist > 0 && %dist < %closestDist)
         {
            %closestTel  = %teleport; // CRITICAL FIX: Resolved variable mismatch typo
            %closestDist = %dist;
         }
      }
   }
   return %closestTel @ " " @ %closestDist;
}

function MPBTeleporterCheck(%client, %tarLoc)
{
   if (!isObject(%client)) return false;

   %mpbResult = AIFindDeployedMPB(%client);
   %closestMPB = getWord(%mpbResult, 0);
   %closestMPBDist = getWord(%mpbResult, 1);

   %telResult = SweepForTeleporters(%client);
   %closestTel = getWord(%telResult, 0);
   %closestTelDist = getWord(%telResult, 1);

   if (%closestMPB > 0 && %closestTel > 0 && isObject(%closestMPB))
   {
      if (%closestTel == %closestMPB.teleporter)
      {
         %disToTarg = %client.getPathDistance(%tarLoc);
         %mpbDisToTarg = vectorDist(%closestMPB.getTransform(), %tarLoc);

         if (%closestTelDist * 2 < %closestMPBDist && %closestMPBDist < %disToTarg && %mpbDisToTarg < %disToTarg)
            return true;
      }
   }
   return false;
}

//------------------------------------------------------------------------------
// Unpiloted vehicle lookup optimizations
//------------------------------------------------------------------------------
function aiSearchForRide(%client, %blockName, %pos, %maxDis, %mode)
{
   %abV = -1;
   if (!isObject($AIVehicleSet) || !isObject(%client))
      return -1;

   %vCount = $AIVehicleSet.getCount();
   for (%i = 0; %i < %vCount; %i++)
   {
      %vehicle = $AIVehicleSet.getObject(%i);
      if (isObject(%vehicle) && %vehicle.getDamageState() !$= "Destroyed" && %vehicle.getMountNodeObject(0) <= 0)
      {
         if (%vehicle.team == %client.team || %vehicle.team == 0)
         {
            %type = %vehicle.getDataBlock().getName();
            if (%type $= %blockName || (%blockName $= "" && %type !$= "MobileBaseVehicle"))
            {
               %dis  = VectorDist(%client.player.position, %vehicle.position);
               %dis1 = VectorDist(%vehicle.position, %pos);

               if (%dis < %maxDis && %dis1 < %maxDis)
               {
                  if (%mode $= "PassengerOnly")
                  {
                     %numMounts = %vehicle.getDataBlock().numMountPoints;
                     for (%j = 1; %j < %numMounts; %j++)
                     {
                        %passenger = %vehicle.getMountNodeObject(%j);
                        if (isObject(%passenger) && %passenger.client.team == %client.team)
                        {
                           %abV = %vehicle;
                           break;
                        }
                     }
                     if (%abV > 0) break;
                  }
                  else
                  {
                     %abV = %vehicle;
                     break;
                  }
               }
            }
         }
      }
   }
   return %abV;
}

//------------------------------------------------------------------------------
// Applied physics impulse logic adjustments
//------------------------------------------------------------------------------
function applyKick(%obj, %dir, %amt, %useVelocity)
{
   if (!isObject(%obj)) return;
   if (%useVelocity $= "") %useVelocity = false;

   %data = %obj.getDataBlock();
   %position = %obj.getWorldBoxCenter();
   %velocity = %obj.getVelocity();
   %normal = vectorDot(%velocity, vectorNormalize(%velocity));

   %kick = (%normal > 100) ? (%amt / %normal) : %amt;
   %forwardVector = %useVelocity ? VectorNormalize(%velocity) : %obj.getEyeVector();

   switch$ (%dir)
   {
      case "foward":   %impulse = VectorScale(%forwardVector, %kick * %data.mass);
      case "reverse":  %impulse = VectorScale(%forwardVector, (%kick * %data.mass) * -1);
      case "up":       %impulse = VectorScale("0 0 1", %kick * %data.mass);
      case "down":     %impulse = VectorScale("0 0 -1", %kick * %data.mass);
      case "left":     %impulse = VectorScale(VectorCross(%forwardVector, "0 0 -1"), %kick * %data.mass);
      case "right":    %impulse = VectorScale(VectorCross(%forwardVector, "0 0 1"), %kick * %data.mass);
      default:         error("-AI VEHICLE- Unknown direction token passed to applyKick macro:" SPC %dir); return;
   }
   %obj.applyImpulse(%position, %impulse);
}

function applyKickBomberHavoc(%obj, %dir, %amt, %useVelocity, %vehType)
{
   if (!isObject(%obj)) return;
   if (%useVelocity $= "") %useVelocity = false;

   %data = %obj.getDataBlock();
   %position = getWords(%obj.getTransform(), 0, 2);
   %velocity = %obj.getVelocity();
   %normal = vectorDot(%velocity, vectorNormalize(%velocity));

   %kick = (%normal > 100) ? (%amt / %normal) : %amt;
   %forwardVector = %useVelocity ? VectorNormalize(%velocity) : %obj.getEyeVector();

   switch$ (%dir)
   {
      case "foward":   %impulse = VectorScale(%forwardVector, %kick * %data.mass);
      case "reverse":  %impulse = VectorScale(%forwardVector, (%kick * %data.mass) * -1);
      case "up":       %impulse = VectorScale("0 0 1", %kick * %data.mass);
      case "down":     %impulse = VectorScale("0 0 -1", %kick * %data.mass);
      case "left":     %impulse = VectorScale(VectorCross(%forwardVector, "0 0 -1"), %kick * %data.mass);
      case "right":    %impulse = VectorScale(VectorCross(%forwardVector, "0 0 1"), %kick * %data.mass);
      default:         error("-AI VEHICLE- Unknown direction token passed to applyKickBomberHavoc macro:" SPC %dir); return;
   }
   %obj.applyImpulse(%position, %impulse);
}
