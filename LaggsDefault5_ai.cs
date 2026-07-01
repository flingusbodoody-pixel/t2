//-----------------------------------//
//        AI SCRIPT FUNCTIONS        //
//-----------------------------------//

//first, exec the supporting scripts
exec("scripts/LaggsDefault5_aiDefaultTasks.cs");
exec("scripts/LaggsDefault5_aiObjectives.cs");

exec("scripts/LaggsDefault5_aiInventory.cs");
exec("scripts/LaggsDefault5_aiChat.cs");
exec("scripts/LaggsDefault5_aiObjectiveBuilder.cs");
exec("scripts/LaggsDefault5_serverTasks.cs");
exec("scripts/LaggsDefault5_aiVehicle.cs");//new file - Lagg... 9-30-2003

$AIWantsRespond = -1; //when this has an ID of a client bot then a bot wants to respond, so we won't get a random bot to start chatting
$AIChatSubject = -1; //if this is something there is a chance a bot will respond to this subject, uses array $RandChatSubject
$AIResponsePos = -1; //the bot will take a response from the array with this value, uses array $RandChatResponse
$AIResponseRespPos = -1; //the bot will respond to a response with this value, uses array $RandChatResponseResp

$AIModeStop = 0;
$AIModeWalk = 1;
$AIModeGainHeight = 2;
$AIModeExpress = 3;
$AIModeMountVehicle = 4;

//these will use more CPU power, disable them if needed - Roberto
$AISuperChaseSpeed = $Host::Bot_Chaser_Boost_Active; //Flag returning bots will chase enemy flag carriers at much higher speeds

//Only enable one of these two: AIDiscJump, AIFastCappers. Not both. You can disable both if you want too. I recommend leaving AIFastCappers enabled.
$AIDiscJump = false; //AI will disc jump if he won't die when he has the enemy flag. Don't enable this, it's not very useful and it was one of the first things I scripted in t2, not very well implemented.
$AIFastCappers = $Host::Bot_Capper_Boost_Active; //AI will follow paths to our base after we grabbed the flag with high speed

//In CTF, when a gen is destroyed, AIGenDisabledCount will be set to the number of deploy objectives with the GenDefend field set to true. 
//Add the variable $GenDefendDeployables in every mission, set it to the number of deployable objectives with the mode GenDefend that you put in the mission.
//Bots will deploy objectives after a gen was destroyed until their number of GenDefend objectives have been completed. 
//After they deployed all the GenDefend stuff they will not deploy those objectives again until the gen is destroyed again.
//This helps shift the focus to the gen in CTF only if it's really needed. - Roberto

//when a gen's destroyed this will be set to the number of GenDefend AIO deployables, AI will deploy GenDefend objectives until this is 0
$AIGenDisabledCount[1] = 0; //team 1
$AIGenDisabledCount[2] = 0; //team 2

//usually a CTF map has 2 gens per team, this will make defend objectives for gens have +500 weight if gets get destroyed 8 times or more (basically 4 heavy attacks)
$AIGenTotalDestroyed[1] = 0;
$AIGenTotalDestroyed[2] = 0;

//the team with most humans in it, used so that bots in this team will care less about deploying turrets if they're winning
$AIHumansInTeam[1] = 0; //team 1
$AIHumansInTeam[2] = 0; //team 2

$AIDefenderWeightModifier[1] = -200; //team 1
$AIDefenderWeightModifier[2] = -200; //team 2

//this will tell bots when to have high weight for defending their generators, after how many gens destroyed in their team
if (MissionGroup.AI_GensDestStartDefending !$= "")
{
	$AIDefendGenStart = MissionGroup.AI_GensDestStartDefending; 	
	error("-AI TACTICS- AIDefendGenStart is set to " @ $AIDefendGenStart @ " from the .mis file.");
}
else
{
	$AIDefendGenStart = 8; //default of 8 if not defined
	error("-AI TACTICS- AIDefendGenStart is set to the default of 8. The .mis file doesn't have a value.");
}


//added some variables here... - roberto
//emergency objectives are used when we are losing, they will be activated one by one as necessary
$emergencyTurretMissile[1] = 0; //X weight will be added to missile objectives 
$emergencyTurretMissile[2] = 0; //
$emergencyFlagDefender[1] = false; //heavy shield flag defender, last resort
$emergencyFlagDefender[2] = false; 
$AITeamLosing[1] = true; //AITeamLosing must be true to deploy cameras. A losing team will start deploying Cameras if they're not a GenDefend objective.
$AITeamLosing[2] = true; 


//these varibles should be customized for each specific mission to enhance game play
//these are generic settings for lazy ai coders (like me) - Lagg...
//don't use these variables anymore, bots now wait depending on the waitTime datafield in a marker 
$aiVehicleWaitTime = 45000;// - time (ms) ai bomber/havoc pilot waits for passengers
$aiNeedARideTaskTime = 300000;// - max time (ms) ai will pilot a bomber/tank without a gunner, or a havoc
$aiMPBSelfDestructTime = 300000;// - max time (ms) ai will pilot a MPB else BOOM! (a safety)
$aiBomberTankMaxTime = 525000;// - max time ai will pilot a bomber/tank with a gunner in CTF else eject from vehicle (a safety), default 8 min and 45 secs

$AIClientLOSTimeout = 10000;	//how long a client has to remain out of sight of the bot
				//before the bot "can't see" the client anymore...

$AIClientMinLOSTime = 8000;	//how long a bot will search for a client - was 10000 - Lagg...

//------------------------------------------------------------------------------------------------
//Objective weights - level 1

$AIWeightCapFlag[1]           = 5000;	//range 5100 to 5320
$AIWeightKillFlagCarrier[1]   = 4800;	//range 4800 to 5120
$AIWeightReturnFlag[1]        = 5001;	//range 5101 to 5321
$AIWeightDefendFlag[1]        = 3900;	//range 4000 to 4220
$AIWeightGrabFlag[1]          = 3850;	//range 3950 to 4170

$AIWeightDefendFlipFlop[1]	= 3900;  //range 4000 to 4220
$AIWeightCaptureFlipFlop[1]	= 3850;  //range 3850 to 4170

$AIWeightAttackGenerator[1]   = 3100;	//range 3200 to 3520 
$AIWeightRepairGenerator[1]   = 3200;	//range 3300 to 3620//was 3200 - Lagg...
$AIWeightDefendGenerator[1]   = 3100;	//range 3200 to 3420

$AIWeightMortarTurret[1]      = 3400;	//range 3500 to 3600
$AIWeightLazeObject[1]        = 3200;  //range 3300 to 3400
$AIWeightRepairTurret[1]      = 3100;  //range 3200 to 3420

$AIWeightMissileTurret[1]     = 3300;	//range 3400 to 3500 added - Lagg...

$AIWeightAttackInventory[1]   = 3100;	//range 2800 to 2920//was 2900 - Lagg...
$AIWeightRepairInventory[1]   = 3050;	//range 2800 to 2920//was 2900 - Lagg...

$AIWeightEscortOffense[1]     = 2900;  //range 2800 to 2920 
$AIWeightEscortCapper[1]      = 3250;	//range 3350 to 3470//was 3250 - Lagg...

//used to allow a bot to finish tasks once started.
$AIWeightContinueDeploying		= 4250;
$AIWeightContinueRepairing		= 4250;

//Objective weights from human
$AIWeightHumanIssuedCommand		= 5050;//was 4450 - Lagg...
$AIWeightHumanIssuedEscort		= 5025;//was 4425 - Lagg...

//Objective weights - level 2
$AIWeightCapFlag[2]           =    0;	//only one person can ever cap a flag
$AIWeightKillFlagCarrier[2]   = 4800;	//range 4800 to 5020
$AIWeightReturnFlag[2]        = 4100;	//range 4200 to 4320
$AIWeightDefendFlag[2]        = 2100;	//range 2100 to 2220
$AIWeightGrabFlag[2]          = 2000;	//range 2100 to 2220

$AIWeightDefendFlipFlop[2]		= 2000;  //range 2100 to 2220
$AIWeightDefendFlipFlop[3]		= 1500;  //range 1600 to 1720
$AIWeightDefendFlipFlop[4]		= 1000;  //range 1100 to 1220

$AIWeightAttackGenerator[2]   = 1600;	//range 1700 to 1920 
$AIWeightRepairGenerator[2]   = 1600;	//range 1700 to 1920
$AIWeightDefendGenerator[2]   = 1500;	//range 1600 to 1720

$AIWeightAttackInventory[2]   = 1400;	//range 1500 to 1720 
$AIWeightRepairInventory[2]   = 1400;	//range 1500 to 1720

//$AIWeightMortarTurret[2]      =    0;	//range 1100 to 1320//was 1000 changed to fix consol spam - Lagg...
//$AIWeightLazeObject[2]        =    0;  //no need to have more than one targetter
$AIWeightRepairTurret[2]      = 1000;  //range 1100 to 1320

$AIWeightEscortOffense[2]     = 2900;  //range 3300 to 3420 
$AIWeightEscortCapper[2]      = 3200;  //range 3100 to 3220 //was 3000 - Lagg...

//--------------------------------------------------------------------------------------------------------------

