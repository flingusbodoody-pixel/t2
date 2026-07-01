//-------------------------------------------------------------------------------------------------- AIOStealARide ---
// Place AIO Objective Marker in the spot you want pilot to park and wait for passengers.
// Set up to 10 simgroups called "T" @ %team @ "CapPath" @ %num (example T2CapPath1 to T2CapPath10)
// NOTE: Must start with number 1 and count in order up to 10.
// Inside these simgroups place markers in the order to follow for each path.
//--------------------------------------------------------------------------------------------------------------------

function AIOStealARide::weight(%this, %client, %level, %minWeight, %inventoryStr)
{
   // Safety check: ensure bot client and player object exist and are alive
   if (!isObject(%client) || !isObject(%client.player) || !AIClientIsAlive(%client))
      return 0;

   // If playing CnH, verify context ownership of the target object safely
   if (%this.targetObjectId > 0 && %this.clientLevel1 != %client)
   {
      if (!isObject(%this.targetObjectId) || %this.targetObjectId.isHidden() || !%this.targetObjectId.isEnabled() || %this.targetObjectId.team == %client.team)
         return 0;
   }

   // Restrict flag mechanics and heavy armor loadouts if required by objective parameters
   if (%this.mode $= "FLAG" && (!%client.player.holdingFlag || %client.player.getArmorSize() $= "Heavy"))
      return 0;

   // Enforce objective validity filtering rules
   if (!AIODefault::QuickWeight(%this, %client, %level, %minWeight))
   {
      if (%this.targetObjectId > 0 && %this.issuedByClientId == %client.controlByHuman)
      {
         if ($AIWeightHumanIssuedCommand < %minWeight)
            return 0;
      }
      else
         return 0;
   }

   %weight = AIODefault::weight(%this, %client, %level, %inventoryStr);

   // Prevent active operators from being unassigned out of their active vehicle slots
   if (%this.clientLevel1 > 0 && %level == 1 && %this.clientLevel1 != %client)
   {
      return 0;
   }
   else if (%this.clientLevel1 == %client)
   {
      %weight = 10000;
   }

   return %weight;
}

function AIOStealARide::assignClient(%this, %client)
{
   if (!isObject(%client)) return;
   %client.objectiveTask = %client.addTask(AIStealARide);
   %client.objectiveTask.initFromObjective(%this, %client);
}

function AIOStealARide::unassignClient(%this, %client)
{
   if (!isObject(%client)) return;

   if (%client.pilotVehicle)
      AIDisembarkVehicle(%client);

   if (isObject(%client.objectiveTask))
   {
      %client.removeTask(%client.objectiveTask);
      %client.objectiveTask = "";
   }
}

//--------------------------------------------------------------------------------------------------------------------

function AIStealARide::initFromObjective(%task, %objective, %client)
{
   if (!isObject(%objective) || !isObject(%client)) return;

   %task.baseWeight = %client.objectiveWeight;
   %task.targetObject = %objective.targetObjectId;
   %task.location = %objective.position;
   %task.equipment = %objective.equipment;
   %task.buyEquipmentSet = %objective.buyEquipmentSet;
   %task.desiredEquipment = %objective.desiredEquipment;
   %task.issuedByClient = %objective.issuedByClientId;
   %task.chat = %objective.chat;
   %task.mode = %objective.mode;

   %task.isDisabled = %objective.isDisabled;
   %task.isEnabled = %objective.isEnabled;
   %task.isSameTeam = %objective.isSameTeam;

   %task.sendMsg = true;
   %task.sendMsgTime = 0;

   if (isObject(%client.player))
      %client.player.mVehicle = "";
}

