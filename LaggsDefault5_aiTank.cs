//----------------------------------------------------------------------------------------------- AIO Tank Patrol ---
// Set up simgroups called "T" @ %team @ "TankPath" @ %num
// Simgroups must contain markers or cameras placed in the order to follow for each path.
//--------------------------------------------------------------------------------------------------------------------

function AIOTankPatrol::weight(%this, %client, %level, %minWeight, %inventoryStr)
{
   // Safety check: verify bot client and player object exist and are alive
   if (!isObject(%client) || !isObject(%client.player) || !AIClientIsAlive(%client))
   {
      return 0;
   }

   // Stop doing objective if conditions state it is disabled
   if (aiExtraWeightCheck(%this, %client) > -1) { return 0; }

   // Verify context ownership of target objects safely for CnH game types
   if (%this.targetObjectId > 0 && %this.clientLevel1 != %client)
   {
      if (!isObject(%this.targetObjectId) || %this.targetObjectId.isHidden())
         return 0;

      if (%this.offense > 0)
      {
         if (%this.targetObjectId.team == %client.team || %this.targetObjectId.getDamageState() $= "Destroyed")
         {
            return 0;
         }
      }
      else if (%this.defense > 0)
      {
         if (%this.targetObjectId.team == %client.team)
         {
            if (!%this.targetObjectId.isPowered() || %this.targetObjectId.getDamageState() $= "Destroyed")
               return 0;
         }
         else
         {
            if (%this.targetObjectId.isPowered() && %this.targetObjectId.getDamageState() !$= "Destroyed")
              return 0;
         }
      }
   }

   if (Game.class $= "SiegeGame")
      %team = (Game.offenseTeam == %client.team) ? 1 : 2;
   else
      %team = %client.team;

   if (!isObject(nameToId("T" @ %team @ "TankPath" @ firstWord(%this.paths))))
   {
      error("-AI TANK- Invalid path SimGroup matching target string ID:" SPC firstWord(%this.paths));
      return 0;
   }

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

   if (!%client.player.isMounted() && !%client.justBought)
   {
      %blockName = "AssaultVehicle";
      %abV = aiSearchForRide(%client, %blockName, %this.position, 250, %this.mode);

      if (%abV <= 0 && (%this.mode $= "NoBuy" || %this.mode $= "PassengerOnly"))
         return 0;

      if (%abV <= 0)
      {
         %clVs = AIFindClosestVStation(%client, %this.position);
         if (%clVs > 0)
         {
            %closestVs = getWord(%clVs, 0);
            %closestVsDist = getWord(%clVs, 1);
            if (%closestVsDist > 15 || !isObject(%closestVs))
               return 0;

            if (VectorDist(%client.player.position, %this.position) > 300)
               return 0;
         }
         else
            return 0;

         if (%closestVs.AssaultVehicle $= "Removed")
         {
            error("-AI TANK- AssaultVehicle purchases disabled at current station pad.");
            return 0;
         }

         if (!vehicleCheck(%blockName, %client.team))
            return 0;
      }
   }

   %weight = AIODefault::weight(%this, %client, %level, %inventoryStr);

   if (%this.clientLevel1 > 0 && %level == 1 && %this.clientLevel1 != %client)
   {
      return 0;
   }
   else if (%this.clientLevel1 == %client)
   {
      %weight = 20000;
   }

   return %weight;
}

function AIOTankPatrol::assignClient(%this, %client)
{
   if (!isObject(%client)) return;

   %client.objectiveTask = %client.addTask(AITankPatrol);
   %client.objectiveTask.initFromObjective(%this, %client);

   // Instantiate sub-objective gunner request cleanly
   %client.escort = new AIObjective(AIOEscortPlayer)
   {
      dataBlock = "AIObjectiveMarker";
      weightLevel1 = $AIWeightVehicleMountedEscort;
      weightLevel2 = 0;
      description = "Tank Support for " @ %client.nameBase;
      targetClientId = %client;
      offense = true;
      chat = "ChatNeedHold";
      desiredEquipment = "Plasma PlasmaAmmo";
      buyEquipmentSet = "MediumRepairSet";
   };

   if (isObject(MissionCleanup))
      MissionCleanup.add(%client.escort);

   if (Game.class $= "SiegeGame")
   {
      if (%client.team == Game.offenseTeam)
         $ObjectiveQ[1].add(%client.escort);
      else
         $ObjectiveQ[2].add(%client.escort);
   }
   else
   {
      if (isObject($ObjectiveQ[%client.team]))
         $ObjectiveQ[%client.team].add(%client.escort);
   }
}