function AIInit()
{
   AISlicerInit();

   //this cause problems in siege game so don't bother with it - Lagg... 5-20-2004
   if (Game.class !$= "SiegeGame")
      installNavThreats();

   NavDetectForceFields();
   //ShowFPS();

	//enable the use of grenades
	$AIDisableGrenades = false;
	$AIDisableChat = false;
										
	//create the "objective delete set"
	if(nameToId("AIBombLocationSet") <= 0)
	{
		$AIBombLocationSet = new SimSet("AIBombLocationSet");
      MissionCleanup.add($AIBombLocationSet);
	}

	//create the Inventory group
	if(nameToId("AIStationInventorySet") <= 0)
	{
		$AIInvStationSet = new SimSet("AIStationInventorySet");
      MissionCleanup.add($AIInvStationSet);
	}

	//create the Item group
	if (nameToId("AIItemSet") <= 0)
	{
		$AIItemSet = new SimSet("AIItemSet");
      MissionCleanup.add($AIItemSet);
	}

	//create the Grenade group
	if (nameToId("AIGrenadeSet") <= 0)
	{
		$AIGrenadeSet = new SimSet("AIGrenadeSet");
      MissionCleanup.add($AIGrenadeSet);
	}

	//create the weapon group
	if (nameToId("AIWeaponSet") <= 0)
	{
		$AIWeaponSet = new SimSet("AIWeaponSet");
      MissionCleanup.add($AIWeaponSet);
	}

	//create the deployed turret group
	if (nameToID("AIRemoteTurretSet") <= 0)
	{
		$AIRemoteTurretSet = new SimSet("AIRemoteTurretSet");
      MissionCleanup.add($AIRemoteTurretSet);
	}

	//create the deployed Mine group
	if (nameToID("AIDeployedMineSet") <= 0)
	{
		$AIDeployedMineSet = new SimSet("AIDeployedMineSet");
      MissionCleanup.add($AIDeployedMineSet);
	}

	//create the deployed vehicle group
	if (nameToID("AIVehicleSet") <= 0)
	{
		$AIVehicleSet = new SimSet("AIVehicleSet");
      MissionCleanup.add($AIVehicleSet);
	}

        //create the station vehicle group ------------------------------------------------- added Lagg... 8-19-2003
	if (nameToID("AIVehiclePadSet") <= 0)
	{
		$AIVehiclePadSet = new SimSet("AIVehiclePadSet");
      MissionCleanup.add($AIVehiclePadSet);
	}

        //create the mpb teleport group -------------------------------------------------------- added Lagg... 10-1-2003
	if (nameToID("AIMPBTeleportSet") <= 0)
	{
		$AIMPBTeleportSet = new SimSet("AIMPBTeleportSet");
      MissionCleanup.add($AIMPBTeleportSet);
	}

        //create the Vehicle target group -------------------------------------------------- added Lagg... 1-5-2004
	if (nameToID("AIVehTargSet") <= 0)
	{
		$AIVehTargSet = new SimSet("AIVehTargSet");
      MissionCleanup.add(AIVehTargSet);
	}

        //create the teleport group -------------------------------------------------------- added Lagg... 7-4-2004
	if (nameToID("AITeleportSet") <= 0)
	{
		$AITeleportSet = new SimSet("AITeleportSet");
      MissionCleanup.add($AITeleportSet);
	}

   %missionGroupFolder = nameToID("MissionGroup");
   %missionGroupFolder.AIMissionInit();

   //lets check the cleanup group for spawned vehicles,
   //this works with AiMissionInit below --------------------------------------------------- added Lagg... 8-19-2003

   error("AiInit - MissionCleanup simgroup - Lagg...");
   %cleanupGroupFolder = nameToID("MissionCleanup");
   %cleanupGroupFolder.AIMissionInit();
}

// this is called at mission load by the specific game type
// fixed grouped objectives for dif game types - Lagg... 9-6-2003 ZOD 4-1-2004
function AIInitObjectives(%team, %game)
{
   %group = nameToID("MissionGroup/Teams/team" @ %team @ "/AIObjectives");
   if(%group < 0)
      return; // opps, there is no Objectives set for this team.
   
   // add the grouped objectives to the teams Q
   %count = %group.getCount();
   for (%i = 0; %i < %count; %i++)
   {
      %objective = %group.getObject(%i);
      if (%objective.getClassName() !$= "AIObjective")
      {
         %grpCount = %objective.getCount();
         for (%j = 0; %j < %grpCount; %j++)
         {
            %grpObj = %objective.getObject(%j);
            if (%grpObj.gameType $= "" || %grpObj.gameType $= "all")
               %objType = "";
            else
            {
               // ZOD: This object may be present in more then one gametype, must check for each
               %found = 0;
               for(%k = 0; (%type = getWord(%grpObj.gameType, %k)) !$= ""; %k++)
               {
                  if(%type $= $CurrentMissionType)
                     %found = 1;
               }
               if(%found)
                  %objType = ""; // It is the current gametype, set it to NULL so its added to Objective Q
               else
                  %objType = %grpObj.gameType @ "Game"; // Its not the current gametype, do not add to Objective Q
            }

            if (%objType $= "" || %objType $= %game.class)
            {
               %grpObj.group = %objective;
               $ObjectiveQ[%team].add(%grpObj);
            }
         }
      }
   }

   // add the non-grouped objectives to the teams Q
   %count = %group.getCount();
   for(%i = 0; %i < %count; %i++)
   {
      %objective = %group.getObject(%i);

      //if the objective is not an "AIObjective", assume it's a group and continue
      if (%objective.getClassName() !$= "AIObjective")
         continue;

      if (%objective.gameType $= "" || %objective.gameType $= "all")
         %objectiveType = "";
      else
      {
         // ZOD: This object may be present in more then one gametype, must check for each
         %found = 0;
         for(%j = 0; (%typei = getWord(%objective.gameType, %j)) !$= ""; %j++)
         {
            if(%typei $= $CurrentMissionType)
               %found = 1;
         }
         if(%found)
            %objectiveType = ""; // It is the current gametype, set it to NULL so its added to Objective Q
         else
            %objectiveType = %objective.gameType @ "Game"; // Its not the current gametype, do not add to Objective Q
      }
      
      if (%objectiveType $= "" || %objectiveType $= %game.class)
      {
         %objective.group = "";
         $ObjectiveQ[%team].add(%objective);
      }
   }

   // initialize the objectives
   %count = $ObjectiveQ[%team].getCount();
   for(%i = 0; %i < %count; %i++)
   {
      %objective = $ObjectiveQ[%team].getObject(%i);

      //clear out any dynamic fields
      %objective.clientLevel1 = "";
      %objective.clientLevel2 = "";
      %objective.clientLevel3 = "";
      %objective.isInvalid = false;
      %objective.repairObjective = "";

      //set the location, if required
      if (%objective.position !$= "0 0 0")
         %objective.location = %objective.position;

      // find targeted object ID's
      if(%objective.targetObject !$= "")
         %objective.targetObjectId = NameToId(%objective.targetObject);
      else
	 %objective.targetObjectId = -1;
   
      if(%objective.targetClientObject !$= "")
         %objective.targetClientId = NameToId(%objective.targetClient);
      else
	 %objective.targetClientId = -1;

      if (%objective.position $= "0 0 0")
      {
         if (%objective.location $= "0 0 0")
         {
            if (%objective.targetObjectId > 0)
               %objective.position = %objective.targetObjectId.position;
         }
         else
            %objective.position = %objective.location;
      }
   }
   //finally, sort the objectiveQ
   $ObjectiveQ[%team].sortByWeight();
}

//This function is designed to clear out the objective Q's, and clear the task lists from all the AIs
function AIMissionEnd()
{
   //disable the AI system
   AISystemEnabled(false);

   $AIGenDisabledCount[0] = 0; //team 1
   $AIGenDisabledCount[1] = 0; //team 2
   $AIGenTotalDestroyed[1] = 0;
   $AIGenTotalDestroyed[2] = 0;
   $AIHumansInTeam[1] = 0; 
   $AIHumansInTeam[2] = 0; 
   $AIDefenderWeightModifier[1] = -200; //team 1
   $AIDefenderWeightModifier[2] = -200; //team 2
   $AITeamLosing[1] = true; //AITeamLosing must be true to deploy cameras. A losing team will start deploying Cameras if they're not a GenDefend objective.
   $AITeamLosing[2] = true; 

   //loop through the client list, and clear the tasks of each bot
   %count = ClientGroup.getCount();
   for (%i = 0; %i < %count; %i++)
   {
      %client = ClientGroup.getObject(%i);
      if (%client.isAIControlled())
      {
	 //cancel the respawn thread and the objective thread...
         cancel(%client.respawnThread);
         cancel(%client.objectiveThread);

         //reset the clients tasks, variables, etc...
	 AIUnassignClient(%client);
         %client.stop();
	 %client.clearTasks();
         %client.clearStep();
         %client.lastDamageClient = -1;
         %client.lastDamageTurret = -1;
         %client.shouldEngage = -1;
         %client.setEngageTarget(-1);
         %client.setTargetObject(-1);
         %client.engageRemeq = -1;//added - Lagg...
         %client.engageVehicle = -1;//added - Lagg...
         //%client.pickUpItem = -1;//added - Lagg...
         %client.justBought = false;//added vehicleStation tag - Lagg...
         %client.mountVehicle = -1;//added mount vehicle tag - Lagg... 5-19-2005
         %client.inWater = false;//--------- added the inWater tag - Lagg... 5-14-2005
	 %client.pilotVehicle = false;
         %client.defaultTasksAdded = false;
         %client.waitSpot = "";
         %client.isCloakerOrHeavy = false;
         %client.grabFlagDamagePercent = 0.35;
         %client.clearedFlag = false;

      //reset map record vars
      %client.diskMidairs = 0;
      %client.plasmaMidairs = 0;
      %client.blasterMidairs = 0;
      %client.sniperHeadshots = 0;
      %client.killingSpree = 0;
      %client.rabbitKills = 0;
         //-----------------------------------------------------------------------
   //reset the client zone taggs 
   %client.inBase = false;
   %client.inRoom = false;
   %client.inDanger = false;
   %client.inTower = false;

         //-----------------------------------------------------------------------
         //Added some variables - Roberto
         %client.divertPosition = ""; //if equal to something we are doing a Missile/Mortar/MortarSpam objective and we move to a DivertLocations marker - roberto
        %client.discJumpTimer = 100; //the reseted value, it will decrease when activated
        %client.discJumpTimerStarted = false; //we don't decrease the value now, reset
	      %client.chaseSpeedFar = 4.9;
	      %client.chaseSpeedVeryFar = 6.7;
	      %client.chaseSpeedMegaUltraFar = 7.2;
	      %client.chaseSpeedMarker = 7.35;
	      %client.runToBaseSpeed = 3.4;
        //when bots switch objectives and they were following a path, make them remember what path and spot they were at when they get back, -1 is no path/spot 
        %client.lastIndexPathToFlag = -1;
        %client.lastPathToFlag = -1;
        %client.lastIndexAttackPath = -1;
        %client.lastAttackPath = -1;
        %client.capperGrabbingFlag = false; //when this is true we ignore detecting turrets, mines, invs, or enemies and we just grab the flag 
        %client.waitTimeWasReset = false; //this will make the bot correctly wait at the marker with the waitTime datafield, shouldWaitTime will be reset when this is false 
 
		  %client.lastRecordedPos = "";
		  %client.stuckCount = 0;
		  %client.stuckCheckSchedule1 = -1;
		  %client.stuckCheckSchedule2 = -1;
		  %client.stuckCheckSchedule3 = -1;

      //reset map record vars
      %client.diskMidairs = 0;
      %client.plasmaMidairs = 0;
      %client.blasterMidairs = 0;
      %client.sniperHeadshots = 0;
      %client.killingSpree = 0;
      %client.rabbitKills = 0;

		 //do the nav graph cleanup
		 %client.missionCycleCleanup();
      }
   }

   //clear the objective Q's
   for (%i = 0; %i <= Game.numTeams; %i++)
   {
      if (isObject($ObjectiveQ[%i]))
      {
         $ObjectiveQ[%i].clear();
         $ObjectiveQ[%i].delete();
      }

      $ObjectiveQ[%i] = "";
   }

	//now delete all the sets used by the AI system...
	if (isObject($AIBombLocationSet))
   	$AIBombLocationSet.delete();
	$AIBombLocationSet = "";

	if (isObject($AIInvStationSet))
   	$AIInvStationSet.delete();
	$AIInvStationSet = "";

	if (isObject($AIItemSet))
   	$AIItemSet.delete();
	$AIItemSet = "";

	if (isObject($AIGrenadeSet))
   	$AIGrenadeSet.delete();
	$AIGrenadeSet = "";

	if (isObject($AIWeaponSet))
   	$AIWeaponSet.delete();
	$AIWeaponSet = "";

	if (isObject($AIRemoteTurretSet))
   	$AIRemoteTurretSet.delete();
	$AIRemoteTurretSet = "";

	if (isObject($AIDeployedMineSet))
   	$AIDeployedMineSet.delete();
	$AIDeployedMineSet = "";

	if (isObject($AIVehicleSet))
   	$AIVehicleSet.delete();
	$AIVehicleSet = "";

        //get rid of the aivehiclepadset as well ---------------------------------------------- added Lagg... 8-19-2003
        if (isObject($AIVehiclePadSet))
   	$AIVehiclePadSet.delete();
	$AIVehiclePadSet = "";

        //get rid of the aimpbteleportset as well ------------------------------------------------ added Lagg... 10-1-2003
        if (isObject($AIMPBTeleportSet))
   	$AIMPBTeleportSet.delete();
	$AIMPBTeleportSet = "";

        //get rid of the aivehtargetset as well ----------------------------------------------- added Lagg... 1-5-2004
        if (isObject($AIVehTargSet))
   	$AIVehTargSet.delete();
	$AIVehTargSet = "";

        //get rid of the aiteleportset as well ------------------------------------------------ added Lagg... 10-1-2003
        if (isObject($AITeleportSet))
   	$AITeleportSet.delete();
	$AITeleportSet = "";
}