function AIStealARide::assume(%task, %client)
{
   if (!isObject(%client)) return;
   %skill = %client.getSkillLevel();

   // Calibrate timing update frequencies based on bot skill
   if (%skill < 0.05)       %freq = 35;
   else if (%skill < 0.20)  %freq = 30;
   else if (%skill < 0.35)  %freq = 27;
   else if (%skill < 0.50)  %freq = 24;
   else if (%skill < 0.65)  %freq = 21;
   else if (%skill < 0.80)  %freq = 18;
   else                     %freq = 15;

   %task.setWeightFreq(%freq);
   %task.setMonitorFreq(15);

   %equipmentList = (%task.equipment !$= "") ? %task.equipment : %task.desiredEquipment;
   %client.needEquipment = AINeedEquipment(%equipmentList, %client);

   if (!%client.needEquipment && %task.buyEquipmentSet !$= "")
   {
      %needArmor = AIMustUseRegularInvStation(%equipmentList, %client);
      %result = AIFindClosestInventory(%client, %needArmor);
      %closestInv = getWord(%result, 0);
      %closestDist = getWord(%result, 1);

      if (%closestInv > 0 && %closestDist < 100)
         %client.needEquipment = true;
   }

   %task.buyInvTime = getSimTime();
   %client.vsWaitTime = "";
   %client.needVehicle = true;

   // Formulate safe random transit tracking indices
   %task.currentPathIndex = mFloor(getRandom(1, 10));
   %task.locationIndex = 0;
   %task.group = nameToId("T" @ %client.team @ "CapPath" @ %task.currentPathIndex);

   if (isObject(%task.group))
      %task.count = %task.group.getCount();
   else
      %task.count = 0;
}

function AIStealARide::retire(%task, %client)
{
   if (aiClientIsAlive(%client))
   {
      %client.needVehicle = false;
      %client.clearStep();
      if (%client.player.isMounted())
         AIDisembarkVehicle(%client);
   }
}

function AIStealARide::weight(%task, %client)
{
   if (!isObject(%client) || !isObject(%client.player)) return;

   // Standard scalar validation hooks
   if (%task == %client.objectiveTask)
      %task.baseWeight = %client.objectiveWeight;

   %task.setWeight(%task.baseWeight);
}

function AIStealARide::monitor(%task, %client)
{
   if (!isObject(%client) || !isObject(%client.player)) return;

   // Process active infrastructure equipment requests
   if (%client.needEquipment)
   {
      %task.setMonitorFreq(5);
      %equipmentList = (%task.equipment !$= "") ? %task.equipment : %task.desiredEquipment;
      %result = AIBuyInventory(%client, %equipmentList, %task.buyEquipmentSet, %task.buyInvTime);

      if (%result $= "InProgress") return;
      else if (%result $= "Finished")
      {
         %task.setMonitorFreq(%task.freq);
         %client.needEquipment = false;
      }
      else if (%result $= "Failed")
      {
         if (%client.player.getArmorSize() $= "Heavy")
         {
            AIUnassignClient(%client);
            Game.AICchooseGameObjective(%client);
            return;
         }
         else
         {
            %task.setMonitorFreq(%task.freq);
            %client.needEquipment = false;
         }
      }
   }
   %task.buyInvTime = getSimTime();

   // Trigger notification text strings securely
   if (%task.sendMsg)
   {
      if (%task.sendMsgTime == 0)
         %task.sendMsgTime = getSimTime();
      else if (getSimTime() - %task.sendMsgTime > 7000)
      {
         %task.sendMsg = false;
         if (%client.isAIControlled() && %task.chat !$= "")
         {
            %chatMsg = getWord(%task.chat, 0);
            %chatTemplate = getWord(%task.chat, 1);
            if (%chatTemplate !$= "")
               AIMessageThreadTemplate(%chatTemplate, %chatMsg, %client, -1);
            else
               AIMessageThread(%task.chat, %client, -1);
         }
      }
   }

   // Buy vehicle state handler logic
   if (%client.needVehicle)
   {
      %clVs = AIFindClosestVStation(%client, %task.location);
      if (%clVs > 0)
      {
         %closestVs = getWord(%clVs, 0);
         %closestVsDist = getWord(%clVs, 1);
      }

      if (%closestVs > 0 && %closestVsDist < 15 && !isObject(%client.player.mVehicle))
      {
         if (%client.player.getArmorSize() !$= "Heavy")
         {
            %task.setMonitorFreq(9);
            // Defaulting vehicle allocation type safely matching the transit class profile
            %buyResult = aiBuyVehicle(ScoutFlyer, %client, %closestVs);
         }
         else
         {
            if (%task == %client.objectiveTask)
            {
               %task.baseWeight = %client.objectiveWeight;
               %task.equipment = "Light Plasma PlasmaAmmo";
               %task.buyEquipmentSet = "LightCloakSet";
               %client.needEquipment = true;
               return;
            }
         }

         if (%buyResult $= "InProgress") return;
         else if (%buyResult $= "Failed")
         {
            AIUnassignClient(%client);
            Game.AICchooseGameObjective(%client);
            return;
         }
      }
      else if ((%closestVs <= 0 || %closestVsDist >= 300) && !isObject(%client.player.mVehicle))
      {
         AIUnassignClient(%client);
         Game.AICchooseGameObjective(%client);
         return;
      }
   }

   // Flight physics loop controls when mounted
   if (%client.player.isMounted() && isObject(%client.player.mVehicle))
   {
      %task.setMonitorFreq(%task.freq);
      %vehicle = %client.player.mVehicle;
      %mySpd   = vectorLen(%vehicle.getVelocity());
      %myPos   = %vehicle.getWorldBoxCenter();

      // Optimize obstacle tracking via the new SIMD wide raycast pathway
      %collision = CapsCollisionCheck(%vehicle, %mySpd);

      if (%mySpd < 0.1)
      {
         InitContainerRadiusSearch(%myPos, 7, $TypeMasks::InteriorObjectType | $TypeMasks::VehicleObjectType | $TypeMasks::TerrainObjectType | $TypeMasks::TSStaticShapeObjectType);
         %avoid = containerSearchNext();
         if (%avoid == %vehicle) %avoid = containerSearchNext();

         if (isObject(%avoid))
         {
            %vR = getWords(%vehicle.getTransform(), 3, 6);
            %vehicle.setTransform(getWord(%myPos, 0) SPC getWord(%myPos, 1) SPC (getWord(%myPos, 2) + 1.5) SPC %vR);
         }
      }

      // Path navigation sequence loops
      if (isObject(%task.group) && %task.count > 0)
      {
         %task.location = %task.group.getObject(%task.locationIndex).position;

         if (VectorDist(%myPos, %task.location) < (%mySpd || 75))
         {
            if ((%task.count - 1) > %task.locationIndex)
               %task.locationIndex++;
            else
            {
               // Loop transit pathways smoothly or complete drop sequence
               if (%task == %client.objectiveTask)
               {
                  AIDisembarkVehicle(%client);
                  %client.stepMove(%task.location, 0.25);
               }
            }
         }
         else
         {
            %losMask = $TypeMasks::TerrainObjectType | $TypeMasks::InteriorObjectType | $TypeMasks::TSStaticShapeObjectType;
            %hasLOS = !containerRayCast(%myPos, %task.location, %losMask, 0);

            if (%hasLOS)
            {
               %client.setPilotPitchRange(-0.025, 0.025, 0.025);
               %client.setPilotDestination(%task.location, 1.0);
            }
            else
            {
               %client.setPilotPitchRange(-0.025, 0.025, 0.025);
               // Path obstruction detected: request structural altitude adjustments cleanly
               %client.setPilotDestination(firstWord(%myPos) SPC getWord(%myPos, 1) SPC (getWord(%myPos, 2) + 10), 1.0);
            }
         }
      }
   }
}