function AIOTankPatrol::unassignClient(%this, %client)
{
   if (!isObject(%client)) return;

   if (isObject(%client.escort))
   {
      clearObjectiveFromTable(%client.escort);
      AIClearObjective(%client.escort);
      %client.escort.delete();
      %client.escort = "";
   }

   if (%client.pilotVehicle)
   {
      AIDisembarkVehicle(%client);
   }

   if (isObject(%client.objectiveTask))
   {
      %client.removeTask(%client.objectiveTask);
      %client.objectiveTask = "";
   }
}

//-----------------------------------------------------------------------------------------------

function AITankPatrol::initFromObjective(%task, %objective, %client)
{
   if (!isObject(%objective) || !isObject(%client)) return;

   %task.baseWeight = %client.objectiveWeight;
   %task.targetObject = %objective.targetObjectId;
   %task.location = %objective.position;
   %task.mode = %objective.mode;

   %task.isDisabled = %objective.isDisabled;
   %task.isEnabled = %objective.isEnabled;
   %task.isSameTeam = %objective.isSameTeam;

   %task.equipment = %objective.equipment;
   %task.buyEquipmentSet = %objective.buyEquipmentSet;
   %task.desiredEquipment = %objective.desiredEquipment;
   %task.issuedByClient = %objective.issuedByClientId;
   %task.chat = %objective.chat;

   %task.sendMsg = true;
   %task.sendMsgTime = 0;
   %task.paths = %objective.paths;

   if (isObject(%client.player))
      %client.player.mVehicle = "";
}

function AITankPatrol::assume(%task, %client)
{
   if (!isObject(%client)) return;

   %task.setWeightFreq(40);
   %task.setMonitorFreq(40);

   %client.needEquipment = AINeedEquipment(%task.equipment, %client);
   %client.waitSpot = "-1";

   if (%task.mode $= "PassengerOnly")
   {
      if (isObject(%client.player) && %client.player.getArmorSize() !$= "Heavy")
         %client.needEquipment = false;
   }
   else if (!%client.needEquipment && %task.buyEquipmentSet !$= "")
   {
      %needArmor = AIMustUseRegularInvStation(%task.desiredEquipment, %client);
      %result = AIFindClosestInventory(%client, %needArmor);
      %closestInv = getWord(%result, 0);
      %closestDist = getWord(%result, 1);

      if (AINeedEquipment(%task.desiredEquipment, %client) && %closestInv > 0 && %closestDist < 100)
         %client.needEquipment = true;
   }

   %task.buyInvTime = getSimTime();
   %client.vsWaitTime = "";
   %client.waitTimeWasReset = false;

   if (Game.class $= "SiegeGame")
      %team = (Game.offenseTeam == %client.team) ? 1 : 2;
   else
      %team = %client.team;

   %mx = getWordCount(%task.paths);
   if (%mx > 0)
   {
      %random = mFloor(getRandom(1, %mx)) - 1;
      %tg = getWord(%task.paths, %random);

      %task.group = nameToId("T" @ %team @ "TankPath" @ %tg);
      if (isObject(%task.group))
      {
         %task.count = %task.group.getCount();
         %task.locationIndex = 0;
      }
   }

   %client.needVehicle = true;
   %task.shouldWait = false;
   %task.waitSpot = %task.location;

   if (isObject(%task.group))
   {
      for (%i = 0; %i < %task.count; %i++)
      {
         %pathObj = %task.group.getObject(%i);
         if (isObject(%pathObj) && %pathObj.waitTime !$= "")
         {
            %task.waitSpot = %pathObj.position;
            %task.shouldWait = true;
            break;
         }
      }
   }
   %client.waitSpot = %task.waitSpot;
}

function AITankPatrol::retire(%task, %client)
{
   if (aiClientIsAlive(%client))
   {
      %client.needVehicle = false;
      %client.clearStep();
      if (%client.player.isMounted())
         AIDisembarkVehicle(%client);
   }
}

function AITankPatrol::weight(%task, %client)
{
   if (%task == %client.objectiveTask)
      %task.baseWeight = %client.objectiveWeight;

   %task.setWeight(%task.baseWeight);
}