//FUNCTIONS ON EACH OBJECT EXECUTED AT MISSION LOAD TIME
function SimGroup::AIMissionInit(%this)
{
   for(%i = 0; %i < %this.getCount(); %i++)
      %this.getObject(%i).AIMissionInit(%this);   
}

function GameBase::AIMissionInit(%this)
{
   %this.getDataBlock().AIMissionInit(%this);
}

function StationInventory::AIMissionInit(%data, %object)
{
   $AIInvStationSet.add(%object);
}

function SensorLargePulse::AIMissionInit(%data, %object)//added for ai in Flying vehicle functions - Lagg... 1-5-2004
{
   if (isObject($AIVehTargSet))
      $AIVehTargSet.add(%object);
}

function SensorMediumPulse::AIMissionInit(%data, %object)//added for ai in Flying vehicle functions - Lagg... 1-5-2004
{
   if (isObject($AIVehTargSet))
      $AIVehTargSet.add(%object);
}

function TurretBaseLarge::AIMissionInit(%data, %object)//added for ai in Flying vehicle functions - Lagg... 1-5-2004
{
   if (isObject($AIVehTargSet))
      $AIVehTargSet.add(%object);
}

function SolarPanel::AIMissionInit(%data, %object)//added for ai in Flying vehicle functions - Lagg... 1-5-2004
{
   if (isObject($AIVehTargSet))
      $AIVehTargSet.add(%object);
}

function Teleporter::AIMissionInit(%data, %object)//added for ai in Flying vehicle functions - Lagg... 1-5-2004
{
   if (isObject($AITeleportSet))
      $AITeleportSet.add(%object);
}


function Flag::AIMissionInit(%data, %object)
{
	if (%object.team >= 0)
		$AITeamFlag[%object.team] = %object;
}

function SimObject::AIMissionInit(%this)
{
	//this function is declared to prevent console error msg spam...
}

//new search added for vehicles pre-spawned at mission start -                        - Lagg... 9-18-2003
function VehicleData::AIMissionInit(%data, %object)
{
        $AIVehicleSet.add(%object);
}

function ItemData::AIMissionInit(%data, %object)
{
	$AIItemSet.add(%object);
}

function AIThrowObject(%object)
{
	$AIItemSet.add(%object);
}

function AIGrenadeThrown(%object)
{
	$AIGrenadeSet.add(%object);
}

function AIDeployObject(%client, %object)
{
	//first, set the object id on the client
	%client.lastDeployedObject = %object;

        //set the deployed with the same tag the client wears
        if (%client.inBase)
           %object.inBase = "1";

	//now see if it was a turret...
	%type = %object.getDataBlock().getName();
	if (%type $= "TurretDeployedFloorIndoor" || %type $= "TurretDeployedWallIndoor" ||
				%type $= "TurretDeployedCeilingIndoor" || %type $= "TurretDeployedOutdoor")
	{
		$AIRemoteTurretSet.add(%object);
	}
}

function AIDeployMine(%object)
{
	$AIDeployedMineSet.add(%object);
}

function AIVehicleMounted(%vehicle)
{
        //may not need this any more, added to $AIVehicleSet on vehicle creation - Lagg... 5-30-2004
        //will have to test furthur if still nessassary ***
	$AIVehicleSet.add(%vehicle);
}

function AICorpseAdded(%corpse)
{
   if (isObject(%corpse))
   {
      %corpse.isCorpse = true;
	   $AIItemSet.add(%corpse);
   }
}

//OTHER UTILITY FUNCTIONS

function AIConnection::onAIDrop(%client)
{
	//make sure we're trying to drop an AI
	if (!isObject(%client) || !%client.isAIControlled())
   {
		return;
   }

	if ($Host::MapRecords) { SaveMapRecords(); }

   if(isObject(Game))
   {
      Game.onClientLeaveGame(%client);
   }

   // make sure that tagged string of player name is not used
   if ( $CurrentMissionType $= "SinglePlayer" ) 
   {
      messageAllExcept(%client, -1, 'MsgClientDrop', "", getTaggedString(%client.name), %client);
   }
   else
   {
      messageAllExcept(%client, -1, 'MsgClientDrop', '\c1%1 has left the game.', getTaggedString(%client.name), %client);
   }

   if ( isObject( %client.camera ) )
   {
      %client.camera.delete();
   }

   // z0dd - ZOD, 6/19/02. Strip the hit sound tags
   removeTaggedString(%client.playerHitWav);
   removeTaggedString(%client.vehicleHitWav);

   removeTaggedString(%client.name);
   removeTaggedString(%client.voiceTag);
   removeTaggedString(%client.skin);
   freeClientTarget(%client);

	//clear the ai from any objectives, etc...
	AIUnassignClient(%client);
	%client.clearTasks();
	%client.clearStep();
	%client.defaultTasksAdded = false;

	//kill the player, which should cause the Game object to perform whatever cleanup is required.
   if (isObject(%client.player))
   {
      %client.player.scriptKill(0);
   }

   $HostGamePlayerCount = ClientGroup.getCount() - 1;


    //determine bot count:
   $GameBotCount = 0;
   %humanCount = 0;

   for (%i = 0; %i < ClientGroup.getCount(); %i++)
   {
      %cl = ClientGroup.getObject(%i);

      if (%cl.isAiControlled())
      {
         $GameBotCount++;
      }
      else
      {
         %humanCount++;
      }
   }

   //the  bot didn't actually decrease the size of the clientgroup yet, so we need to remove a looped client - roberto
   if ($GameBotCount > 0)
   {
      $GameBotCount--;
      $HostGameBotCount--;
   }

   if ($Host::RebalanceTeamBots)
   {
         AIRebalanceTeamBots(Game, %client);
   }

	//do the nav graph cleanup
	%client.missionCycleCleanup();
}

function AIConnection::endMission(%client)
{
	//cancel the respawn thread, and spawn them manually
	cancel(%client.respawnThread);
        cancel(%client.objectiveThread);
}

function AIConnection::startMission(%client)
{
	//assign the team
	if (%client.team <= 0)
	   Game.assignClientTeam(%client);

	//set the client's sensor group...
   setTargetSensorGroup( %client.target, %client.team );
   %client.setSensorGroup( %client.team );

	//sends a message so everyone know the bot is in the game...
	Game.AIHasJoined(%client);
   %client.matchStartReady = true;

	//spawn the bot...
	onAIRespawn(%client);
}