//-------------------------------------------------------------------------------------------------------------------------
// Native AVX/SIMD Box Raycast Path Optimization - Safe wide obstacle sweeps
//-------------------------------------------------------------------------------------------------------------------------
function CapsCollisionCheck(%vehicle, %speed)
{
   if (!isObject(%vehicle))
      return false;

   %vehPos = %vehicle.getWorldBoxCenter();

   // Extract orientation vectors cleanly
   %muzzle = MatrixMulVector("0 0 0 " @ getWords(%vehicle.getTransform(), 3, 6), "0 1 0");
   %muzzle = VectorNormalize(%muzzle);

   %lookAheadRange = %speed * 5;
   if (%lookAheadRange < 15) %lookAheadRange = 15;

   %endPoint = VectorAdd(%vehPos, VectorScale(%muzzle, %lookAheadRange));
   %searchRadius = 6.0; // Uniform sweeping boundaries

   %masks = $TypeMasks::TerrainObjectType |
            $TypeMasks::InteriorObjectType |
            $TypeMasks::ForceFieldObjectType |
            $TypeMasks::StaticObjectType |
            $TypeMasks::MoveableObjectType |
            $TypeMasks::DamagableItemObjectType |
            $TypeMasks::VehicleObjectType |
            $TypeMasks::StaticTSObjectType;

   // Native Engine Optimization Override
   InitContainerRayBoxSearch(%vehPos, %endPoint, %searchRadius, %masks, %vehicle);
   %targetObject = ContainerSearchNext();

   if (isObject(%targetObject))
   {
      if (%targetObject.team == %vehicle.team && (%targetObject.getType() & $TypeMasks::ForceFieldObjectType))
         return false;

      return true;
   }

   return false;
}