function AITankPatrol::monitor(%task, %client)
{
   if (!isObject(%client) || !isObject(%client.player)) return;

   if (%client.needEquipment)
   {
      %task.setMonitorFreq(5);
      %equipmentList = (%task.equipment !$= "") ? %task.equipment : %task.desiredEquipment;
      %result = AIBuyInventory(%client, %equipmentList, %task.buyEquipmentSet, %task.buyInvTime);

      if (%result $= "InProgress") return;
      else if (%result $= "Finished")
      {
         %task.setMonitorFreq(50);
         %client.needEquipment = false;
      }
      else if (%result $= "Failed")
      {
         if (%client.player.getArmorSize() !$= "Heavy")
         {
            %task.setMonitorFreq(50);
            %client.needEquipment = false;
         }
         else if (%task == %client.objectiveTask)
         {
            AIUnassignClient(%client);
            Game.AIChooseGameObjective(%client);
            return;
         }
      }
   }
   %task.buyInvTime = getSimTime();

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

   if (%client.needVehicle)
   {
      if (%client.player.getArmorSize() $= "Heavy" && %task == %client.objectiveTask)
      {
         %task.baseWeight = %client.objectiveWeight;
         %task.equipment = "Medium";
         %task.buyEquipmentSet = "MediumMissileSet";
         %client.needEquipment = true;
         return;
      }

      %blockName = "AssaultVehicle";
      %abV = aiSearchForRide(%client, %blockName, %task.location, 250, %task.mode);

      if (%abV <= 0 && %task.mode !$= "NoBuy" && %task.mode !$= "Passenger")
      {
         %clVs = AIFindClosestVStation(%client, %task.location);
         if (%clVs > 0)
         {
            %closestVs = getWord(%clVs, 0);
            %closestVsDist = getWord(%clVs, 1);
         }
         if (%closestVs > 0 && %closestVsDist < 250 && !isObject(%client.player.mVehicle))
         {
            if (%client.player.getArmorSize() !$= "Heavy")
            {
               %task.setMonitorFreq(9);
               %buyResult = aiBuyVehicle(%blockName, %client, %closestVs);
            }
            else
            {
               if (%task == %client.objectiveTask)
               {
                  %task.baseWeight = %client.objectiveWeight;
                  %task.equipment = "Medium";
                  %task.buyEquipmentSet = "MediumMissileSet";
                  %client.needEquipment = true;
                  return;
               }
            }

            if (%buyResult $= "InProgress")
            {
               %task.shouldWaitTime = getSimTime();
               return;
            }
            else if (%buyResult $= "Failed" && %task == %client.objectiveTask)
            {
               AIUnassignClient(%client);
               Game.AIChooseGameObjective(%client);
               return;
            }
         }
         else if ((%closestVs <= 0 || %closestVsDist >= 300) && !isObject(%client.player.mVehicle))
         {
            if (%task == %client.objectiveTask)
            {
               AIUnassignClient(%client);
               Game.AIChooseGameObjective(%client);
               return;
            }
         }
      }
      else if (%abV > 0 && isObject(%abV))
      {
         %client.pilotVehicle = true;
         %task.shouldWaitTime = getSimTime();

         if (hasLargePack(%client.player))
            %client.player.throwPack();

         if (%client.inWater)
         {
            %vPos2D = getWord(%abV.getPosition(), 0) SPC getWord(%abV.getPosition(), 1) SPC "0";
            %myPos2D = getWord(%client.player.position, 0) SPC getWord(%client.player.position, 1) SPC "0";
            if (vectorDist(%myPos2D, %vPos2D) < 2.5)
            {
               %client.pressJump();
               %client.stepMove(%abV.getWorldBoxCenter(), 0.25, $AIModeGainHeight);
            }
            else
               %client.stepMove(%abV.position, 0.25, $AIModeExpress);
         }
         else
            %client.stepMove(getWords(%abV.getTransform(), 0, 2), 0.25, $AIModeMountVehicle);

         return;
      }
      else
      {
         %client.needVehicle = false;
      }
   }

   if (%client.player.isMounted() && isObject(%client.player.mVehicle))
   {
      %task.setMonitorFreq(50);
      %vehicle = %client.player.mVehicle;
      %mySpd = VectorLen(%vehicle.getVelocity());

      %time = getSimTime() - %client.getTaskTime();
      if (%time > $aiNeedARideTaskTime)
      {
         if (Game.class $= "CTFGame")
         {
             %canEjectVehicle = (%vehicle.getMountNodeObject(1) < 1) || (%time > $aiBomberTankMaxTime);
         }
         else
         {
            %canEjectVehicle = true;
         }

         if (%canEjectVehicle)
         {
           %task.locationIndex = %task.count - 1;
           AIDisembarkVehicle(%client);
           return;
         }
      }

      if (%vehicle.getDataBlock().getName() !$= "AssaultVehicle")
      {
         AIDisembarkVehicle(%client);
         return;
      }

      %location = %task.group.getObject(%task.locationIndex).position;
      %myPos = %vehicle.getWorldBoxCenter();
      %speed = %task.group.getObject(%task.locationIndex).speed;
      if (%speed $= "") %speed = 1.0;

      %pos2D = getWord(%vehicle.position, 0) SPC getWord(%vehicle.position, 1) SPC "0";
      %dest2D = getWord(%location, 0) SPC getWord(%location, 1) SPC "0";

      %client.setPilotPitchRange(-0.2, 0.05, 0.05);

      // Stuck Avoidance (Fixed Comparison Typo)
      if (%mySpd < 0.1)
      {
         InitContainerRadiusSearch(%myPos, 6.0, $TypeMasks::InteriorObjectType | $TypeMasks::VehicleObjectType | $TypeMasks::TSStaticShapeObjectType);
         %avoid = containerSearchNext();

         if (%avoid == %vehicle) // Fixed legacy assignment bug
            %avoid = containerSearchNext();

         if (isObject(%avoid))
         {
            %vx = getWord(%myPos, 0);
            %vy = getWord(%myPos, 1);
            %vz = getWord(%myPos, 2) + 2.0;
            %vR = getWords(%vehicle.getTransform(), 3, 6);

            %client.setPilotDestination(%location, 1.0);
            %vehicle.setTransform(%vx SPC %vy SPC %vz SPC %vR);
         }
      }

      if (%task.shouldWait)
      {
          %currentMarker = %task.group.getObject(%task.locationIndex);
          if (isObject(%currentMarker) && %currentMarker.waitTime !$= "")
          {
             if (!%client.waitTimeWasReset)
             {
                %task.shouldWaitTime = getSimTime();
                %client.waitTimeWasReset = true;
             }

             %empty = false;
             %mountPoints = %vehicle.getDataBlock().numMountPoints;
             for(%i = 0; %i < %mountPoints; %i++)
             {
                if (!%vehicle.getMountNodeObject(%i))
                {
                   %empty = true;
                   break;
                }
             }

             if (!%empty || (getSimTime() - %currentMarker.waitTime > %task.shouldWaitTime))
             {
                %task.shouldWait = false;
             }
          }

         if (VectorDist(%myPos, %location) < 10)
         {
            if (isObject(%currentMarker) && %currentMarker.waitTime $= "")
            {
               if ((%task.count - 1) > %task.locationIndex)
                  %task.locationIndex++;
               else
               {
                  if (%client.vehicleMounted)
                  {
                     AIDisembarkVehicle(%client);
                     %client.stepMove(%location, 0.25);
                     return;
                  }
               }
            }
            else
            {
               %client.setPilotDestination(%location, 0);
            }
         }
         else
         {
            %client.setPilotDestination(%location, 0.5);
         }
      }
      else
      {
         %turret = %vehicle.getMountNodeObject(10);
         if (isObject(%turret))
            %target = %turret.getTargetObject();

         %losTimeout = $AIClientMinLOSTime + ($AIClientLOSTimeout * %client.getSkillLevel());
         %result = AIFindClosestEnemyToLoc(%client, %myPos, 70, %losTimeout, true, false);
         %closestEnemy = getWord(%result, 0);
         %closestdist = getWord(%result, 1);

         InitContainerRadiusSearch(%myPos, 30, $TypeMasks::InteriorObjectType | $TypeMasks::TSStaticShapeObjectType | $TypeMasks::VehicleObjectType);
         %obs = containerSearchNext();
         if (%obs == %vehicle)
            %obs = containerSearchNext();

         if (isObject(%target))
            %dist = vectorDist(%myPos, %target.getWorldBoxCenter());

         if (isObject(%closestEnemy) && %closestdist < 70 && !isObject(%obs))
         {
            %client.setPilotDestination(%closestEnemy.position, 1.0);
            %client.aimAt(%closestEnemy.position, 1000);
         }
         else if (isObject(%closestEnemy) && !isObject(%target) && %closestdist < 200 && !isObject(%obs))
         {
            %client.setPilotDestination(%closestEnemy.position, 0.5);
         }
         else if (isObject(%target) && %dist > 200 && !isObject(%obs))
         {
            %client.setPilotDestination(%target.position, 0.5);
         }
         else if (isObject(%target) && %dist <= 200)
         {
            %client.setPilotDestination(%vehicle.position, 0);
         }
         else if (isObject(%target) && %dist < 32)
         {
            %client.setPilotDestination(%vehicle.position, 0);
         }
         else
         {
            if (!%vehicle.getMountNodeObject(1).isAiControlled && isObject(%turret) && %turret.fireTrigger > 0)
            {
               %client.setPilotAim(%location);
            }
            else
            {
               if (VectorDist(%dest2D, %pos2D) < 25)
               {
                     if ((%task.count - 1) > %task.locationIndex)
                        %task.locationIndex++;
                     else if (%vehicle.getMountNodeObject(1) > 0)
                     {
                        %task.locationIndex--;
                     }
                     else
                     {
                        if (%task == %client.objectiveTask && %client.vehicleMounted)
                        {
                           AIDisembarkVehicle(%client);
                           %client.stepMove(%location, 0.25);
                           return;
                        }
                     }
               }
               %client.setPilotDestination(%location, %speed);
            }
         }
      }
   }
   else
   {
      AIUnassignClient(%client);
      Game.AIChooseGameObjective(%client);
      return;
   }
}
