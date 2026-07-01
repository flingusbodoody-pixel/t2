//-------------------------------------------------------------------------------------------------- AIO Bombing Run ---

//Place AIO Objective Marker in the spot you want pilot to park and wait for passengers
//Set up simgroup called "T" @ %team @ "BomberPath" @ %num
//(example T2BomberPath1 or T2BomberPath8 / T1BomberPath1 or T1BomberPath5)
//Inside these simgroups place markers in the order to follow for each
//path. That's 1 simgroup per path.
//
//In the AIOMarker for this you must add a Dynamic field called "paths" and give as value
//the number of the paths simgroups to choose separated by spaces (example: paths = "1 3"
//for "T#BomberPath1 and T#BomberPath3"). They do not have to be in any order and
//you can have as many as you like. One path will be chosen at random - Lagg... 3-30-2005

function AIOBombingRun::weight(%this, %client, %level, %minWeight, %inventoryStr)
{
   //make sure the player is still alive
   if (!AIClientIsAlive(%client))
   {
      return 0;
   }

   //stop doing this objective if conditions in isDisabled, isEnabled, isSameTeam are true - roberto
   if (aiExtraWeightCheck(%this, %client) > -1)
   {
      return 0;
   }

   // For CnH games, we set a target object and set def or offense (can be used for any gameType)
   if (%this.targetObjectId > 0 && %this.clientLevel1 != %client)
   {
      if (!isObject(%this.targetObjectId) || %this.targetObjectId.isHidden())
         return 0;

      //if offense and we own target object quit
      if (%this.offense > 0)
      {
         if (%this.targetObjectId.team == %client.team || %this.targetObjectId.getDamageState() $= "Destroyed")
            return 0;
      }
      //if defense and we own it must be powered and not destroyed, or if enemy it must be destroyed or not powered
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

   //check if flight path exists
   if (Game.class $= "SiegeGame")
      %team = Game.offenseTeam == %client.team ? 1 : 2;
   else
      %team = %client.team;

   if(!isObject(nameToId("T" @ %team @ "BomberPath" @ firstWord(%this.paths))))
   {
      error("AIOBombingRun Error! - No Paths field specified in AIOBomberPath objective Marker ie... paths = 1 3 5");
      return 0;
   }

   //do a quick check to disqualify this objective if it can't meet the minimum weight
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

   //check for Vehicle station nearby or forget it if we are not mounted yet - Lagg...
   //would like to add a check for unpiloted vehicles with passengers that need a ride - Lagg... 5-4-2005
   if (!%client.player.isMounted() && !%client.justBought)
   {
      %blockName = BomberFlyer;

      //check to see if we can steal a ride
      %abV = aiSearchForRide(%client, %blockName, %this.position, 250, %this.mode);

      //modes = "NoBuy" and "PassengerOnly" (self explanatory)
      if (%abv <= 0 && (%this.mode $= "NoBuy" || %this.mode $= "PassengerOnly"))
         return 0;

      if (%abV <= 0)
      {
         %clVs = AIFindClosestVStation(%client, %this.position);
         if (%clVs > 0)
         {
            %closestVs = getWord(%clVs, 0);
            %closestVsDist = getWord(%clVs, 1);
            if (%closestVsDist > 15)
               return 0;
            if (VectorDist (%client.player.position, %this.position) > 300)
               return 0;
         }
         else
            return 0;

         //see if this vehicle is allowed at the VPad in question
         if (%closestVs.BomberFlyer $= "Removed")
         {
            error("AIOBombingRun Error! - Bombers Not Allowed At This Vehicle Pad");
            return 0;
         }

         //check if any of vehicle type are available
         if (!vehicleCheck(%blockName, %client.team))
            return 0;
      }
   }

   %weight = AIODefault::weight(%this, %client, %level, %inventoryStr);

   //never bump a pilot off his ride
   if (%this.clientLevel1 > 0  && %level == 1 && %this.clientLevel1 != %client)
   {
      return 0;
   }
   else if (%this.clientLevel1 == %client)
   {
      %weight = 10000;
   }

   return %weight;
}

function AIOBombingRun::assignClient(%this, %client)
{
   %client.objectiveTask = %client.addTask(AIBombingRun);
   %client.objectiveTask.initFromObjective(%this, %client);

   //create the escort (passenger) objectives
   //make sure everybody has flares

   //pick a random equipment set...
   %randNum = getRandom();
   if (%randNum < 0.3)
   {
      %desEquip = "FlareGrenade";
      %set = "MediumRepairSet";
   }
   else if (%randNum < 0.6)
   {
      %desEquip = "CloakingPack";
      %set = "LightCloakSet";
   }
   else
   {
      %desEquip = "FlareGrenade";
      %set = "MediumShieldSet";
   }

   %client.escort = new AIObjective(AIOEscortPlayer)
                     {
                        dataBlock = "AIObjectiveMarker";
                        weightLevel1 = $AIWeightVehicleMountedEscort;
                        weightLevel2 = 0;
                        description = "Bomber Crew 1 for" @ getTaggedString(%client.name);
                        targetClientId = %client;
                        offense = true;
                        chat = "ChatNeedHold";
                        desiredEquipment = %desEquip;
                        buyEquipmentSet = %set;
                     };

   //pick a random equipment set...
   %randNum = getRandom();

   if (%randNum < 0.4) //modified the chances - roberto
   {
      %requiredEquip = "Heavy FlareGrenade";
      %set = "HeavyEnergySet"; //this has sensorjammer pack
   }
   else if (%randNum < 0.8)
   {
      %requiredEquip = "Heavy FlareGrenade";
      %set = "HeavyTailgunner";
   }
   else
   {
      %requiredEquip = "Heavy FlareGrenade";
      %set = "HeavyRepairSet";
   }

   %client.escort1 = new AIObjective(AIOEscortPlayer)
                     {
                        dataBlock = "AIObjectiveMarker";
                        weightLevel1 = $AIWeightVehicleMountedEscort;
                        weightLevel2 = 0;
                        description = "Bomber Crew 2 for" @ getTaggedString(%client.name);
                        targetClientId = %client;
                        mode = "Tailgunner";
                        offense = true;
                        chat = "ChatNeedRide";
                        equipment = %requiredEquip; //require heavy armor for tailgunners - roberto
                        buyEquipmentSet = %set;
                     };

   MissionCleanup.add(%client.escort);
   MissionCleanup.add(%client.escort1);

   //if is siege game we have to do this right - Lagg... 11-3-2003
   if (Game.class $= "SiegeGame")
   {
      if (%client.team == game.offenseTeam)
      {
         $ObjectiveQ[1].add(%client.escort);
         $ObjectiveQ[1].add(%client.escort1);
      }
      else
      {
         $ObjectiveQ[2].add(%client.escort);
         $ObjectiveQ[2].add(%client.escort1);
      }
   }
   else
   {
         $ObjectiveQ[%client.team].add(%client.escort);
         $ObjectiveQ[%client.team].add(%client.escort1);
   }
}

function AIOBombingRun::unassignClient(%this, %client)
{
   //kill the escort (passenger) objectives
   if (%client.escort)
   {
      clearObjectiveFromTable(%client.escort);
      AIClearObjective(%client.escort);
      %client.escort.delete();
      %client.escort = "";
   }
   if (%client.escort1)
   {
      clearObjectiveFromTable(%client.escort1);
      AIClearObjective(%client.escort1);
      %client.escort1.delete();
      %client.escort1 = "";
   }
   if(%client.pilotVehicle)
      AIDisembarkVehicle(%client);

   %client.removeTask(%client.objectiveTask);
   %client.objectiveTask = "";
}

//----------------------------------------------------------------------------------------------- AI Need A Ride ---

function AIBombingRun::initFromObjective(%task, %objective, %client)
{
   //initialize the task vars from the objective
   %task.baseWeight = %client.objectiveWeight;
   %task.targetObject = %objective.targetObjectId;

   //task location is the position of aiomarker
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

   //initialize other task vars
   %task.sendMsg = true;
   %task.sendMsgTime = 0;
   %task.paths = %objective.paths;

   %client.player.mVehicle = "";// needed if bot just hopped out a vehicle and it was not destroyed/removed yet
}

function AIBombingRun::assume(%task, %client)
{
   %task.setWeightFreq(20);
   %task.setMonitorFreq(20);

   %client.needEquipment = AINeedEquipment(%task.equipment, %client);
   %client.waitSpot = "-1";

   if (%task.mode $= "PassengerOnly")
   {
      if (%client.player.getArmorSize() !$= "Heavy")
         %client.needEquipment = false;
   }
   else if (!%client.needEquipment && %task.buyEquipmentSet !$= "")
   {
      %needArmor = AIMustUseRegularInvStation(%task.desiredEquipment, %client);
      %result = AIFindClosestInventory(%client, %needArmor);
      %closestInv = getWord(%result, 0);
      %closestDist = getWord(%result, 1);
      if (AINeedEquipment(%task.desiredEquipment, %client) && %closestInv > 0)
      {
         if (%closestDist < 100)
	    %client.needEquipment = true;
      }
   }

   %task.buyInvTime = getSimTime();
   %client.vsWaitTime = "";
   %client.waitTimeWasReset = false; // pilot has reached marker with waitTime

   if (Game.class $= "SiegeGame")
      %team = Game.offenseTeam == %client.team ? 1 : 2;
   else
      %team = %client.team;

   //find path to use
   %mx = getWordCount(%task.paths);
   echo("AIBombingRun::assume - # paths = " @ %mx);

   %random = mFloor(getRandom(1, %mx));
   %random--;
   %tg = getWord(%task.paths, %random);

   %task.group = nameToId("T" @ %team @ "BomberPath" @ %tg);
   %task.count = %task.group.getCount();
   %task.locationIndex = 0;

   %client.needVehicle = true;
   %task.shouldWait = false;

   //set up waitSpot
   %task.waitSpot = %task.location;
   for (%i = 0; %i < %task.count; %i++)
   {
      if (%task.group.getObject(%i).waitTime !$= "")
      {
         %task.waitSpot = %task.group.getObject(%i).position;
         %task.shouldWait = true;
         break;
      }
   }
   %client.waitSpot = %task.waitSpot;
}

function AIBombingRun::retire(%task, %client)
{
   if (aiClientIsAlive(%client))
   {
      %client.needVehicle = false;
      %client.clearStep();
      if(%client.player.isMounted())
         AIDisembarkVehicle(%client);
   }
}

function AIBombingRun::weight(%task, %client)
{
   %task.baseWeight = %client.objectiveWeight;
   %task.setWeight(%task.baseWeight);
}

function AIBombingRun::monitor(%task, %client)
{
   //first, buy equipment
   if (%client.needEquipment)
   {
      %task.setMonitorFreq(5);
      if (%task.equipment !$= "")
         %equipmentList = %task.equipment;
      else
         %equipmentList = %task.desiredEquipment;
      %result = AIBuyInventory(%client, %equipmentList, %task.buyEquipmentSet, %task.buyInvTime);
      if (%result $= "InProgress")
         return;
      else if (%result $= "Finished")
      {
         %task.setMonitorFreq(20);
	 %client.needEquipment = false;
      }
      else if (%result $= "Failed")
      {
         //heavies can't buy if no inventory stations exist
         if (%client.player.getArmorSize() $= "Heavy")
         {
            if (%task == %client.objectiveTask)
	         {
	            AIUnassignClient(%client);
	            Game.AIChooseGameObjective(%client);
               return;
	         }
         }
         else
         {
            %task.setMonitorFreq(20);
            %client.needEquipment = false;
         }
      }
   }
   %task.buyInvTime = getSimTime();

   //chat - send the message
   if (%task.sendMsg)
   {
      if (%task.sendMsgTime == 0)
         %task.sendMsgTime = getSimTime();
      else if (getSimTime() - %task.sendMsgTime > 7000)
      {
         %task.sendMsg = false;
         if (%client.isAIControlled())
	 {
	    if (%task.chat !$= "")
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
   }

   if (%client.needVehicle)
   {
      %task.shouldWaitTime = getSimTime();

      if (%client.player.getArmorSize() $= "Heavy")
      {
         %task.baseWeight = %client.objectiveWeight;
         %task.equipment = "Medium";
         %task.buyEquipmentSet = "MediumMissileSet";
         %client.needEquipment = true;
         return;
      }

      %blockName = BomberFlyer;

      //check to see if we can steal a ride
      %abV = aiSearchForRide(%client, %blockName, %task.location, 250, %task.mode);

      if (%abV <= 0 && %task.mode !$= "NoBuy" && %task.mode !$= "PassengerOnly")
      {
         %clVs = AIFindClosestVStation(%client, %task.location);
         if (%clVs > 0)
         {
            %closestVs = getWord(%clVs, 0);
            %closestVsDist = getWord(%clVs, 1);
         }
         if (%closestVs > 0 && %closestVsDist < 300 && !isObject(%client.player.mVehicle))
         {
            if (%client.player.getArmorSize() !$= "Heavy")
            {
               %task.setMonitorFreq(9);
               %buyResult = aiBuyVehicle(%blockName, %client, %closestVs);
            }
            else
            {
               %task.baseWeight = %client.objectiveWeight;
               %task.equipment = "Medium";
               %task.buyEquipmentSet = "MediumMissileSet";
               %client.needEquipment = true;
               return;
            }

            if (%buyResult $= "InProgress")
            {
               %task.shouldWaitTime = getSimTime();
               return;
            }
            else if (%buyResult $= "Finished")
            {
               // Handled in Armor::AIonMount
            }
            else if (%buyResult $= "Failed")
            {
               echo("AIBombingRunMonitor buyResult = FAILED " @ gettaggedString(%client.name));

               if (%task == %client.objectiveTask)
	       {
	          AIUnassignClient(%client);
	          Game.AIChooseGameObjective(%client);
                  return;
	       }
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
      else if (%abV > 0)
      {
         %client.pilotVehicle = true; // allow AI to mount pilot seat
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
            %client.stepMove(getWords(%abv.getTransform(), 0, 2), 0.25, $AIModeMountVehicle);

         return;
      }
      else
      {
         error("AIBombingRun::monitor - BIG FAILURE unassigning " @ getTaggedString(%client.name));
         %client.needVehicle = false;
      }
   }

   if (%client.player.isMounted() && isObject(%client.player.mVehicle))
   {
      %task.setMonitorFreq(20);

      %vehicle = %client.vehicleMounted;
      %mySpd = VectorLen(%vehicle.getVelocity());
      %vehicleDb = %vehicle.getDataBlock();
      %skill = %client.getSkillLevel();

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
   		 error("AIBombingRun::monitor - task time is up so un-assign" @ getTaggedString(%client.name));
   	     %task.locationIndex = %task.count - 1;
   	     AIDisembarkVehicle(%client);
   		}
      }

      if (%vehicleDb.getName() !$= "BomberFlyer")
      {
         error("AIBombingRun::monitor - oops we got in wrong vehicle");
         AIDisembarkVehicle(%client);
      }

      %location = %task.group.getObject(%task.locationIndex).position;
      %speed = %task.group.getObject(%task.locationIndex).speed;
      if (%speed $= "")
         %speed = 1.0;

      %myPos = %vehicle.getWorldBoxCenter();
      %mask = $TypeMasks::TerrainObjectType | $TypeMasks::InteriorObjectType | $TypeMasks::ForceFieldObjectType;

      // FIXED: getWords resolves the legacy string concat appending bug
      %downVec = getWords(%myPos, 0, 1) SPC "0";

      %altSur = containerRayCast(%myPos, %downVec, %mask, 0);
      %altPos = posfromRayCast(%altSur);
      %terHt = getTerrainHeight(%altPos);
      %myAlt = getWord(%myPos, 2) - getWord(%altPos, 2);

      %myZLev = getWord(%myPos, 2);

      //---------------------------------------------------------------------------------- Avoidance ---
      InitContainerRadiusSearch(%myPos, 5.0, $TypeMasks::InteriorObjectType | $TypeMasks::TSStaticShapeObjectType);
      %avoid = containerSearchNext();

      // FIXED: Simplified float and stuck validation checks
      if (%mySpd < 0.1 && (%avoid || %mySpd == 0))
      {
         %vx = getWord(%myPos, 0);
         %vy = getWord(%myPos, 1);
         %vz = getWord(%myPos, 2);
         %vR = getWords(%vehicle.getTransform(), 3, 6);

         %client.setPilotPitchRange(-0.025, 0.025, 0.025);
         %client.setPilotDestination(%vx SPC %vy SPC %vz + 5, 1.0);
         %vehicle.setTransform(%vx SPC %vy SPC (%vz + 2) SPC %vR);

         %client.pressJet();

         error("AIBombingRun::monitor - We Are Stuck - " @ getTaggedString(%client.name));
         echo("AIBombingRun::monitor - Altitude = " @ %myAlt);
         echo("AIBombingRun::monitor - SPEED = " @ %mySpd);
         echo(" ");
      }
      //-------------------------------------------------------------------------------- End Avoidance ---

      if (%task.shouldWait)
      {
           if (%task.group.getObject(%task.locationIndex).waitTime !$= "")
           {
             // Reset pilot's wait time for passengers ONLY once
             if (!%client.waitTimeWasReset)
             {
                %task.shouldWaitTime = getSimTime();
                %client.waitTimeWasReset = true;
             }

             // 0 = empty, 1 = full
             for(%i = 0; %i < %vehicle.getDataBlock().numMountPoints; %i++)
             {
                %empty = false;
                if (!%vehicle.getMountNodeObject(%i))
                {
                   %empty = true;
                   break;
                }
             }

             // FIXED: Simplified wait timer condition layout
             %elapsedWaitTime = getSimTime() - %task.shouldWaitTime;
             if (!%empty || %elapsedWaitTime > %task.group.getObject(%task.locationIndex).waitTime)
             {
                %task.shouldWait = false;
             }
           }

         %client.setPilotPitchRange(-0.025, 0.025, 0.025);

         %mask = $TypeMasks::TerrainObjectType | $TypeMasks::InteriorObjectType | $TypeMasks::TSStaticShapeObjectType;
         %hasLOS = !containerRayCast(%myPos, %location, %mask, 0);

		%vehZ = getWord(%myPos, 2);
		%locZ = getWord(%location, 2);
		%altDiff = %locZ - %vehZ;
        %distToCurrMarker = VectorDist(%myPos, %location);

        %flyUpToWaitSpot = (%task.group.getObject(%task.locationIndex).waitTime !$= "" && %myAlt < 6 && (%distToCurrMarker > 18 || (%altDiff > 0.5 && %distToCurrMarker > 10)));
        %flyUpBeforeWait = (%task.locationIndex > 0 && %myAlt < 6 && %task.group.getObject(%task.locationIndex).waitTime $= "");

         if (!%hasLOS || %altDiff > 4 || %flyUpToWaitSpot || %flyUpBeforeWait)
         {
             %client.setPilotDestination(%location, 0.1);
             if (!((%myZLev - getWord(%location, 2)) > 25))
             {
                applyKickBomberHavoc(%vehicle, "up", 2, true);
             }
         }
         else if (%distToCurrMarker < 10)
         {
            if(%task.group.getObject(%task.locationIndex).waitTime $= "")
            {
                if (%task.locationIndex == 0)
                {
                    %client.setPilotDestination(%location, 0.1);
                }
                else
                {
                    %client.setPilotDestination(%location, 0.125);
                }

				if ((%task.count - 1) > %task.locationIndex)
				{
					%task.locationIndex++;
				}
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
               if (%mySpd > 2)
               {
                  stopBomberHavoc(%vehicle, %mySpd * 2, 8);
               }

               %client.setPilotDestination(%location, 0); //stop and wait
            }
         }
         else if (%distToCurrMarker < 28)
         {
             if(%task.group.getObject(%task.locationIndex).waitTime !$= "")
             {
                %client.setPilotDestination(%location, 0.07);
             }
             else
             {
                if (%task.locationIndex == 0)
                {
                    %client.setPilotDestination(%location, 0.125);
                }
                else
                {
                    %client.setPilotDestination(%location, 0.15);
                }
             }
         }
         else if (%distToCurrMarker < 40)
         {
             %client.setPilotDestination(%location, 0.2);
         }
         else if (%distToCurrMarker < 50)
         {
             %client.setPilotDestination(%location, 0.3);
         }
         else
         {
	    	%client.setPilotDestination(%location, 0.4);
	     }
      }
      else
      {
         %client.setPilotPitchRange(-0.005, 0.005, 0.0025);

   	 if (VectorDist(%location, %client.vehicleMounted.position) < 50)
   	 {
         if ((%task.count - 1) > %task.locationIndex)
         {
            %task.locationIndex++;
         }
         else if (%vehicle.getMountNodeObject(1) > 0) // bombardier is active -> loop last two markers
         {
            %task.locationIndex--;
         }
   	     else
               {
                  if (%task == %client.objectiveTask)
                  {
                     if (%client.vehicleMounted)
                     {
                        AIDisembarkVehicle(%client);
                        %client.stepMove(%location, 0.25);
                        return;
                     }
                  }
               }
         }
         // ------------------ FLIGHT CONTROL -----------------
         else
         {
            %transform = %vehicle.getTransform();
            %x = firstWord(%transform);
            %y = getWord(%transform, 1);
            %z = getWord(%transform, 2);

            %point = MatrixMulVector("0 0 0 " @ getWords(%vehicle.getTransform(), 3, 6), "0 1 0");
            %point = VectorNormalize(%point);
            %factor = (100 + %mySpd);
            %checkPoint = VectorAdd(%myPos, VectorScale(%point, %factor));

            %mask = $TypeMasks::TerrainObjectType | $TypeMasks::InteriorObjectType | $TypeMasks::TSStaticShapeObjectType;
            %hasLOS = !containerRayCast(%myPos, %location, %mask, 0);

            if (!%hasLOS)
            {
               %client.setPilotPitchRange(-0.006, 0.003, 0.0025);
               %client.setPilotDestination(%x SPC %y SPC (%z + 10), 1.0);
            }
            else if ((%myZLev + 40) < getWord(%location, 2))
            {
               %client.setPilotPitchRange(-0.006, 0.003, 0.0025);
               %client.setPilotAim(%location);
               %client.setPilotDestination(%x SPC %y SPC (getWord(%location, 2) + 10), 1.0);
            }
            else
            {
               %dif = (getWord(%checkPoint, 2) - getWord(%location, 2));

               if (%dif < -25)
                  applyKick(%vehicle, "down", 0.5, true);
               else if (%dif < -15)
                  %client.setPilotPitchRange(-0.01, 0.001, 0.05);
               else if (%dif < -5)
                  %client.setPilotPitchRange(-0.007, 0.002, 0.005);
               else if (%dif > 25)
                  applyKick(%vehicle, "up", 0.5, true);
               else if (%dif > 15)
                  %client.setPilotPitchRange(-0.0, 0.001, 0.025);
               else if (%dif > 5)
                  %client.setPilotPitchRange(-0.001, 0.005, 0.015);
               else
                  %client.setPilotPitchRange(-0.005, 0.0025, 0.0025);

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