function AIConnection::onAIConnect(%client, %name, %team, %skill, %offense, %voice, %voicePitch)
{
   %skill = %client.getSkillLevel();
   %name = AIGenerateRandomName();
  %client.randomNameIndex = $nameIndex; //we use this so we easily know this AI's name outside this script

  %client.lastRecordedPos = "";
  %client.stuckCount = 0;
  %client.stuckCheckSchedule1 = -1;
  %client.stuckCheckSchedule2 = -1;
  %client.stuckCheckSchedule3 = -1;

   //reset map record vars
   %client.diskMidairs = 0;
   %client.plasmaMidairs = 0;
   %client.blasterMidairs = 0;
   %client.sniperHeadshots = 0;
   %client.killingSpree = 0;
   %client.rabbitKills = 0;

   // Sex/Race defaults
   %client.race = getRandom(1) ? "Human" : "Bioderm";

   if(%client.race $= "Human")
        %client.sex = getRandom(1) ? "Male" : "Female";
   else
        %client.sex = "Male";
        
   %client.armor = getRandom(1) ? "Light" : "Medium";

   //setup the voice and voicePitch
   if(%client.race $= "Human" && %client.sex $= "Male")
        %voice = getRandom(1) ? "Bot1" : "Male"@getRandom(1,5);
   else if(%client.race $= "Human" && %client.sex $= "Female")
        %voice = "Fem"@getRandom(1,5);
   else
        %voice = "Derm"@getRandom(1,3);

   %voicePitch = 1 - ((getRandom(20) - 10)/100);

  %client.name = addTaggedString("\cp\c9" @ %name @ "\co");
  %client.nameBase = %name;

  //Make players use their real voice, race, gender
  switch$ ($RandomBotGenName[$nameIndex])
  {
    case "Sami-FIN":
    %voice = "Male2";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Human";
    case "high5slayer":
    %voice = "Male1";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Human";
    case "Halo 2":
    %voice = "Fem1";
    %voicePitch = 1.15;
    %client.sex = "Female";
    %client.race = "Human";
    case "Silent Eagle":
    %voice = "Bot1";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Human";
    case "Donald Trump":
    %voice = "Male2";
    %voicePitch = 0.85;
    %client.sex = "Male";
    %client.race = "Human";
    case "JesusChrist":
    %voice = "Bot1";
    %voicePitch = 0.85;
    %client.sex = "Male";
    %client.race = "Human";
    case "CoorsLightMan":
    %voice = "Male1";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Human";
    case "2SmOkeD":
    %voice = "Male5";
    %voicePitch = 0.85;
    %client.sex = "Male";
    %client.race = "Bioderm";
    case "Faeywin":
    %voice = "Fem1";
    %voicePitch = 1.0;
    %client.sex = "Female";
    %client.race = "Human";
    case "Infernus":
    %voice = "Derm3";
    %voicePitch = 1.15;
    %client.sex = "Male";
    %client.race = "Bioderm";
    case "-=Hot|Ice=-": 
    %voice = "Fem1";
    %voicePitch = 1.25;
    %client.sex = "Female";
    %client.race = "Human";
    case "huntergirl10":  
    %voice = "Fem1";
    %voicePitch = 1.2;
    %client.sex = "Female";
    %client.race = "Human";
    case "au66yrOldFart":
    %voice = "Derm1";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Bioderm";
    case "ElKapitan":
    %voice = "Fem1";
    %voicePitch = 1.15;
    %client.sex = "Female";
    %client.race = "Human";
    case "DRDigitalSr":
    %voice = "Male5";
    %voicePitch = 0.85;
    %client.sex = "Male";
    %client.race = "Human";
    case "Zergon MA":
    %voice = "Male5";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Human";
    case "ChocoTaco":
    %voice = "Male1";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Human";
    case "Sylock":
    %voice = "Fem1";
    %voicePitch = 1.0;
    %client.sex = "Female";
    %client.race = "Human";
    case "ADiDaSWaRRiOR":
    %voice = "Derm2";
    %voicePitch = 1.15;
    %client.sex = "Male";
    %client.race = "Bioderm";
    case "Blakhart":
    %voice = "Male1";
    %voicePitch = 1.0;
    %client.sex = "Male";
    %client.race = "Human";
  }

   %client.voicePitch = %voicePitch;
   %client.voice = %voice;
   %client.voiceTag = addTaggedString(%voice);

   if(%voice $= "Bot1")
   {
      %skin = %client.team == 1 ? "basebot" : "basebbot";
   }
   else if(%client.race $= "Human")
   {
      %skin = %client.team == 1 ? "beagle" : "swolf";
   }
   else
   {
      %skin = %client.team == 1 ? "base" : "baseb";
   }

  //assign the skill
  %client.setSkillLevel(%skill);

   echo(%client.name);
   echo("CADD: " @ %client @ " " @ %client.getAddress());
   $HostGamePlayerCount++;
   
   //set the initial team - Game.assignClientTeam() should be called later on...
   %client.team = %team;

   //setup the target for use with the sensor net, etc...
   %client.target = allocClientTarget(%client, %client.name, %client.skin, %client.voiceTag, '_ClientConnection', 0, 0, %client.voicePitch);
   
   //i need to send a "silent" version of this for single player but still use the callback  -jr`
   if($currentMissionType $= "SinglePlayer")
   {
      messageAllExcept(%client, -1, 'MsgClientJoin', "", %name, %client, %client.target, true);
   }
   else
   {
      messageAllExcept(%client, -1, 'MsgClientJoin', '\c1%1 joined the game.', %name, %client, %client.target, true);
      if ($RandomBotGenName[$nameIndex] $= "Zergon MA")
      {
             messageAllExcept(%client, -1, '-ATTENTION- Zergon has joined the game...', %name, %client, %client.target, true);
      }
   }
   
   //assign the affinity
   %client.offense = getRandom(1) == 1 ? true : false;
    
   //clear any flags
   %client.stop(); // this will clear the players move state
   %client.clearStep();
   %client.lastDamageClient = -1;
   %client.lastDamageTurret = -1;
   %client.setEngageTarget(-1);
   %client.setTargetObject(-1);
   %client.engageRemeq = -1;//added - Lagg...
   %client.pickUpItem = -1;//added - Lagg...
   %client.engageVehicle = -1;//added - Lagg...
   %client.justBought = false;//added vehicleStation tag - Lagg...
   %client.inWater = false;//--------- added the inWater tag - Lagg... 5-14-2005
   %client.mountVehicle = -1;//added mount vehicle tag - Lagg... 5-19-2005
   %client.pilotVehicle = false;
   %client.objective = "";
   %client.waitSpot = "";
   %client.isCloakerOrHeavy = false;
   %client.grabFlagDamagePercent = 0.35;
   %client.clearedFlag = false;

   //reset the client zone taggs 
   %client.inBase = false;
   %client.inRoom = false;
   %client.inDanger = false;
   %client.inTower = false;

   %client.divertposition = ""; //if equal to something we are doing a Missile/Mortar/MortarSpam objective and we move to a DivertLocations marker - roberto
    %client.discJumpTimer = 100; //the reseted value, it will decrease when activated
    %client.discJumpTimerStarted = false; //we don't decrease the value now, reset
   //when bots switch objectives and they were following a path, make them remember what path and spot they were at when they get back, -1 is no path/spot - roberto
   %client.lastIndexPathToFlag = -1;
   %client.lastPathToFlag = -1;
   %client.lastIndexAttackPath = -1;
   %client.lastAttackPath = -1;
   %client.capperGrabbingFlag = false; //when this is true we ignore detecting turrets, mines, invs, or enemies and we just grab the flag - roberto

   //clear the defaulttasks flag
   %client.defaultTasksAdded = false;

   //RPG mode stuff
   if ($Host::RPG_Active)
   {
      //RPG stats 
         %minBotLvl = $Host::RPG_Min_Bot_Lvl;
         %maxBotLvl = $Host::RPG_Max_Bot_Lvl;
         %noEquipChance = 50; //the higher this is, the lower the chance the bot has a certain equip on him

         if ($RPG_Event_Active_Perm_Drop_rate)
         {
         %maxBotLvl = $Host::RPG_Max_Bot_Lvl + $Host::RPG_Event_More_Bot_lvls;
         }


         //---randomize the levels---
         if ( getRandom(1, 100) <= 75 )   //75% the bots will have high levels
         {
            %newBotMinLvl = mFloor(0.85 * %maxBotLvl);
            if (%newBotMinLvl >= %minBotLvl)
            {
               %minBotLvl = %newBotMinLvl;
            }
         }
         else //25% will have low levels
         {
            %maxLvlMultiplier = 0.84;

            //about 75% of these bots will be even weaker 
            if ( getRandom(1, 100) <= 75 )
            {
               %maxLvlMultiplier = 0.20;
            }

            %newBotMaxLvl = mFloor(%maxBotLvl * %maxLvlMultiplier);
            if (%newBotMaxLvl >= %minBotLvl)
            {
               %maxBotLvl = %newBotMaxLvl;
            }
         }

         // just in case...
         if (%minBotLvl < 1 || %minBotLvl >= 40)
         {
            %minBotLvl = 1;
         }
         if (%maxBotLvl < 1 || %maxBotLvl >= 40)
         {
            %maxBotLvl = 1;
         }

      %client.RPG_AI_lvl = getRandom(%minBotLvl, %maxBotLvl);

      //the bots with higher levels have a higher chance to have more equips
      if (%client.RPG_AI_lvl >= 15)
      {
         %noEquipChance = 15;
      }
      else if (%client.RPG_AI_lvl >= 10)
      {
         %noEquipChance = 40;
      }
      else if (%client.RPG_AI_lvl >= 4)
      {
         %noEquipChance = 70;
      }
      else 
      {
         %noEquipChance = 80;
      }
         //------


      //---other stats---
      %client.RPG_AI_equip = 0; //number of equipped items
      %client.RPG_AI_hp_multiplier_from_lvl =  %client.RPG_AI_lvl * 0.02;
      %client.RPG_AI_hp_multiplier_from_equip = 0;
      %client.RPG_AI_dmg_multiplier_from_lvl = %client.RPG_AI_lvl * 0.02;
      %client.RPG_AI_dmg_multiplier_from_equip = 0;
      //misc
      %client.RPG_AI_weapon_ammo_from_equip = 0;
      //vehicles
      %client.RPG_AI_veh_hp_from_equip = 0;
      %client.RPG_AI_veh_dmg_from_equip = 0;
      %client.RPG_AI_veh_engr_recovery_from_equip = 0;
      //deployables
      %client.RPG_AI_depl_hp_from_equip = 0;
      %client.RPG_AI_depl_dmg_from_equip = 0;
      //resistances
      %client.RPG_AI_dmg_vs_light = 0;
      %client.RPG_AI_dmg_vs_medium = 0;
      %client.RPG_AI_dmg_vs_heavy = 0;
      
         //80% the bot has equipment parts, this is their advantage because bots can't use consumables

      //Test if the bot has items equipped
      if (getRandom(1, 100) >= %noEquipChance) //Health test
      {
         %client.RPG_AI_hp_multiplier_from_equip += 0.05; 
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Damage test
      {
         %client.RPG_AI_dmg_multiplier_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }

      if (getRandom(1, 100) >= %noEquipChance) //Damage vs Light test
      {
         %client.RPG_AI_dmg_vs_light += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Damage vs Medium test
      {
         %client.RPG_AI_dmg_vs_medium += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Damage vs Heavy test
      {
         %client.RPG_AI_dmg_vs_heavy += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Damage vs all armors test
      {
         %client.RPG_AI_dmg_vs_light += 0.05;
         %client.RPG_AI_dmg_vs_medium += 0.05;
         %client.RPG_AI_dmg_vs_heavy += 0.05;
         %client.RPG_AI_equip += 1;
      }

      if (getRandom(1, 100) >= %noEquipChance) //5% Damage for weapon/vehicle/turret test
      {
         %client.RPG_AI_dmg_multiplier_from_equip += 0.05;
         %client.RPG_AI_depl_dmg_from_equip += 0.05;
         %client.RPG_AI_veh_dmg_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //5% Health for player/vehicle/turret test
      {
         %client.RPG_AI_hp_multiplier_from_equip += 0.05;
         %client.RPG_AI_depl_hp_from_equip += 0.05;
         %client.RPG_AI_veh_hp_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Deployable health upgrade test
      {
         %client.RPG_AI_depl_hp_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Deployable damage upgrade test
      {
         %client.RPG_AI_depl_dmg_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Deployable damage + health upgrade test
      {
         %client.RPG_AI_depl_hp_from_equip += 0.05;
         %client.RPG_AI_depl_dmg_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //vehicle damage + health upgrade test
      {
         %client.RPG_AI_veh_hp_from_equip += 0.05;
         %client.RPG_AI_veh_dmg_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //weapon damage + health upgrade test
      {
         %client.RPG_AI_hp_multiplier_from_equip += 0.05;
         %client.RPG_AI_dmg_multiplier_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Vehicle health upgrade test
      {
         %client.RPG_AI_veh_hp_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Vehicle damage upgrade test
      {
         %client.RPG_AI_veh_dmg_from_equip += 0.05;
         %client.RPG_AI_equip += 1;
      }
      if (getRandom(1, 100) >= %noEquipChance) //Vehicle energy recovery test
      {
         %client.RPG_AI_veh_engr_recovery_from_equip = 0.1;
         %client.RPG_AI_equip += 1;
      }

      //Final stats
      %client.RPG_AI_total_hp_multiplier = %client.RPG_AI_hp_multiplier_from_lvl + %client.RPG_AI_hp_multiplier_from_equip;
      %client.RPG_AI_total_dmg_multiplier = %client.RPG_AI_dmg_multiplier_from_lvl + %client.RPG_AI_dmg_multiplier_from_equip;

      //modify name to show rpg level
      rpgUpdateName(%client);
   }


   //if the mission is already running, spawn the bot
   if ($missionRunning)
   {
      %client.startMission();
   }
}

// This routes through C++ code so profiler can register it.  Also, the console function
// ProfilePatch1() tracks time spent (at MS resolution), # calls, average time per call.
// See console variables $patch1Total (MS so far in routine), $patch1Avg (average MS
// per call), and $patch1Calls (# of calls).  
function patchForTimeTest(%client)
{
	if( isObject( Game ) )
        {
           //added a check, only if needs a task - Lagg... 4/13/2009 
           //if (%client.objectiveTask <= 0) //Doesn't work so good for CTF, but does improve siege
              Game.AIChooseGameObjective(%client);
        }
}

function AIReassessObjective(%client)
{
   ProfilePatch1(patchForTimeTest, %client);
   // Game.AIChooseGameObjective(%client);

   //cancel the tread first, then set the new one - Lagg... 4/13/2009
   cancel(%client.objectiveThread);

   %client.objectiveThread = schedule(5000, %client, "AIReassessObjective", %client);
}

function onAIRespawn(%client)
{
   %markerObj = Game.pickPlayerSpawn(%client, true);
   Game.createPlayer(%client, %markerObj);	

	//make sure the player object is the AI's control object - even during the mission warmup time
	//the function AISystemEnabled(true/false) will control whether they actually move...
	%client.setControlObject(%client.player);
   
   if (%client.objective)
      error("ERROR!!! " @ %client @ " is still assigned to objective: " @ %client.objective);
      
   //clear the objective and choose a new one
	AIUnassignClient(%client);
   %client.stop();
   %client.clearStep();

   //%client.clearTasks();//added Lagg... 4-14-2005

   %client.lastDamageClient = -1;
   %client.lastDamageTurret = -1;
   %client.shouldEngage = -1;
   %client.setEngageTarget(-1);
   %client.setTargetObject(-1);
   %client.engageRemeq = -1;//added - Lagg...
   %client.engageVehicle = -1;//added - Lagg...
   %client.pickUpItem = -1;//added - Lagg...
   %client.justBought = false;//added vehicleStation tag - Lagg...
   %client.inWater = false;//--------- added the inWater tag - Lagg... 5-14-2005
   %client.mountVehicle = -1;//added mount vehicle tag - Lagg... 5-19-2005
	%client.pilotVehicle = false;

      %client.chaseSpeedFar = 4.9;
      %client.chaseSpeedVeryFar = 6.7;
      %client.chaseSpeedMegaUltraFar = 7.2;
      %client.chaseSpeedMarker = 7.35;

      %client.runToBaseSpeed = 3.4;
      %client.waitSpot = "";
      %client.isCloakerOrHeavy = false;
      %client.grabFlagDamagePercent = 0.35;
      %client.clearedFlag = false;
   //-----------------------------------------------------------------------
   //reset the client zone taggs - Lagg... 12-17-2003
   %client.inBase = false;
   %client.inRoom = false;
   %client.inDanger = false;
   %client.inTower = false;
  //  if (Game.class $= "CTFGame") //we are probably in a base if view is blocked 25m above - roberto
  //  {
		// %aiSpawnPos = %client.player.position;
		// %abovePos = getWord(%aiSpawnPos, 0) SPC getWord(%aiSpawnPos, 1) SPC getWord(%aiSpawnPos, 2) + 25; 
		// %muzzlePoint = %client.player.getMuzzlePoint($WeaponSlot);

		// %lineofsight_obs = $TypeMasks::TerrainObjectType | $TypeMasks::InteriorObjectType | $TypeMasks::TSStaticShapeObjectType | $TypeMasks::ForceFieldObjectType;
		// %hasUpLos = !containerRayCast(%muzzlePoint, %abovePos, %lineofsight_obs, 0); 

		// if (!%hasUpLos)
		// {
		// 	%client.inBase = true;
		// }
  //  }

   %client.divertposition = ""; //if equal to something we are doing a Missile/Mortar/MortarSpam objective and we move to a DivertLocations marker - roberto
   //reset the discjump for flag grabs - roberto
    %client.discJumpTimer = 100; //the reseted value, it will decrease when activated
    %client.discJumpTimerStarted = false; //we don't decrease the value now, reset
     //when bots switch objectives and they were following a path, make them remember what path and spot they were at when they get back, -1 is no path/spot - roberto
     %client.lastIndexPathToFlag = -1;
     %client.lastPathToFlag = -1;
     %client.lastIndexAttackPath = -1;
     %client.lastAttackPath = -1;
     %client.capperGrabbingFlag = false; //when this is true we ignore detecting turrets, mines, invs, or enemies and we just grab the flag - roberto

   //set the spawn time
   %client.spawnTime = getSimTime();
   %client.respawnThread = "";

  %client.lastRecordedPos = "";
  %client.stuckCount = 0;
  %client.stuckCheckSchedule1 = -1;
  %client.stuckCheckSchedule2 = -1;
  %client.stuckCheckSchedule3 = -1;

	//timeslice the objective reassessment for the bots
	if (!isEventPending(%client.objectiveThread))
	{
		%curTime = getSimTime();
		%remainder = %curTime % 5000;
		%schedTime = $AITimeSliceReassess - %remainder;
		if (%schedTime <= 0)
			%schedTime += 5000;
		%client.objectiveThread = schedule(%schedTime, %client, "AIReassessObjective", %client);

		//set the next time slice "slot"
		$AITimeSliceReassess += 300;
		if ($AITimeSliceReassess > 5000)
			$AITimeSliceReassess -= 5000;
	}

	//call the game specific spawn function
	Game.onAIRespawn(%client);

   //give bots extra movement speed, energy recharge, etc. - roberto
   if(%client.isAiControlled())
   {
      AISetClassicMovement(%client);
      %client.player.setRechargeRate(0.45);  //only give recharge rate boosts when they have no pack, at spawn, otherwise they go to crazy with the energy pack
   }
}

//-------------------------------------------------------------------------------------------------------------------------------
//this function is in defaultGame.cs but becasue I load my scripts X-Post-Facto it can be placed here without problems - Lagg...
function DefaultGame::AIChangeTeam(%game, %client, %newTeam)
{
   //make sure we're trying to drop an AI
   if (!isObject(%client) || !%client.isAIControlled())
      return;

   //clear the ai from any objectives, etc...
	AIUnassignClient(%client);
   %client.stop();
   %client.clearTasks();
   %client.clearStep();

   %client.lastDamageClient = -1;
   %client.lastDamageTurret = -1;
   %client.shouldEngage = -1;
   %client.setEngageTarget(-1);
   %client.setTargetObject(-1);
   %client.engageRemeq = -1;//added - Lagg...
   %client.engageVehicle = -1;//added - Lagg...
   //%client.pickUpItem = -1;//added - Lagg...
   %client.justBought = false;//added vehicleStation tag - Lagg...
   %client.inWater = false;//--------- added the inWater tag - Lagg... 5-14-2005
   %client.mountVehicle = -1;//added mount vehicle tag - Lagg... 5-19-2005
	%client.pilotVehicle = false;

   %client.defaultTasksAdded = false;
   %client.waitSpot = "";
   %client.isCloakerOrHeavy = false;
   %client.grabFlagDamagePercent = 0.35;
   %client.clearedFlag = false;
   //-----------------------------------------------------------------------
   //reset the client zone taggs - Lagg... 12-17-2003
   %client.inBase = false;
   %client.inRoom = false;
   %client.inDanger = false;
   %client.inTower = false;
   %client.divertposition = ""; //if equal to something we are doing a Missile/Mortar/MortarSpam objective and we move to a DivertLocations marker - roberto
   //reset the discjump for flag grabs- roberto
    %client.discJumpTimer = 100; //the reseted value, it will decrease when activated
    %client.discJumpTimerStarted = false; //we don't decrease the value now, reset
  //when bots switch objectives and they were following a path, make them remember what path and spot they were at when they get back, -1 is no path/spot - roberto
  %client.lastIndexPathToFlag = -1;
  %client.lastPathToFlag = -1;
  %client.lastIndexAttackPath = -1;
  %client.lastAttackPath = -1;
  %client.capperGrabbingFlag = false; //when this is true we ignore detecting turrets, mines, invs, or enemies and we just grab the flag - roberto

   //--------------------------------------------------------------------------------------------

   //kill the player, which should cause the Game object to perform whatever cleanup is required.
   if (isObject(%client.player))
      %client.player.scriptKill(0);

   //clean up the team rank array
   %game.removeFromTeamRankArray(%client);

   //assign the new team
   %client.team = %newTeam;
   if (%newTeam < 0)
      Game.assignClientTeam(%client);
   else
   {
      if ( %client.team & 1 )
      {
         %client.skin = addTaggedString( "basebot" );
         setTargetSkin( %client.target, 'basebot' );
      }
      else
      {
         %client.skin = addTaggedString( "basebbot" );
         setTargetSkin( %client.target, 'basebbot' );
      }
   }
   
   messageAllExcept( %client, -1, 'MsgClientJoinTeam', '\c1bot %1 has switched to team %2.', %client.name, %game.getTeamName(%client.team), %client, %client.team );
}

//-------------------------------------------------------------------------------------------------------------

function AIClientIsAlive(%client, %duration)
{
   if(%client < 0 || %client.player <= 0)
      return false;
   if (isObject(%client.player))
	{
		%state = %client.player.getState();
		if (%state !$= "Dead" && %state !$= "" && (%duration $= "" || getSimTime() - %client.spawnTime >= %duration))
			return true;
		else
			return false;
	}
	else
		return false;
}

//-------------------------------------------------------------------------------------------------------------
function AIFindClosestEnemy(%srcClient, %radius, %losTimeout)
{
   //see if there's an enemy near our defense location...
	if (isObject(%srcClient.player))
		%srcLocation = %srcClient.player.getWorldBoxCenter();
	else
		%srcLocation = "0 0 0";
   return AIFindClosestEnemyToLoc(%srcClient, %srcLocation, %radius, %losTimeout, false, true);
}

function AIFindClosestEnemyToLoc(%srcClient, %srcLocation, %radius, %losTimeout, %ignoreLOS, %distFromClient)
{
   if (%ignoreLOS $= "")
      %ignoreLOS = false;
   if (%distFromClient $= "")
      %distFromClient = false;

   %count = ClientGroup.getCount();
   %closestClient = -1;
   %closestDistance = 32767;
   for(%i = 0; %i < %count; %i++)
   {
      %cl = ClientGroup.getObject(%i);

      //make sure we find someone who's alive
      if (AIClientIsAlive(%cl) && %cl.team != %srcClient.team)
      {
         %clIsCloaked = !isTargetVisible(%cl.target, %srcClient.getSensorGroup());

         //make sure the client can see the enemy
         %hasLOS = %srcClient.hasLOSToClient(%cl);
         %losTime = %srcClient.getClientLOSTime(%cl);
         if (%ignoreLOS || %hasLOS || (%losTime < %losTimeout && AIClientIsAlive(%cl, %losTime + 1000)))
         {
            %testPos = %cl.player.getWorldBoxCenter();
	    if (%distFromClient)
	       %distance = %srcClient.getPathDistance(%testPos);
	    else
	       %distance = AIGetPathDistance(%srcLocation, %testPos);
	    if (%distance > 0 && (%radius < 0 || %distance < %radius) && %distance < %closestDistance && (!%clIsCloaked || %distance < 15))
	    {
	       %closestClient = %cl;
	       %closestDistance = %distance;
	    }
         }
      }
   }
   
   return %closestClient SPC %closestDistance;
}

//----------------------------------------------------------------------------
//added a clause to ignore LOS so bots can cheat hehe :) - Lagg... 5-20-2005
function AIFindClosestEnemyPilot(%client, %radius, %losTimeout, %ignoreLOS)
{
   if (%ignoreLOS $= "")
      %ignoreLOS = false;

   //loop through the vehicle set, looking for pilotted vehicles...
   %closestPilot = -1;
   %closestDist = %radius;
   %count = $AIVehicleSet.getCount();
   for (%i = 0; %i < %count; %i++)
   {
      //first, make sure the vehicle is mounted by pilotted
      %vehicle = $AIVehicleSet.getObject(%i);
      %pilot = %vehicle.getMountNodeObject(0);
      if (%pilot <= 0 || !AIClientIsAlive(%pilot.client))
         continue;

      //make sure the pilot is an enemy
      if (%pilot.client.team == %client.team)
         continue;

      //see if the pilot has been seen by the client
      %hasLOS = %client.hasLOSToClient(%pilot.client);
         
      %losTime = %client.getClientLOSTime(%pilot.client);
      if (%ignoreLOS || %hasLOS || (%losTime < %losTimeout && AIClientIsAlive(%pilot.client, %losTime + 1000)))
      {
         //see if it's the closest
         %clientPos = %client.player.getWorldBoxCenter();
         %pilotPos = %pilot.getWorldBoxCenter();
         %dist = VectorDist(%clientPos, %pilotPos);
         if (%dist < %closestDist)
         {               
            %closestPilot = %pilot.client;
            %closestDist = %dist;
         }
      }
   }

   return %closestPilot SPC %closestDist;
}

function AIFindAIClientInView(%srcClient, %team, %radius)
{
	//make sure the player is alive
	if (! AIClientIsAlive(%srcClient))
		return -1;

	//get various info about the player's eye
	%srcEyeTransform = %srcClient.player.getEyeTransform();
	%srcEyePoint = firstWord(%srcEyeTransform) @ " " @ getWord(%srcEyeTransform, 1) @ " " @ getWord(%srcEyeTransform, 2);
	%srcEyeVector = VectorNormalize(%srcClient.player.getEyeVector());

   //see if there's an enemy near our defense location...
   %count = ClientGroup.getCount();
   %viewedClient = -1;
   %clientDot = -1;
   for(%i = 0; %i < %count; %i++)
   {
		%cl = ClientGroup.getObject(%i);

		//make sure we find an AI who's alive and not the srcClient
		if (%cl != %srcClient && AIClientIsAlive(%cl) && %cl.isAIControlled() && (%team < 0 || %cl.team == %team))
		{
			//make sure the player is within range
		   %clPos = %cl.player.getWorldBoxCenter();
		   %distance = VectorDist(%clPos, %srcEyePoint);
			if (%radius <= 0 || %distance <= %radius)
			{
				//create the vector from the srcClient to the client
				%clVector = VectorNormalize(VectorSub(%clPos, %srcEyePoint));

				//see if the dot product is greater than our current, and greater than 0.6
				%dot = VectorDot(%clVector, %srcEyeVector);

				if (%dot > 0.6 && %dot > %clientDot)
				{
					%viewedClient = %cl;
					%clientDot = %dot;
				}
			}
		}
   }
   
   return %viewedClient;
}

//-----------------------------------------------------------------------------
//AI VEHICLE FUNCTIONS

function Armor::AIonMount(%this, %obj, %vehicle, %node)
{
   //set the client var...
   %client = %obj.client;
   %client.turretMounted = -1;

   //make sure the AI was *supposed* to mount the vehicle - changed if ai is buyer he can mount - Lagg...
   if (%client.mountVehicle != %vehicle)// a new way to force ai to mount a vehicle - Lagg... 5-19-2005
   {
      //if (!%client.isMountingVehicle()) changed to allow ai to buy vehicles - Lagg... 11-1-2003
      if (!%client.isMountingVehicle() && %vehicle != %client.player.lastVehicle)
      {
         AIDisembarkVehicle(%client);
         return;
      }
   }

   //if we bought the vehicle, but don't want to mount again - Lagg...
   if (%vehicle == %client.player.lastVehicle && %vehicle.getMountNodeObject(0) <= 0)
   {
      AIDisembarkVehicle(%client);
      return;
   }
        

   //get the vehicle's pilot
   %pilot = %vehicle.getMountNodeObject(0);

   //make sure the bot is in node 0 if'f the bot is piloting the vehicle
   if ((%node == 0 && !%client.pilotVehicle) || (%node > 0 && %client.pilotVehicle))
   {
      AIDisembarkVehicle(%client);
      return;
   }

   //make sure the bot didn't is on the same team as the pilot
   if (%pilot > 0 && isObject(%pilot) && %pilot.client.team != %client.team)
   {
      AIDisembarkVehicle(%client);
      return;
   }

   //if we're supposed to pilot the vehicle, set the control object
   if (%client.pilotVehicle)
   {
      %client.justBought = false;//reset the vehicle station tag - Lagg...
      %client.needVehicle = false;//reset the need vehicle tag - Lagg...
      %client.setControlObject(%vehicle);
   }

   //each vehicle may be built differently...
   if (%vehicle.getDataBlock().getName() $= "AssaultVehicle")
   {
      //node 1 is this vehicle's turret seat
      if (%node == 1)
      {
         %client.player.setActionThread("sitting", true, true);
       
         %turret = %vehicle.getMountNodeObject(10);
         %skill = %client.getSkillLevel();
         %turret.setSkill(%skill);
	 %client.turretMounted = %turret;
	 %turret.setAutoFire(true);
         %turret.aiMounted = %client;
      }
   }

   else if (%vehicle.getDataBlock().getName() $= "BomberFlyer")
   {
      //node 1 is this vehicle's turret seat
      if (%node == 1)
      {
         %client.player.setActionThread("sitting", true, true);

         %turret = %vehicle.getMountNodeObject(10);
         %skill = %client.getSkillLevel();
         %turret.setSkill(%skill);
	 %client.turretMounted = %turret;
	 %client.setTurretMounted(%turret);
	 %turret.setAutoFire(true);
         %turret.aiMounted = %client;
      }
   }
}

function Armor::AIonUnMount(%this, %obj, %vehicle, %node)
{
   //get the client var
   %client = %obj.client;

   //reset the control object
   if (%client.pilotVehicle)
      %client.setControlObject(%client.player);
   %client.pilotVehicle = false;

   //turn off mount vehicle tagg - Lagg... 
   %client.mountVehicle = -1;

   //if the client had mounted a turret, turn the turret back off
   if (%client.turretMounted > 0)
   {
      //%client.turretMounted.setOwnerClient(0);// - TEST to see if we fix vehicle turret kill messages * don't here
      %client.turretMounted.setAutoFire(false);
   }
   %client.turretMounted = -1;
   %client.setTurretMounted(-1);
        
   // reset the turret skill level
   if(%vehicle.getDataBlock().getName() $= "AssaultVehicle")
   {
      if (%node == 1)
         %vehicle.getMountNodeObject(10).setSkill(1.0);
   }
   
   if(%vehicle.getDataBlock().getName() $= "BomberFlyer")
   {
      if (%node == 1)
         %vehicle.getMountNodeObject(10).setSkill(1.0);
   }
}

//rewritten to improve ai behavior - Lagg... - 11-3-2003
function AIDisembarkVehicle(%client)
{
   if (AIClientIsAlive(%client))
   {
      if (%client.player.isMounted())
      {
         %vehicle = %client.vehicleMounted;
         if (%client.pilotVehicle)//not used set all clients to control player - Lagg... 5-1-2005
            %client.setControlObject(%client.player);
         %client.pressJump();
         %client.setDangerLocation(%vehicle.position, 25);//get away from vehicle - Lagg...
      }
   }
}

//----------------------------------------------------------------------------------------------------------
//modified for bot vehicle escorts                                 -  Lagg... - 5-12-2003 (redone 5-15-2005)
 
function AIProcessVehicle(%client)
{
   //see if we're mounted on a turret, and if that turret has a target
   if (%client.turretMounted > 0)
   {
      %turretDB = %client.turretMounted.getDataBlock();

      //see if we're in a bomber close to a bomb site...
      if (%turretDB.getName() $= "BomberTurret")
      {
         %client.clearStep();
         %client.player.setActionThread("sitting", true, true);            
         
         //find out how long it'll take the bomb to fall that far...
         //assume no initial velocity in the Z axis...
         //how fast is the vehicle moving in the XY plane...
         %myLocation = %client.vehicleMounted.position;//------------------------------- true position
         %myLocation2D = getWord(%myLocation, 0) SPC getWord(%myLocation, 1) SPC "0";//- position with z factor set to zero
         %vel = %client.vehicleMounted.getVelocity();//--------------------------------- true velocity
         %vel2D = getWord(%vel, 0) SPC getWord(%vel, 1) SPC "0";//---------------------- velocity with z factor set to zero
         %myAlt = getWord(%myLocation, 2) - getTerrainHeight(%myPos);//----------------- altitude above terrain

         //if ordered to bomb location from the CC we do that first
         %found = false;
         %count = $AIBombLocationSet.getCount();
         for (%i = 0; %i < %count; %i++)
         {
            %bombObj = $AIBombLocationSet.getObject(%i);
            %bombLocation = %bombObj.location;

            //make sure the objective was issued by someone in the vehicle
            if (%bombObj.issuedByClientId.vehicleMounted == %client.vehicleMounted)
            {
               //find out where the bomb is going to drop... first, how high up are we...
               %bombLocation2D = getWord(%bombLocation, 0) SPC getWord(%bombLocation, 1) SPC "0";
               %height = getWord(%myLocation, 2) - getWord(%bombLocation, 2);
               %timeToFall = mSqrt((2.0 * %height) / 9.81);
               %bombImpact2D = VectorAdd(%myLocation2D, VectorScale(%vel2D, %timeToFall));
               
               //see if the bomb inpact position is within 20m of the desired bomb site...
               %distToBombsite2D = VectorDist(%bombImpact2D, %bombLocation2D);
               //if (%height > 20 && %distToBombsite2D < 25)
               if (%height > 50 && %distToBombsite2D < 25)// - Lagg...
               {
                  %found = true;
                  break;
               }
            }
         }

         //if we found a bomb site
         if (%found)
         {
            %client.turretMounted.selectedWeapon = 2;
            %turretDB.onTrigger(%client.turretMounted, 0, true);
            return;
         }
         //next see if bots can bomb enemy targets (thanks Dr. P for the idea)
         else
         {
            //search for enemy vehicle Pads
            %count = $AIVehiclePadSet.getCount();
            for (%i = 0; %i < %count; %i++)
            {
               %bombObj = $AIVehiclePadSet.getObject(%i);
               if (%bombObj.team > 0 && %bombObj.team != %client.team)
               {
                  if (%bombObj.getDamageState() !$= "Destroyed")
	          {
                     //find out where the bomb is going to drop... first, how high up are we...
                     %bombLocation = %bombObj.position;
                     %bombLocation2D = getWord(%bombLocation, 0) SPC getWord(%bombLocation, 1) SPC "0";
                     %height = getWord(%myLocation, 2) - getWord(%bombLocation, 2);
                     %timeToFall = mSqrt((2.0 * %height) / 9.81);
                     %bombImpact2D = VectorAdd(%myLocation2D, VectorScale(%vel2D, %timeToFall));

                     //see if the bomb inpact position is within 20m of the desired bomb site...
                     %distToBombsite2D = VectorDist(%bombImpact2D, %bombLocation2D);
                     if (%height > 50 && %distToBombsite2D < 25)
                     {
                        %found = true;
                        break;
                     }
                  }
               }
            }
            //if we found a bomb site
            if (%found)
            {
               %client.turretMounted.selectedWeapon = 2;
               %turretDB.onTrigger(%client.turretMounted, 0, true);
               return;
            }
            //search for enemy targets
            %count = $AIVehTargSet.getCount();
            for (%i = 0; %i < %count; %i++)
            {
               %bombObj = $AIVehTargSet.getObject(%i);
               if (%bombObj.team > 0 && %bombObj.team != %client.team && !%bombObj.inBase)
               {
                  if (%bombObj.getDamageState() !$= "Destroyed")
	          {
                     //find out where the bomb is going to drop... first, how high up are we...
                     %bombLocation = %bombObj.position;
                     %bombLocation2D = getWord(%bombLocation, 0) SPC getWord(%bombLocation, 1) SPC "0";
                     %height = getWord(%myLocation, 2) - getWord(%bombLocation, 2);
                     %timeToFall = mSqrt((2.0 * %height) / 9.81);
                     %bombImpact2D = VectorAdd(%myLocation2D, VectorScale(%vel2D, %timeToFall));

                     //see if the bomb inpact position is within 20m of the desired bomb site...
                     %distToBombsite2D = VectorDist(%bombImpact2D, %bombLocation2D);
                     if (%height > 50 && %distToBombsite2D < 25)
                     {
                        %found = true;
                        break;
                     }
                  }
               }
            }
            //if we found a bomb site
            if (%found)
            {
               %client.turretMounted.selectedWeapon = 2;
               %turretDB.onTrigger(%client.turretMounted, 0, true);
               return;
            }
            //else see if we can bomb enemy players
            else
            {
               %count = ClientGroup.getCount();
               for (%i = 0; %i < %count; %i++)
               {
                  %bombObj = ClientGroup.getObject(%i);
                  if (%bombObj.team != %client.team  && !%bombObj.inBase)
                  {
                     //find out where the bomb is going to drop... first, how high up are we...
                     %bombLocation = %bombObj.player.position;
                     %bombLocation2D = getWord(%bombLocation, 0) SPC getWord(%bombLocation, 1) SPC "0";
                     %height = getWord(%myLocation, 2) - getWord(%bombLocation, 2);
                     %timeToFall = mSqrt((2.0 * %height) / 9.81);
                     %bombImpact2D = VectorAdd(%myLocation2D, VectorScale(%vel2D, %timeToFall));

                     //see if the bomb inpact position is within 20m of the desired bomb site...
                     %distToBombsite2D = VectorDist(%bombImpact2D, %bombLocation2D);

                     //-- need to adjust here so Bots are more acurate and don't blow themselves up - Lagg...
                     if (%height > 60 && %distToBombsite2D < 25)
                     {
                        %found = true;
                        break;
                     }
                  }
               }
               //if we found a bomb site
               if (%found)
               {
                  %client.turretMounted.selectedWeapon = 2;
                  %turretDB.onTrigger(%client.turretMounted, 0, true);
                  return;
               }
            }
         }
         //if all else fails we rely on the turrets autofire feature
         %bombObj = %client.turretMounted.getTargetObject();
         if (isObject(%bombObj))
         {
            %watTarg = %bombObj.getDataBlock().getName();
            %bombLocation = %bombObj.position;

            //we MUST do a quick LOS (Line Of Sight) check, because the auto fire seems to grab targets right through walls
            //checkLOSPoint(%pt, %pt1) is in LaggsDefault#_aiPilotShrike.cs, it returns a value of True or False. It checks
            //to see if terrain, interiors or trees are blocking our view
            %qLos = checkLOSPoint(%myLocation, %bombLocation);

            %distToTarget = VectorDist(%myLocation, %bombLocation);

            //get Z level
            %myZ = getWord(%client.player.getTransform(), 2);
            %targetZ = getWord(%bombObj.getTransform(), 2);

            //are we bombing, make sure we have the correct weapon selected - Lagg...
            if (%qLos && %myZ > %targetZ)
            {
               //find out where the bomb is going to drop... first, how high up are we...
	       %bombLocation2D = getWord(%bombLocation, 0) SPC getWord(%bombLocation, 1) SPC "0";
	       %height = getWord(%client.vehicleMounted.position, 2) - getWord(%bombLocation, 2);

	       //find out how long it'll take the bomb to fall that far...
	       //assume no initial velocity in the Z axis...
	       %timeToFall = mSqrt((2.0 * %height) / 9.81);
               //%timeToFall = mSqrt((2.45 * %height) / 9.81);//------------- TEST HERE

	       %bombImpact2D = VectorAdd(%myLocation2D, VectorScale(%vel2D, %timeToFall));

	       //see if the bomb inpact position is within 80m of the desired bomb site...
               //changed range to help bot auto bomb
	       %distToBombsite2D = VectorDist(%bombImpact2D, %bombLocation2D);

	       if (%height > 50 && %myAlt > 50 && %distToTarget > 60 && %distToBombsite2D < 80 && %watTarg !$= "ScoutFlyer" &&
                 %watTarg !$= "HAPCFlyer" && %watTarg !$= "BomberFlyer")
	       {
                  //error("BOMBERTURRETAUTOFIRE-#1- Target = " @  %watTarg @ " - distToBombsite2D = " @ %distToBombsite2D);

                  %client.turretMounted.selectedWeapon = 2;
	          %turretDB.onTrigger(%client.turretMounted, 0, true);
                  return;
	       }
               else if ((%watTarg $= "ScoutFlyer" || %watTarg $= "HAPCFlyer" ||
                 %watTarg $= "BomberFlyer") && %distToTarget < 200)
               {
                  %client.turretMounted.selectedWeapon = 1;
                  %turretDB.onTrigger(%client.turretMounted, 0, true);
                  return;
               }
               else if (%distToTarget < 100)
               {
                  %client.turretMounted.selectedWeapon = 1;
                  %turretDB.onTrigger(%client.turretMounted, 0, true);
               }
               else
                  %turretDB.onTrigger(%client.turretMounted, 0, false);
            }
            else
               %turretDB.onTrigger(%client.turretMounted, 0, false);
         }
         else
            %turretDB.onTrigger(%client.turretMounted, 0, false);
      }

      //----------------------------------------------------------------- are we gunner in a tank - Lagg... - 5-4-2003
      else if (%turretDB.getName() $= "AssaultPlasmaTurret")
      {
         %client.clearStep();
         %client.player.setActionThread("sitting", true, true);
         
         //do we have a target to shoot at?
         if (isObject(%client.turretMounted.getTargetObject()))
         {
            //get some info on target and range
            %enemyTarget= %client.turretMounted.getTargetObject();
            %myLocation = %client.vehicleMounted.position;
            %distToTarget = VectorDist(%myLocation, %enemyTarget.position);

            //choose which weapon to use at what range
            if (%distToTarget > 40)
            {                              
               %client.turretMounted.selectedWeapon = 2;
	       %turretDB.onTrigger(%client.turretMounted, 0, true);
            }
            else
            {  
               %client.turretMounted.selectedWeapon = 1;
	       %turretDB.onTrigger(%client.turretMounted, 0, true);
            }
         }
         //else we don't have a target (lift your finger Geronimo)
         else
            %turretDB.onTrigger(%client.turretMounted, 0, false);
      }
   }
   else
   {
      //lets do the shrike here - Lagg... 12-31-2003 (Happy New Year)
      //------------------------------------------------------------------------

      %veh = %client.vehicleMounted;
      %vehLoc = %veh.getWorldBoxCenter();
      %vehRot = rotFromTransform(%veh.getTransform());
      %vel = %veh.getVelocity();
      %velN = VectorNormalize(%vel);
      %vel = %velN;
      %vehD = %veh.getDataBlock();
   
      //are we a Shrike Pilot ----------------------------------------------- * Shrike Pilot * -
      if (%vehD.getName() $= "ScoutFlyer")
      {
      
         //-------------------------------------------------------------------------------

         //use the Y-axis of the vehicle rotation as the desired direction to check
	 //and calculate a point 4m in front of vehicle - Lagg...
	 %muzzle = MatrixMulVector("0 0 0 " @ getWords(%veh.getTransform(), 3, 6), "0 1 0");
	 %muzzle = VectorNormalize(%muzzle);
         %point = %muzzle;
         %factor = 4; //4m in front of vehicle is the right spot to start
         %range = 400;//range to check                        
         %muzzlePoint = VectorAdd(%vehLoc,VectorScale(%muzzle, %factor));
         %rangePoint = VectorAdd(%vehLoc,VectorScale(%point, %range));

         %masks = $TypeMasks::VehicleObjectType | $TypeMasks::PlayerObjectType |
            $TypeMasks::SensorObjectType | $TypeMasks::TurretObjectType;
         %target = ContainerRayCast(%muzzlePoint, %rangePoint, %masks, 0);
         if (%target && %target.team != %client.team || %client.shrikeFire)
            %vehD.onTrigger(%Client.vehicleMounted, 0, true);//fire !
         else
            %vehD.onTrigger(%Client.vehicleMounted, 0, false);
      }
   }
}

//--------------------------------------------------------------------------------------------------------
function AIPilotVehicle(%client)
{
   	//this is not very well supported, but someone will find a use for this function...

   //I have tested this and this gets called once every frame, if ai is set to pilot a vehicle.
   //I see alot of potential for shrike pilots here. If I had more pilot commands :(
   //if I can't find them, will have to make em (maybe) - Lagg... 10-8-2003

   //lets do it here - Lagg... 12-31-2003 (Happy New Year)
   if (isObject(%client.vehicleMounted))
   {
      %veh = %client.vehicleMounted;
      %vehLoc = %veh.getWorldBoxCenter();
      %vehRot = rotFromTransform(%veh.getTransform());
      %vel = %veh.getVelocity();
      %velN = VectorNormalize(%vel);
      %vel = %velN;
      %vehD = %veh.getDataBlock();
   
      //are we a Shrike Pilot? -------------------------------------------------- * Shrike Pilot * -
      if (%vehD.getName() $= "ScoutFlyer")
      {
      
         //use the Y-axis of the vehicle rotation as the desired direction to check
         //and calculate a point 4m in front of vehicle - Lagg...
         %muzzle = MatrixMulVector("0 0 0 " @ getWords(%veh.getTransform(), 3, 6), "0 1 0");
         %muzzle = VectorNormalize(%muzzle);
         %point = %muzzle;
         %factor = 4; //4m in front of vehicle is the right spot to start
         %range = 400;//range to check
         %muzzlePoint = VectorAdd(%vehLoc,VectorScale(%muzzle, %factor));
         %rangePoint = VectorAdd(%vehLoc,VectorScale(%point, %range));

         %masks = $TypeMasks::VehicleObjectType | $TypeMasks::PlayerObjectType |
           $TypeMasks::SensorObjectType | $TypeMasks::TurretObjectType;
         %target = ContainerRayCast(%muzzlePoint, %rangePoint, %masks, 0);
         if (%target && %target.team != %client.team || %client.shrikeFire)
         {
            //error("AIPilotVehicle - This the Problem ? - " @ gettaggedString(%client.name));

            %vehD.onTrigger(%Client.vehicleMounted, 0, true);//fire !
         }
         else
            %vehD.onTrigger(%Client.vehicleMounted, 0, false);//cease fire!
      }
   }
}

//-----------------------------------------------------------------------------------------------------------------------
//- since we can find closest enemy pilot, lets make find closest enemy player on ground - Lagg... 2-19-2004

function AIFindClosestEnemyOnGround(%srcClient, %srcLocation, %radius, %losTimeout, %ignoreLOS, %distFromClient)
{
   error("AIFindClosestEnemyOnGround - This is not used yet?");

	if (%ignoreLOS $= "")
		%ignoreLOS = false;
	if (%distFromClient $= "")
		%distFromClient = false;

   %count = ClientGroup.getCount();
   %closestClient = -1;
   %closestDistance = 32767;
   for(%i = 0; %i < %count; %i++)
   {
		%cl = ClientGroup.getObject(%i);

		//make sure we find someone who's alive
		if (AIClientIsAlive(%cl) && %cl.team != %srcClient.team)
		{
			%clIsCloaked = !isTargetVisible(%cl.target, %srcClient.getSensorGroup());

			//make sure the client can see the enemy
			%hasLOS = %srcClient.hasLOSToClient(%cl);
			%losTime = %srcClient.getClientLOSTime(%cl);
			if (%ignoreLOS || %hasLOS || (%losTime < %losTimeout && AIClientIsAlive(%cl, %losTime + 1000)))
			{
	         %testPos = %cl.player.getWorldBoxCenter();
				if (%distFromClient)
					%distance = %srcClient.getPathDistance(%testPos);
				else
		         %distance = AIGetPathDistance(%srcLocation, %testPos);
	         if (%distance > 0 && (%radius < 0 || %distance < %radius) && %distance < %closestDistance &&
                   (!%clIsCloaked || %distance < 8))
	         {
	            %closestClient = %cl;
	            %closestDistance = %distance;
	         }
			}
      }
   }
   
   return %closestClient SPC %closestDistance;
}

//give bots extra movement speed, more energy, rpg bonuses, etc. - roberto
function AISetClassicMovement(%client)
{
   %player = %client.player;

   %armorname = %player.getDatablock().getName();
   %length = strlen(%armorname);
   %lastchar = getSubStr(%armorname,%length-1,%length);
   %newarmor = "";
   
   if (%lastchar !$= "5")
   {
   	   %newarmor = %armorname @ 5;
   }

   if (%newarmor !$= "")
   {
   	  %player.setDataBlock(%newarmor);
   }

   %client.waitSpot = "";
   %client.clearedFlag = false;

   //reset map record vars
   %client.killingSpree = 0;

   //flag carrier chasing depends on our armor size, set it to the appropriate value - roberto
   switch$ (%player.getArmorSize()) 
   {
      case "Light":
      %client.chaseSpeedFar = 4.9;
      %client.chaseSpeedVeryFar = 6.7;
      %client.chaseSpeedMegaUltraFar = 7.2;
      %client.chaseSpeedMarker = 7.35;

      %client.runToBaseSpeed = 3.4;
      %client.grabFlagDamagePercent = 0.35;
      case "Medium":
      %client.chaseSpeedFar = 3.92;
      %client.chaseSpeedVeryFar = 5.36;
      %client.chaseSpeedMegaUltraFar = 5.76;
      %client.chaseSpeedMarker = 5.9;

      %client.runToBaseSpeed = 2.35;
      %client.grabFlagDamagePercent = 0.45;
      case "Heavy":
      %client.chaseSpeedFar = 1.65;
      %client.chaseSpeedVeryFar = 2.2;
      %client.chaseSpeedMegaUltraFar = 2.35;
      %client.chaseSpeedMarker = 2.85;

      %client.runToBaseSpeed = 2.05;
      %client.grabFlagDamagePercent = 0.55;
      %client.isCloakerOrHeavy = true;
   }

   if (%player.getInventory("CloakingPack") > 0)
   {
      %client.isCloakerOrHeavy = true;
   }

   //just in case
   if ($Host::Bot_Chase_Speed > 1) { $Host::Bot_Chase_Speed = 1; }
   if ($Host::Bot_Cap_Speed > 1) { $Host::Bot_Cap_Speed = 1; }

   %client.chaseSpeedFar *= $Host::Bot_Chase_Speed;
   %client.chaseSpeedVeryFar *= $Host::Bot_Chase_Speed;
   %client.chaseSpeedMegaUltraFar *= $Host::Bot_Chase_Speed;
   %client.chaseSpeedMarker *= $Host::Bot_Chase_Speed;
   %client.runToBaseSpeed *= $Host::Bot_Cap_Speed;

   if ($Host::RPG_Active)
   {
      rpgUpdateBotStats(%client);
   }
}

//apply the RPG modifiers to bots - roberto
function rpgUpdateBotStats(%client)
{
  %armorContainer = %client.player.getDataBlock();

  //modify health
  // switch$ (%client.player.getArmorSize()) //bonus exp for tougher enemies
  // {
  //     case "Light":
  //       %defaultMaxHp = 0.66;
  //     case "Medium":
  //       %defaultMaxHp = 1.1;
  //     case "Heavy":
  //       %defaultMaxHp = 1.32;
  // }

  // %finalHpMultiplier = (1 + %client.RPG_AI_hp_multiplier_from_lvl + %client.RPG_AI_hp_multiplier_from_equip);
  // %armorContainer.maxDamage = (%defaultMaxHp * %finalHpMultiplier); 
}

function aiChatSomething() //make bots chat with text/random sounds based on their personalities and needs to respond - roberto
{
	if ($matchStarted)
	{
		//setRandomSeed(); //shuffle tribes 2's silly random number generator (Repair our Generator!)

		//No bots need to respond so make one start chatting
		if ($AIWantsRespond == -1)
		{
			%shouldChat = getRandom(); 

			if (%shouldChat >= 0.95)
			{
				%randClient = mFloor(getRandom(0, ClientGroup.getCount() - 1));
				%cl = ClientGroup.getObject(%randClient);

				if (%cl.isAIControlled())
				{
					%randClientName = $RandomBotGenName[%cl.randomNameIndex]; 
					%chooseTextChat = getRandom(0, 1);

					if (%chooseTextChat >= 0.75 && $Host::BotsChatTextVoice)
					{
						%randTextChat = mFloor(getRandom(0, $AIRandTextChatCount));
						%text = $AIRandTextChat[%randTextChat];
						chatMessageAll(%cl, '\c4%1: %2', %cl.name, %text);
					}
					else if ($Host::BotsChatRandomSounds)
					{
						%randTextChat = mFloor(getRandom(0, $AIRandVoiceCount));
						%text = $AIRandVoiceChat[%randTextChat];

                  if ($Host::RPG_Active) //add the lvl tag if RPG is on
                  {
                     messageAll('msgAll', "\c4" @ "L." @ %cl.RPG_AI_lvl @ " " @ %randClientName @ ": " @ %text);
                  }
                  else
                  {
                     messageAll('msgAll', "\c4" @ %randClientName @ ": " @ %text);
                  }
					}
				}
			}
		}

	   schedule(30000, 0, "aiChatSomething"); //restart function again
	}

	//examples
	//%text = "FUCK YOU asshole!"; //this has no sound
	//%text2 = "Sound test! _allSounds_ ~wfx/Bonuses/Nouns/cat.wav"; //this has sound
	//chatMessageAll(%client, '\c4%1: %2', %client.name, %text);
	//cannedChatMessageAll(%client, '\c4%1: %2', %client.name, %text2);
}

