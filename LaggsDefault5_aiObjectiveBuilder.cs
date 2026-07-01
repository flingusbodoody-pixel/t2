// ============================================================================
// SERVER ECSTASY MASTER AI OBJECTIVE ENGINE (FULLY RE-ENGINEERED)
// Consolidated, audited, and optimized for extreme engine performance.
// ============================================================================

//-----------------------------------------------------------------------------
// PART 1: CORE OBJECTIVE HELPERS
//-----------------------------------------------------------------------------

function createDefaultMortar(%object, %weight1, %weight2)
{
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %objective = new AIObjective(AIOMortarObject)
   {
      dataBlock = "AIObjectiveMarker";
      description = "Mortar the " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      targetClientId = -1;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %object.getWorldBoxCenter();
      offense = true;
      equipment = "Mortar MortarAmmo";
      buyEquipmentSet = "HeavyAmmoSet";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   %objective.position = %objective.location;
   return %objective;
}

function createDefaultRepair(%object, %weight1, %weight2)
{
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %objective = new AIObjective(AIORepairObject)
   {
      dataBlock = "AIObjectiveMarker";
      description = "Repair the " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      targetClientId = -1;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %object.getWorldBoxCenter();
      defense = true;
      equipment = "RepairPack";
      buyEquipmentSet = "MediumRepairSet";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   if (%object.inBase) %objective.inBase = "true";
   if (%object.inRoom) %objective.inRoom = "true";

   %objective.position = %objective.location;
   return %objective;
}

function createDefaultAttack(%object, %weight1, %weight2)
{
   %centerVec = %object.getWorldBoxCenter();
   %AIOlocation = VectorAdd(%centerVec, "-0.25 0 0");
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %objective = new AIObjective(AIOAttackObject)
   {
      dataBlock = "AIObjectiveMarker";
      description = "Attack the " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      targetClientId = -1;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %AIOlocation;
      offense = true;
      chat = "ChatSelfAttackGenerator";
      desiredEquipment = "Plasma PlasmaAmmo";
      buyEquipmentSet = "randomSet";
      paths = "1 2";
   };

   if (!isObject("T1AttackPath1") || !isObject("T2AttackPath1"))
   {
      %mg = nameToId("MissionGroup");
      if (isObject(%mg)) {
         for (%i = 1; %i < 3; %i++) {
            if (!isObject("T" @ %i @ "AttackPath1")) %mg.add(new SimGroup("T" @ %i @ "AttackPath1"));
         }
      }
   }

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   if (%object.inBase) %objective.inBase = "true";
   if (%object.inRoom) %objective.inRoom = "true";

   %objective.position = %objective.location;
   return %objective;
}

function createDefaultDefend(%object, %weight1, %weight2)
{
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %objective = new AIObjective(AIODefendLocation)
   {
      dataBlock = "AIObjectiveMarker";
      description = "Defend the " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      targetClientId = -1;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %object.getWorldBoxCenter();
      defense = true;
      desiredEquipment = "ShieldPack Plasma PlasmaAmmo";
      buyEquipmentSet = "HeavyShieldSet";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   if (%object.inBase) %objective.inBase = "true";
   if (%object.inRoom) %objective.inRoom = "true";

   %objective.position = %objective.location;
   return %objective;
}

function createDefaultDefensePatrol(%object, %BaseRape)
{
   %tarName = %object.getName();
   if (%tarName $= "") %tarName = %object;

   %urgGenDef = %BaseRape ? "1" : "0";
   %weigh_1 = %BaseRape ? "3450" : "3125";
   %weigh_2 = %BaseRape ? "3165" : "1500";
   %tarId = %BaseRape ? "" : %object;

   %objective = new AIObjective(AIODensePatrol)
   {
      dataBlock = "AIObjectiveMarker";
      description = (%BaseRape ? "BaseRape " : "") @ "DEFENSE Patrol the " @ %object.getDataBlock().getName();
      targetObject = %tarName;
      targetObjectId = %tarId;
      weightLevel1 = %weigh_1;
      weightLevel2 = %weigh_2;
      location = %object.getWorldBoxCenter();
      defense = true;
      chat = "ChatSelfDefendGenerator";
      desiredEquipment = "ShieldPack Plasma PlasmaAmmo";
      buyEquipmentSet = "HeavyShieldSet";
      urgentGenDefender = %urgGenDef;
      Path = "1";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   if (%object.inBase) %objective.inBase = "true";
   if (%object.inRoom) %objective.inRoom = "true";

   %objective.position = %objective.location;
   return %objective;
}

//-----------------------------------------------------------------------------
// PART 2: DESTRUCTION & CAMPING HELPERS
//-----------------------------------------------------------------------------

function createDefaultDefendCamp(%object, %weight1, %weight2)
{
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %AIOlocation = VectorAdd(%object.getWorldBoxCenter(), "0 0.25 0");

   %objective = new AIObjective(AIODefendLocation)
   {
      dataBlock = "AIObjectiveMarker";
      description = "Camp Destroyed Enemy " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %AIOlocation;
      offense = true;
      desiredEquipment = "Plasma PlasmaAmmo";
      buyEquipmentSet = "HeavyShieldSet";
      chat = "ChatEnemyBaseDisabled";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   if (%object.inBase) %objective.inBase = "true";
   if (%object.inRoom) %objective.inRoom = "true";

   %objective.position = %objective.location;
   return %objective;
}

function createDefaultMissile(%object, %weight1, %weight2)
{
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %AIOlocation = VectorAdd(%object.getWorldBoxCenter(), "0 0 -0.7");

   %objective = new AIObjective(AIOMissileObject)
   {
      dataBlock = "AIObjectiveMarker";
      description = "Missile the " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %AIOlocation;
      offense = true;
      equipment = "MissileLauncher MissileLauncherAmmo";
      buyEquipmentSet = "MediumMissileSet";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   %objective.position = %objective.location;
   return %objective;
}

function createDefaultDestroy(%object, %weight1, %weight2)
{
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %AIOlocation = VectorAdd(%object.getWorldBoxCenter(), "-0.25 0 0");

   %objective = new AIObjective(AIODestroyObject)
   {
      dataBlock = "AIObjectiveMarker";
      description = "Destroy the " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %AIOlocation;
      offense = true;
      desiredEquipment = "Plasma PlasmaAmmo";
      buyEquipmentSet = "randomSet";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   if (%object.inBase) %objective.inBase = "true";
   if (%object.inRoom) %objective.inRoom = "true";

   %objective.position = %objective.location;
   return %objective;
}

function createDefaultMDestroy(%object, %weight1, %weight2)
{
   %objName = %object.getName();
   if (%objName $= "") %objName = %object;

   %AIOlocation = VectorAdd(%object.getWorldBoxCenter(), "0.25 0 0");

   %objective = new AIObjective(AIOMDestroyObject)
   {
      dataBlock = "AIObjectiveMarker";
      description = "MDestroy the " @ %object.getDataBlock().getName();
      targetObject = %objName;
      targetObjectId = %object;
      weightLevel1 = %weight1;
      weightLevel2 = %weight2;
      location = %AIOlocation;
      offense = true;
      desiredEquipment = "Plasma PlasmaAmmo";
      buyEquipmentSet = "HeavyAmmoSet";
   };

   if (%object.missionTypesList !$= "") %objective.gameType = %object.missionTypesList;
   if (%object.inBase) %objective.inBase = "true";
   if (%object.inRoom) %objective.inRoom = "true";

   %objective.position = %objective.location;
   return %objective;
}

//-----------------------------------------------------------------------------
// PART 3: MASTER CTF FLAG INTERFACE
//-----------------------------------------------------------------------------

function AIflagObjectiveInit(%flag)
{
   %homeTeam = %flag.team;
   %misType = (%flag.missionTypesList !$= "") ? %flag.missionTypesList : "all";

   %cleanFlagName = %flag.getName() $= "" ? %flag : %flag.getName();

   // -- OBJECTIVE: Base Defender --
   %objDef = new AIObjective(AIODefendLocation)
   {
      dataBlock = "AIObjectiveMarker";
      weightLevel1 = $AIWeightDefendFlag[1];
      weightLevel2 = $AIWeightDefendFlag[2];
      description = "Defend our flag";
      targetObject = %cleanFlagName;
      targetObjectId = %flag;
      location = %flag.getWorldBoxCenter();
      defense = true;
      desiredEquipment = "ShieldPack Plasma PlasmaAmmo";
      buyEquipmentSet = "HeavyShieldSet";
      ctfEmergency = "0";
      chat = "ChatSelfDefendFlag DefendBase";
      gameType = %misType;
   };
   %objDef.position = %objDef.location;
   addAIObjective(%homeTeam, %objDef);

   // -- OBJECTIVE: Sniper Position --
   %objSnipe = new AIObjective(AIODefendLocation)
   {
      dataBlock = "AIObjectiveMarker";
      weightLevel1 = $AIWeightDefendFlag[1] - 425;
      weightLevel2 = $AIWeightDefendFlag[2] - 500;
      description = "High priority laser flag defender";
      targetObject = %cleanFlagName;
      targetObjectId = %flag;
      location = VectorAdd(%flag.getWorldBoxCenter(), "0 0 1.0");
      defense = true;
      equipment = "EnergyPack SniperRifle";
      buyEquipmentSet = "LightEnergySniper";
      ctfEmergency = "0";
      chat = "ChatSelfDefendFlag DefendBase";
      gameType = %misType;
   };
   %objSnipe.position = %objSnipe.location;
   addAIObjective(%homeTeam, %objSnipe);

   // -- OBJECTIVE: Emergency Flag Patrol --
   %objEmergPat = new AIObjective(AIODensePatrol)
   {
      dataBlock = "AIObjectiveMarker";
      weightLevel1 = $AIWeightDefendFlag[1] - 175;
      weightLevel2 = $AIWeightDefendFlag[2] - 200;
      description = "EMERGENCY FlagDefensePatrol";
      targetObject = %cleanFlagName;
      targetObjectId = %flag;
      location = %flag.getWorldBoxCenter();
      defense = true;
      desiredEquipment = "ShieldPack Disc DiscAmmo";
      buyEquipmentSet = "HeavyShieldSet";
      ctfEmergency = "1";
      chat = "ChatSelfDefendFlag DefendBase";
      Path = "1";
      gameType = %misType;
   };
   %objEmergPat.position = %objEmergPat.location;
   addAIObjective(%homeTeam, %objEmergPat);
}
