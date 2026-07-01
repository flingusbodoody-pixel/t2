//******************************************************************************
//*   Station  -  Data Blocks                                                  *
//******************************************************************************
datablock EffectProfile(StationInventoryActivateEffect)
{
   effectname = "powered/inv_pad_on";
   minDistance = 5.0;
   maxDistance = 7.5;
};

datablock EffectProfile(StationVehicleActivateEffect)
{
   effectname = "powered/vehicle_screen_on2";
   minDistance = 3.0;
   maxDistance = 5.0;
};

datablock EffectProfile(StationVehicleDeactivateEffect)
{
   effectname = "powered/vehicle_screen_off";
   minDistance = 3.0;
   maxDistance = 5.0;
};

//datablock EffectProfile(MobileBaseInventoryActivateEffect)
//{
//   effectname = "misc/diagnostic_on";
//   minDistance = 3.0;
//};

datablock EffectProfile(StationAccessDeniedEffect)
{
   effectname = "powered/station_denied";
   minDistance = 3.0;
   maxDistance = 5.0;
};

datablock AudioProfile(StationInventoryActivateSound)
{
   filename = 	"fx/powered/inv_pad_on.wav";
   description = AudioClose3d;
   preload = 	 true;
   effect = StationInventoryActivateEffect;
};

datablock AudioProfile(MobileBaseInventoryActivateSound)
{
   filename    = "fx/vehicles/mpb_inv_station.wav";
   description = AudioClose3d;
   preload = true;
   effect = StationInventoryActivateEffect;
};

datablock AudioProfile(DepInvActivateSound)
{
   filename = 	"fx/powered/dep_inv_station.wav";
   description = AudioClose3d;
   preload = 	 true;
   effect = StationInventoryActivateEffect;
};

datablock AudioProfile(StationVehicleActivateSound)
{
   filename    = "fx/powered/vehicle_screen_on2.wav";
   description = AudioClosest3d;
   preload = true;
   effect = StationVehicleActivateEffect;
};

datablock AudioProfile(StationVehicleDeactivateSound)
{
   filename    = "fx/powered/vehicle_screen_off.wav";
   description = AudioClose3d;
   preload = true;
   effect = StationVehicleDeactivateEffect;
};

datablock AudioProfile(StationAccessDeniedSound)
{
   filename    = "fx/powered/station_denied.wav";
   description = AudioClosest3d;
   preload = true;
   effect = StationAccessDeniedEffect;
};

datablock AudioProfile(StationVehicleHumSound)
{
   filename    = "fx/powered/station_hum.wav";
   description = CloseLooping3d;
   preload = true;
};

datablock AudioProfile(StationInventoryHumSound)
{
   filename    = "fx/powered/station_hum.wav";
   description = CloseLooping3d;
   preload = true;
};

datablock StationFXPersonalData( PersonalInvFX )
{
   delay = 0;
   fadeDelay = 0.5;
   lifetime = 1.2;
   height = 2.5;
   numArcSegments = 10.0;
   numDegrees = 180.0;
   trailFadeTime = 0.5;
   leftRadius = 1.85;
   rightRadius = 1.85;
   leftNodeName = "FX1";
   rightNodeName = "FX2";
   texture[0] = "special/stationLight";
};


datablock DebrisData( StationDebris )
{
   explodeOnMaxBounce = false;
   elasticity = 0.40;
   friction = 0.5;
   lifetime = 17.0;
   lifetimeVariance = 0.0;
   minSpinSpeed = 60;
   maxSpinSpeed = 600;
   numBounces = 10;
   bounceVariance = 0;
   staticOnMaxBounce = true;
   useRadiusMass = true;
   baseRadius = 0.4;
   velocity = 9.0;
   velocityVariance = 4.5;
};             

datablock StaticShapeData(StationInventory) : StaticShapeDamageProfile
{  
   className = Station;
   catagory = "Stations";
   shapeFile = "station_inv_human.dts";
   maxDamage = 1.00;
   destroyedLevel = 1.00;
   disabledLevel = 0.70;
   explosion      = ShapeExplosion;
   expDmgRadius = 8.0;
   expDamage = 0.4;
   expImpulse = 1500.0;
   // don't allow this object to be damaged in non-team-based
   // mission types (DM, Rabbit, Bounty, Hunters)
   noIndividualDamage = true;
   dynamicType = $TypeMasks::StationObjectType;
   isShielded = true;
   energyPerDamagePoint = 75;
   maxEnergy = 50;
   rechargeRate = 0.35;
   doesRepair = true;
   humSound = StationInventoryHumSound;
   cmdCategory = "Support";
   cmdIcon = CMDStationIcon;
   cmdMiniIconName = "commander/MiniIcons/com_inventory_grey";
   targetNameTag = 'Inventory';
   targetTypeTag = 'Station';
   debrisShapeName = "debris_generic.dts";
   debris = StationDebris;
};
   
datablock StaticShapeData(StationAmmo) : StaticShapeDamageProfile
{  
   className = Station;
   catagory = "Stations";
//   shapeFile = "station_ammo.dts";
   shapeFile = "station_inv_human.dts";
   maxDamage = 1.00;
   destroyedLevel = 1.00;
   disabledLevel = 0.70;
   explosion      = ShapeExplosion;
   expDmgRadius = 8.0;
   expDamage = 0.4;
   expImpulse = 1500.0;
   // don't allow this object to be damaged in non-team-based
   // mission types (DM, Rabbit, Bounty, Hunters)
   noIndividualDamage = true;
   dynamicType = $TypeMasks::StationObjectType;
   isShielded = true;
   energyPerDamagePoint = 75;
   maxEnergy = 50;
   rechargeRate = 0.35;
   doesRepair = true;
   humSound = StationInventoryHumSound;
   cmdCategory = "Support";
   cmdIcon = CMDStationIcon;
   cmdMiniIconName = "commander/MiniIcons/com_inventory_grey";
   targetNameTag = 'Ammo';
   targetTypeTag = 'Station';
   debrisShapeName = "debris_generic.dts";
   debris = StationDebris;
};
   
datablock StaticShapeData(StationVehicle) : StaticShapeDamageProfile
{   
   className = Station;
   catagory = "Stations";
   shapeFile = "vehicle_pad_station.dts";
   maxDamage = 1.20;
   destroyedLevel = 1.20;
   disabledLevel = 0.84;
   explosion      = ShapeExplosion;
   expDmgRadius = 10.0;
   expDamage = 0.4;
   expImpulse = 1500.0;
   dynamicType = $TypeMasks::StationObjectType;
   isShielded = true;
   energyPerDamagePoint = 33;
   maxEnergy = 250;
   rechargeRate = 0.31;
   humSound = StationVehicleHumSound;
   // don't let these be damaged in Siege missions
   noDamageInSiege = true;
   cmdCategory = "Support";
   cmdIcon = CMDVehicleStationIcon;
   cmdMiniIconName = "commander/MiniIcons/com_vehicle_pad_inventory";
   targetTypeTag = 'Vehicle Station';
   debrisShapeName = "debris_generic.dts";
   debris = StationDebris;
};

datablock StaticShapeData(StationVehiclePad)
{   
   className = Station;
   catagory = "Stations";
   shapeFile = "vehicle_pad.dts";
   isInvincible = true;
   dynamicType = $TypeMasks::StaticObjectType;
   rechargeRate = 0.05;
   targetTypeTag = 'Vehicle Pad'; // z0dd - ZOD, 4/20/02. Bug fix, need this var.
};

//datablock StaticShapeData(StationAmmo)
//{   
//   className = Station;
//   catagory = "Stations";
//   shapeFile = "station_ammo.dts";
//   maxDamage = 1.0;
//   disabledLevel = 0.6;
//   destroyedLevel = 0.8;
//   icon = "CMDStationIcon";
//   dynamicType = $TypeMasks::StationObjectType;
//};

datablock StaticShapeData(MobileInvStation)
{  
   className = Station;
   catagory = "Stations";
   shapeFile = "station_inv_mpb.dts";
   icon = "CMDStationIcon";
   // don't allow this object to be damaged in non-team-based
   // mission types (DM, Rabbit, Bounty, Hunters)
   noIndividualDamage = true;

   dynamicType = $TypeMasks::StationObjectType;
   rechargeRate = 0.256;
   doesRepair = true;
};
 

//******************************************************************************
//*   Station  -  Functions                                                    *
//******************************************************************************

////////////////////////////////////////////////////////////////////////////////
/// -Inventory- ////////////////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////

/// -Inventory- ////////////////////////////////////////////////////////////////
//Function -- onAdd (%this, %obj)
//                %this = Object data block 
//                %obj = Object being added
//Decription -- Called when the object is added to the mission 
////////////////////////////////////////////////////////////////////////////////
function StationInventory::onAdd(%this, %obj)
{
   Parent::onAdd(%this, %obj);
   %obj.setRechargeRate(%obj.getDatablock().rechargeRate);
   %trigger = new Trigger()
   {
      dataBlock = stationTrigger;
      polyhedron = "-0.75 0.75 0.1 1.5 0.0 0.0 0.0 -1.5 0.0 0.0 0.0 2.3";
   };             
   MissionCleanup.add(%trigger);
   %trigger.setTransform(%obj.getTransform());
   %trigger.station = %obj;
   %trigger.mainObj = %obj;
   %trigger.disableObj = %obj;
   %obj.trigger = %trigger;
}

/// -Inventory- ////////////////////////////////////////////////////////////////
//Function -- stationReady(%data, %obj)
//                %data = Station Data Block 
//                %obj = Station Object 
//Decription -- Called when station has been triggered and animation is 
//              completed
////////////////////////////////////////////////////////////////////////////////
function StationInventory::stationReady(%data, %obj)
{
   //Display the Inventory Station GUI here
   %obj.notReady = 1;
   %obj.inUse = "Down";
   %obj.schedule(500,"playThread",$ActivateThread,"activate1");
   %player = %obj.triggeredBy;
   %energy = %player.getEnergyLevel();
   %max = %player.getDatablock().maxEnergy; // z0dd - ZOD, 4/20/02. Inv energy bug fix
   %player.setCloaked(true);
   %player.schedule(500, "setCloaked", false);              
   if (!%player.client.isAIControlled())
   {
      buyFavorites(%player.client);
      rpgHumanPlayerUseInventory(%player.client); //apply consumable and equipped items effects in RPG mode - roberto
   }

   %player.setEnergyLevel(mFloor(%player.getDatablock().maxEnergy * %energy / %max)); // z0dd - ZOD, 4/20/02. Inv energy bug fix
   %data.schedule( 500, "beginPersonalInvEffect", %obj );
}

function StationInventory::beginPersonalInvEffect( %data, %obj )
{
   if (!%obj.isDisabled())
   {
      %fx = new StationFXPersonal()
      {
         dataBlock = PersonalInvFX;
         stationObject    = %obj;
      };
   }
}

/// -Inventory- ////////////////////////////////////////////////////////////////
//Function -- stationFinished(%data, %obj)
//                %data = Station Data Block 
//                %obj = Station Object 
//Decription -- Called when player has left the station
////////////////////////////////////////////////////////////////////////////////
function StationInventory::stationFinished(%data, %obj)
{
   //Hide the Inventory Station GUI
}

/// -Inventory- ////////////////////////////////////////////////////////////////
//Function -- getSound(%data, %forward)
//                %data = Station Data Block 
//                %forward = direction the animation is playing
//Decription -- This sound will be played at the same time as the activate 
//              animation. 
////////////////////////////////////////////////////////////////////////////////
function StationInventory::getSound(%data, %forward)
{
   if(%forward)
      return "StationInventoryActivateSound";
   else
      return false;
}

/// -Inventory- ////////////////////////////////////////////////////////////////
//Function -- setPlayerPosition(%data, %obj, %trigger, %colObj)
//                %data = Station Data Block 
//                %obj = Station Object
//                %trigger = Stations trigger
//                %colObj = Object that is at the station 
//Decription -- Called when player enters the trigger.  Used to set the player
//              in the center of the station.
////////////////////////////////////////////////////////////////////////////////
function StationInventory::setPlayersPosition(%data, %obj, %trigger, %colObj)
{
   %vel = getWords(%colObj.getVelocity(), 0, 1) @ " 0";
   if((VectorLen(%vel) < 36) && (%obj.triggeredBy != %colObj)) // z0dd - ZOD, 12/09/02. global contact vel. Was 22.
   {
      %pos = %trigger.position;
      %colObj.setvelocity("0 0 0");
      %rot = getWords(%colObj.getTransform(),3, 6);
      %colObj.setTransform(getWord(%pos,0) @ " " @ getWord(%pos,1) @ " " @ getWord(%pos,2) + 0.8 @ " " @ %rot);//center player on object
      %colObj.setMoveState(true);
      %colObj.schedule(1600,"setMoveState", false);
      %colObj.setvelocity("0 0 0");
      return true;
   }
   return false;
}


///////////////////////////////////////////////////////////////////////////////
/// -Ammo- ////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////

function StationAmmo::onAdd(%this, %obj)
{
   Parent::onAdd(%this, %obj);
   %obj.setRechargeRate(%obj.getDatablock().rechargeRate);
   %trigger = new Trigger()
   {
      dataBlock = stationTrigger;
      polyhedron = "-0.75 0.75 0.1 1.5 0.0 0.0 0.0 -1.5 0.0 0.0 0.0 2.3";
   };             
   MissionCleanup.add(%trigger);
   %trigger.setTransform(%obj.getTransform());

   %trigger.station = %obj;
   %trigger.mainObj = %obj;
   %trigger.disableObj = %obj;
   %obj.trigger = %trigger;
}

//-------------------------------------------------------------------------------
function StationAmmo::stationReady(%data, %obj)
{
    //error("StationAmmo::stationReady");
    %obj.notReady = 1;
    %obj.inUse = "Down";
    %obj.setThreadDir($ActivateThread, true);
    %obj.schedule(100, "playThread", $ActivateThread, "activate1");
    %player = %obj.triggeredBy;
    %energy = %player.getEnergyLevel();
    //%player.setCloaked(true);
    //%player.schedule(500, "setCloaked", false);
    if (!%player.client.isAIControlled())
        getAmmoStationLovin(%player.client);
    //%data.schedule( 500, "beginPersonalInvEffect", %obj );
}

//-------------------------------------------------------------------------------
function StationAmmo::onEndSequence(%data, %obj, %thread)
{
    if(%thread == $ActivateThread)
    {
        %obj.setThreadDir($ActivateThread, false);
        %obj.playThread( $ActivateThread, "activate1");
        if(%obj.inUse $= "Up")
        {
            %data.stationReady(%obj);
            %player = %obj.triggeredBy;
            if(%data.doesRepair && !%player.stationRepairing && %player.getDamageLevel() != 0) {
                %oldRate = %player.getRepairRate();
                %player.setRepairRate(%oldRate + 0.00625);
                %player.stationRepairing = 1;
            }
        }
    }
   //Parent::onEndSequence(%data, %obj, %thread);
}

//-------------------------------------------------------------------------------
function StationAmmo::stationFinished(%data, %obj)
{
   //Hide the Inventory Station GUI
}

//-------------------------------------------------------------------------------
function StationAmmo::getSound(%data, %forward)
{
   if(%forward)
      return "StationInventoryActivateSound";
   else
      return false;
}

//-------------------------------------------------------------------------------
function StationAmmo::setPlayersPosition(%data, %obj, %trigger, %colObj)
{
   %vel = getWords(%colObj.getVelocity(), 0, 1) @ " 0";
   if((VectorLen(%vel) < 36) && (%obj.triggeredBy != %colObj)) // z0dd - ZOD, 12/09/02. global contact vel. Was 22.
   {
      %pos = %trigger.position;
      %colObj.setvelocity("0 0 0");
	%rot = getWords(%colObj.getTransform(),3, 6);
      %colObj.setTransform(getWord(%pos,0) @ " " @ getWord(%pos,1) @ " " @ getWord(%pos,2) + 0.8 @ " " @ %rot);//center player on object
      %colObj.setMoveState(true);
      %colObj.schedule(1600,"setMoveState", false);
      %colObj.setvelocity("0 0 0");
      return true;
   }
   return false;
}

////////////////////////////////////////////////////////////////////////////////
/// -Vehicle- //////////////////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////

/// -Vehicle- //////////////////////////////////////////////////////////////////
//Function -- onAdd (%this, %obj)
//                %this = Object data block 
//                %obj = Object being added
//Decription -- Called when the object is added to the mission 
////////////////////////////////////////////////////////////////////////////////

// z0dd - ZOD, 4/20/02. Not required, automatic parent call
//function StationVehicle::onAdd(%this, %obj)
//{
//   Parent::onAdd(%this, %obj);
//}

function StationVehicle::createTrigger(%this, %obj)
{
   // z0dd - ZOD, 4/20/02. This function used to be named "StationVehicle::onAdd" 
   // and was changed as part of the power bug fix.
   %trigger = new Trigger()
   {
      dataBlock = stationTrigger;
      polyhedron = "-0.75 0.75 0.0 1.5 0.0 0.0 0.0 -1.5 0.0 0.0 0.0 2.0";
   };             
   MissionCleanup.add(%trigger);
   %trigger.setTransform(%obj.getTransform());
   %trigger.station = %obj;
   %obj.trigger = %trigger;
}

/// -Vehicle- //////////////////////////////////////////////////////////////////
//Function -- stationReady(%data, %obj)
//                %data = Station Data Block 
//                %obj = Station Object 
//Decription -- Called when station has been triggered and animation is 
//              completed
////////////////////////////////////////////////////////////////////////////////
function StationVehicle::stationReady(%data, %obj)
{
   // Make sure none of the other popup huds are active:
   // ------------------------------------------------------------------------------------
   // z0dd - ZOD, 6/20/03. done elsewhere as a result of popping up veh station hud sooner
   //messageClient( %obj.triggeredBy.client, 'CloseHud', "", 'scoreScreen' );
   //messageClient( %obj.triggeredBy.client, 'CloseHud', "", 'inventoryScreen' );

   //Display the Vehicle Station GUI
   //commandToClient(%obj.triggeredBy.client, 'StationVehicleShowHud');
   // ------------------------------------------------------------------------------------
}

/// -Vehicle- //////////////////////////////////////////////////////////////////
//Function -- stationFinished(%data, %obj)
//                %data = Station Data Block 
//                %obj = Station Object 
//Decription -- Called when player has left the station
////////////////////////////////////////////////////////////////////////////////
function StationVehicle::stationFinished(%data, %obj)
{
   //Hide the Vehicle Station GUI
   if(!%obj.triggeredBy.isMounted())
      commandToClient(%obj.triggeredBy.client, 'StationVehicleHideHud');
   else
      commandToClient(%obj.triggeredBy.client, 'StationVehicleHideJustHud');
}

/// -Vehicle- //////////////////////////////////////////////////////////////////
//Function -- getSound(%data, %forward)
//                %data = Station Data Block 
//                %forward = direction the animation is playing
//Decription -- This sound will be played at the same time as the activate 
//              animation. 
////////////////////////////////////////////////////////////////////////////////
function StationVehicle::getSound(%data, %forward)
{
   if(%forward)
      return "StationVehicleActivateSound";
   else
      return "StationVehicleDeactivateSound";
}

/// -Vehicle- //////////////////////////////////////////////////////////////////
//Function -- setPlayerPosition(%data, %obj, %trigger, %colObj)
//                %data = Station Data Block 
//                %obj = Station Object
//                %trigger = Stations trigger
//                %colObj = Object that is at the station 
//Decription -- Called when player enters the trigger.  Used to set the player
//              in the center of the station.
////////////////////////////////////////////////////////////////////////////////
function StationVehicle::setPlayersPosition(%data, %obj, %trigger, %colObj)
{
   %vel = getWords(%colObj.getVelocity(), 0, 1) @ " 0";
   if((VectorLen(%vel) < 36) && (%obj.triggeredBy != %colObj)) // z0dd - ZOD, 12/09/02. global contact vel. Was 22.
   {
      %posXY = getWords(%trigger.getTransform(),0 ,1);
      %posZ = getWord(%trigger.getTransform(), 2);
      %rotZ =  getWord(%obj.getTransform(), 5);
      %angle =  getWord(%obj.getTransform(), 6);
	   %angle += 3.141592654;
      if(%angle > 6.283185308)
         %angle = %angle - 6.283185308;
      %colObj.setvelocity("0 0 0");
      %colObj.setTransform(%posXY @ " " @ %posZ + 0.2 @ " " @ "0 0 "  @ %rotZ @ " " @ %angle );//center player on object
      return true;
   }
   return false;
}

function StationVehiclePad::onAdd(%this, %obj)
{
   Parent::onAdd(%this, %obj);

   %obj.ready = true;
   %obj.setRechargeRate(%obj.getDatablock().rechargeRate);

   //-------------------------------------------------------------------------
   // z0dd - ZOD - Founder(founder@mechina.com), 4/20/02.
   // Total rewrite, schedule the vehicle station creation.
   // Don't create the station if the pad is hidden by the current mission type.
   //error("CURRENT MISSION TYPE: " @ $CurrentMissionType @ ", ALLOWED TYPE: " @ %obj.missionTypesList);
   if($CurrentMissionType $= %obj.missionTypesList || %obj.missionTypesList $="")
   %this.schedule(0, "createStationVehicle", %obj);
   //-------------------------------------------------------------------------
}

function StationVehiclePad::createStationVehicle(%data, %obj)
{
   // z0dd - ZOD - Founder(founder@mechina.com), 4/20/02
   // This code used to be called from StationVehiclePad::onAdd
   // This was changed so we can add the station to the mission group
   // so it gets powered properly and auto cleaned up at mission end

   // Get the v-pads mission group so we can place the station in it.
   %group = %obj.getGroup();

   // Set the default transform based on the vehicle pads slot
   %xform = %obj.getSlotTransform(0);
   %position = getWords(%xform, 0, 2);
   %rotation = getWords(%xform, 3, 5);
   %angle = (getWord(%xform, 6) * 180) / 3.14159;

   // Place these parameter's in the v-pad datablock located in mis file.
   // If the mapper doesn't move the station, use the default location.
   if(%obj.stationPos $= "" || %obj.stationRot $= "")
   {
      %pos = %position;
      %rot = %rotation @ " " @ %angle;
   }
   else
   {
      %pos = %obj.stationPos;
      %rot = %obj.stationRot;
   }

   %sv = new StaticShape() {
	scale = "1 1 1";
      dataBlock = "StationVehicle";
	lockCount = "0";
	homingCount = "0";
	team = %obj.team;
      position = %pos;
      rotation = %rot;
   };

   // Add the station to the v-pads mission group for cleanup and power.
   %group.add(%sv);
   %sv.setPersistent(false); // set the station to not save.

   // Apparently called to early on mission load done, call it now.
   %sv.getDataBlock().gainPower(%sv);

   // Create the trigger
   %sv.getDataBlock().createTrigger(%sv);
   %sv.pad = %obj;
   %obj.station = %sv;
   %sv.trigger.mainObj = %obj;
   %sv.trigger.disableObj = %sv;

   // Set the sensor group.
   if(%sv.getTarget() != -1)
      setTargetSensorGroup(%sv.getTarget(), %obj.team);

   //Remove unwanted vehicles
   if(%obj.scoutVehicle !$= "Removed")
	   %sv.vehicle[scoutvehicle] = true;
   if(%obj.assaultVehicle !$= "Removed")
	   %sv.vehicle[assaultVehicle] = true;
   if(%obj.mobileBaseVehicle !$= "Removed")
   {
      %sv.vehicle[mobileBasevehicle] = true;
      // z0dd - ZOD, 4/20/02. Enable MPB Teleporter.
      %sv.getDataBlock().createTeleporter(%sv, %group);
   }
   if(%obj.scoutFlyer !$= "Removed")
	   %sv.vehicle[scoutFlyer] = true;
   if(%obj.bomberFlyer !$= "Removed")
	   %sv.vehicle[bomberFlyer] = true;
   if(%obj.hapcFlyer !$= "Removed")
   	%sv.vehicle[hapcFlyer] = true;
}

function StationVehiclePad::onEndSequence(%data, %obj, %thread)
{
   if(%thread == $ActivateThread)
   {
      %obj.ready = true;
      %obj.stopThread($ActivateThread);
   }
   Parent::onEndSequence(%data, %obj, %thread);
}

////////////////////////////////////////////////////////////////////////////////
/// -Mobile Base Inventory- ////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////

/// -Mobile Base- //////////////////////////////////////////////////////////////
//Function -- onAdd (%this, %obj)
//                %this = Object data block 
//                %obj = Object being added
//Decription -- Called when the object is added to the mission 
////////////////////////////////////////////////////////////////////////////////
function MobileInvStation::onAdd(%this, %obj)
{
}

function MobileInvStation::createTrigger(%this, %obj)
{
   Parent::onAdd(%this, %obj);

   %obj.setRechargeRate(%obj.getDatablock().rechargeRate);
   %trigger = new Trigger()
   {
      dataBlock = stationTrigger;
      polyhedron = "-0.75 0.75 0.1 1.5 0.0 0.0 0.0 -1.5 0.0 0.0 0.0 2.3";
   };             
   MissionCleanup.add(%trigger);
   %trigger.setTransform(%obj.vehicle.getSlotTransform(2));

   %trigger.station = %obj;
   %trigger.mainObj = %obj;
   %trigger.disableObj = %obj;
   
   %obj.trigger = %trigger;
//   createTarget(%obj, 'Inventory Station', "", "", 'Station', 0, 0);
}

/// -Mobile Base- //////////////////////////////////////////////////////////////
//Function -- stationReady(%data, %obj)
//                %data = Station Data Block 
//                %obj = Station Object 
//Decription -- Called when station has been triggered and animation is 
//              completed
////////////////////////////////////////////////////////////////////////////////
function MobileInvStation::stationReady(%data, %obj)
{
   //Display the Inventory Station GUI here
   %obj.notReady = 1;
   %obj.inUse = "Down";
   %obj.schedule(200,"playThread",$ActivateThread,"activate1");
   %obj.getObjectMount().playThread($ActivateThread,"Activate");
   %player = %obj.triggeredBy;
   %energy = %player.getEnergyLevel();
   %player.setCloaked(true);
   %player.schedule(900, "setCloaked", false);
   if (!%player.client.isAIControlled())
   {
      buyFavorites(%player.client);
      rpgHumanPlayerUseInventory(%player.client); //apply consumable and equipped items effects in RPG mode - roberto
   }
   
   %player.setEnergyLevel(%energy);
}

/// -Mobile Base- //////////////////////////////////////////////////////////////
//Function -- stationFinished(%data, %obj)
//                %data = Station Data Block 
//                %obj = Station Object 
//Decription -- Called when player has left the station
////////////////////////////////////////////////////////////////////////////////
function MobileInvStation::stationFinished(%data, %obj)
{
   //Hide the Inventory Station GUI
}

/// -Mobile Base- //////////////////////////////////////////////////////////////
//Function -- getSound(%data, %forward)
//                %data = Station Data Block 
//                %forward = direction the animation is playing
//Decription -- This sound will be played at the same time as the activate 
//              animation. 
////////////////////////////////////////////////////////////////////////////////
function MobileInvStation::getSound(%data, %forward)
{
   if(%forward)
      return "MobileBaseInventoryActivateSound";
   else
      return false;
}

/// -Mobile Base- //////////////////////////////////////////////////////////////
//Function -- setPlayerPosition(%data, %obj, %trigger, %colObj)
//                %data = Station Data Block 
//                %obj = Station Object
//                %trigger = Stations trigger
//                %colObj = Object that is at the station 
//Decription -- Called when player enters the trigger.  Used to set the player
//              in the center of the station.
////////////////////////////////////////////////////////////////////////////////
function MobileInvStation::setPlayersPosition(%data, %obj, %trigger, %colObj)
{
   %vel = getWords(%colObj.getVelocity(), 0, 1) @ " 0";
   if((VectorLen(%vel) < 36) && (%obj.triggeredBy != %colObj)) // z0dd - ZOD, 12/09/02. global contact vel. Was 22.
   {
      %pos = %trigger.position;
      %colObj.setvelocity("0 0 0");
	%rot = getWords(%colObj.getTransform(),3, 6);
//      %colObj.setTransform(getWord(%pos,0) @ " " @ getWord(%pos,1) - 0.75 @ " " @ getWord(%pos,2)+0.7 @ " " @ %rot);//center player on object
      %colObj.setTransform(getWord(%pos,0) @ " " @ getWord(%pos,1) @ " " @ getWord(%pos,2)+0.8 @ " " @ %rot);//center player on object
      %colObj.setMoveState(true);
      %colObj.schedule(1600,"setMoveState", false);
      %colObj.setvelocity("0 0 0");
      return true;
   }
   return false;
}

function MobileInvStation::onDamage()
{
}

function MobileInvStation::damageObject(%data, %targetObject, %sourceObject, %position, %amount, %damageType)
{
   //If vehicle station is hit then apply damage to the vehicle
   %targetObject.getObjectMount().damage(%sourceObject, %position, %amount, %damageType);
}

////////////////////////////////////////////////////////////////////////////////
/// -Station Trigger- //////////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////

////-Station Trigger-///////////////////////////////////////////////////////////
//Function -- onEnterTrigger (%data, %obj, %colObj)
//                %data = Trigger Data Block 
//                %obj = Trigger Object 
//                %colObj = Object that collided with the trigger
//Decription -- Called when trigger has been triggered 
////////////////////////////////////////////////////////////////////////////////
function stationTrigger::onEnterTrigger(%data, %obj, %colObj)  
{
   //make sure it's a player object, and that that object is still alive
   if(%colObj.getDataBlock().className !$= "Armor" || %colObj.getState() $= "Dead")
      return;

   // z0dd - ZOD, 7/13/02 Part of hack to keep people from mounting 
   // vehicles in disallowed armors.
   if(%obj.station.getDataBlock().getName() !$= "StationVehicle")
      %colObj.client.inInv = true;

   %colObj.inStation = true;
   commandToClient(%colObj.client,'setStationKeys', true);
   if(Game.stationOnEnterTrigger(%data, %obj, %colObj))
   {
      //verify station.team is team associated and isn't on player's team
      if((%obj.mainObj.team != %colObj.client.team) && (%obj.mainObj.team != 0))
      {
         //%obj.station.playAudio(2, StationAccessDeniedSound);
         messageClient(%colObj.client, 'msgStationDenied', '\c2Access Denied -- Wrong team.~wfx/powered/station_denied.wav');
      }
      else if(%obj.disableObj.isDisabled())
      {
         messageClient(%colObj.client, 'msgStationDisabled', '\c2Station is disabled.');
      }
      else if(!%obj.mainObj.isPowered())
      {
         messageClient(%colObj.client, 'msgStationNoPower', '\c2Station is not powered.');
      }
      else if(%obj.station.notDeployed)
      {
         messageClient(%colObj.client, 'msgStationNotDeployed', '\c2Station is not deployed.');
      }
      else if(%obj.station.triggeredBy $= "")
      {
         if(%obj.station.getDataBlock().setPlayersPosition(%obj.station, %obj, %colObj))
         {
            messageClient(%colObj.client, 'CloseHud', "", 'inventoryScreen');
            commandToClient(%colObj.client, 'TogglePlayHuds', true);
            %obj.station.triggeredBy = %colObj;
            %obj.station.getDataBlock().stationTriggered(%obj.station, 1);
            %colObj.station = %obj.station;
            %colObj.lastWeapon = ( %colObj.getMountedImage($WeaponSlot) == 0 ) ? "" : %colObj.getMountedImage($WeaponSlot).item;
            %colObj.unmountImage($WeaponSlot);
         }
      }
   }
}

////-Station Trigger-///////////////////////////////////////////////////////////
//Function -- onLeaveTrigger (%data, %obj, %colObj)
//                %data = Trigger Data Block 
//                %obj = Trigger Object 
//                %colObj = Object that collided with the trigger
//Decription -- Called when trigger has been untriggered
////////////////////////////////////////////////////////////////////////////////
function stationTrigger::onLeaveTrigger(%data, %obj, %colObj)
{
   if(%colObj.getDataBlock().className !$= "Armor")
      return;

   // z0dd - ZOD, 7/13/02 Part of hack to keep people from mounting 
   // vehicles in disallowed armors.
   %colObj.client.inInv = false;

   %colObj.inStation = false;
   commandToClient(%colObj.client,'setStationKeys', false);
   if(%obj.station)
   {
      if(%obj.station.triggeredBy == %colObj)
      {
         %obj.station.getDataBlock().stationFinished(%obj.station);
         %obj.station.getDataBlock().endRepairing(%obj.station);
         %obj.station.triggeredBy = "";
         %obj.station.getDataBlock().stationTriggered(%obj.station, 0);
               
         if(!%colObj.teleporting)
            %colObj.station = "";

         if(%colObj.getMountedImage($WeaponSlot) == 0 && !%colObj.teleporting)
	   {
	      if(%colObj.inv[%colObj.lastWeapon])
	         %colObj.use(%colObj.lastWeapon);
	      else
               %colObj.selectWeaponSlot( 0 );
	   }
      }
   }
}

////-Station Trigger-///////////////////////////////////////////////////////////
//Function -- stationTriggered(%data, %obj, %isTriggered)
//                %data = Station Data Block 
//                %obj = Station Object 
//                %isTriggered = 1 if triggered; 0 if status changed to 
//                               untriggered
//Decription -- Called when a "station trigger" has been triggered or 
//              untriggered
////////////////////////////////////////////////////////////////////////////////
function Station::stationTriggered(%data, %obj, %isTriggered)
{
   if(%isTriggered)
   {
      // ----------------------------------------------------------------------------
      // z0dd - ZOD, 6/20/03. Pop up veh station hud when player steps on veh pad
      if(%obj.getDataBlock().getName() $= StationVehicle)
      {
         messageClient( %obj.triggeredBy.client, 'CloseHud', "", 'scoreScreen' );
         messageClient( %obj.triggeredBy.client, 'CloseHud', "", 'inventoryScreen' );
         commandToClient(%obj.triggeredBy.client, 'StationVehicleShowHud');
      }
      // ----------------------------------------------------------------------------
      
      %obj.setThreadDir($ActivateThread, TRUE);
      %obj.playThread($ActivateThread,"activate");	
      %obj.playAudio($ActivateSound, %data.getSound(true));
      %obj.inUse = "Up";
   }
   else
   {
      if(%obj.getDataBlock().getName() !$= StationVehicle)
      {
         %obj.stopThread($ActivateThread);
         if(%obj.getObjectMount())
            %obj.getObjectMount().stopThread($ActivateThread);
         %obj.inUse = "Down";
      }
      else
      {
         %obj.setThreadDir($ActivateThread, FALSE);
         %obj.playThread($ActivateThread,"activate");
         %obj.playAudio($ActivateSound, %data.getSound(false));
         %obj.inUse = "Down";
      }                            
   }
}
                                
////-Station-///////////////////////////////////////////////////////////////////
//Function -- onEndSequence(%data, %obj, %thread)
//                %data = Station Data Block 
//                %obj = Station Object
//                %thread = Thread number that the animation is associated 
//                          with / running on. 
//Decription -- Called when an animation sequence is finished playing
////////////////////////////////////////////////////////////////////////////////
function Station::onEndSequence(%data, %obj, %thread)
{
   if(%thread == $ActivateThread)
   {
      if(%obj.inUse $= "Up")
      {
         %data.stationReady(%obj);
         %player = %obj.triggeredBy;
	      if(%data.doesRepair && !%player.stationRepairing && %player.getDamageLevel() != 0) {
	         %oldRate = %player.getRepairRate();
	         %player.setRepairRate(%oldRate + 0.00625);
	         %player.stationRepairing = 1;
	      }
      }
      else
      {
         if(%obj.getDataBlock().getName() !$= MobileInvStation)
         {
            %obj.stopThread($ActivateThread);
            %obj.inUse = "Down";
         }
      }
   }
   Parent::onEndSequence(%data, %obj, %thread);
}

////-Station-///////////////////////////////////////////////////////////////////
//Function -- onCollision(%data, %obj, %colObj)
//                %data = Station Data Block 
//                %obj = Station Object 
//                %colObj = Object that collided with the station
//Decription -- Called when an object collides with a station
////////////////////////////////////////////////////////////////////////////////
function Station::onCollision(%data, %obj, %colObj)
{
	// Currently Not Needed
}

////-Station-///////////////////////////////////////////////////////////////////
//Function -- endRepairing(%data, %obj)
//                %data = Station Data Block 
//                %obj = Station Object 
//Decription -- Called to stop repairing the object
////////////////////////////////////////////////////////////////////////////////
function Station::endRepairing(%data, %obj)
{
   if(%obj.triggeredBy.stationRepairing)
   {
      %oldRate = %obj.triggeredBy.getRepairRate();
      %obj.triggeredBy.setRepairRate(%oldRate - 0.00625);
      %obj.triggeredBy.stationRepairing = 0;
   }
}

////-Station Trigger-///////////////////////////////////////////////////////////
//Function -- onTickTrigger(%data, %obj)
//                %data = Trigger Data Block 
//                %obj = Trigger Object 
//Decription -- Called every tick if triggered
////////////////////////////////////////////////////////////////////////////////
function stationTrigger::onTickTrigger(%data, %obj)
{
}

//******************************************************************************
//*   Station General  -  Functions                                            *
//******************************************************************************

//function Station::onGainPowerEnabled(%data, %obj)

function Station::onLosePowerDisabled(%data, %obj)
{
   Parent::onLosePowerDisabled(%data, %obj);

   // check to see if a player was using this station
   %occupied = %obj.triggeredBy;
   if(%occupied > 0)
   {
      if(%data.doesRepair)
         %data.endRepairing(%obj);
      // if it's a deployed station, stop "flashing panels" thread
      if(%data.getName() $= DeployedStationInventory)
         %obj.stopThread($ActivateThread);
      // reset some attributes
      %occupied.setCloaked(false);
      %occupied.station = "";
      %occupied.inStation = false;
      %obj.triggeredBy = "";
      // restore "toggle inventory hud" key
	commandToClient(%occupied.client,'setStationKeys', false);
      // re-mount last weapon or weapon slot 0
      if(%occupied.getMountedImage($WeaponSlot) == 0)
      {
         if(%occupied.inv[%occupied.lastWeapon])
            %occupied.use(%occupied.lastWeapon);
         else 
            %occupied.selectWeaponSlot( 0 );
      }
   }
}

// z0dd - ZOD, 4/20/02
// Pull these functions, they are unneeded because we changed the way
// Vehicle stations are added to the game, they are now treated the 
// same as any other mapper added object.
//function StationVehiclePad::gainPower(%data, %obj)
//{
//   %obj.station.setSelfPowered();
   // z0dd - ZOD, 4/20/02 Repower the MPB Teleporter
//   if(isObject(%obj.station.teleporter))
//      %obj.station.teleporter.setSelfPowered();
//   Parent::gainPower(%data, %obj);
//}

//function StationVehiclePad::losePower(%data, %obj)
//{
//   %obj.station.clearSelfPowered();
   // z0dd - ZOD, 4/20/02 Kill the telepoters power too
//   if(isObject(%obj.station.teleporter))
//      %obj.station.teleporter.clearSelfPowered();
//   Parent::losePower(%data, %obj);
//}

//---------------------------------------------------------------------------
// DeployedStationInventory:
//---------------------------------------------------------------------------

function DeployedStationInventory::stationReady(%data, %obj)
{
   %obj.notReady = 1;
   %player = %obj.triggeredBy;
   %obj.playThread($ActivateThread,"activate1");
   // function below found in inventoryHud.cs
   if (!%player.client.isAIControlled())
   {
      buyDeployableFavorites(%player.client);
      rpgHumanPlayerUseInventory(%player.client); //apply consumable and equipped items effects in RPG mode - roberto
   }
}

function DeployedStationInventory::stationFinished(%data, %obj)
{
}

function DeployedStationInventory::setPlayersPosition(%data, %obj, %trigger, %colObj)
{
   %vel = getWords(%colObj.getVelocity(), 0, 1) @ " 0";
   if((VectorLen(%vel) < 36) && (%obj.triggeredBy != %colObj)) // z0dd - ZOD, 12/09/02. global contact vel. Was 22.
   {
      // -------------------------------------------------
      // z0dd - ZOD, 4/14/02. No view change at remote inv
      %colObj.setvelocity("0 0 0");
      %colObj.setMoveState(true);
      %colObj.schedule(400,"setMoveState", false); // z0dd - ZOD, 4/27/02. Equip at remote inv in 1/4 base time. Was 1600
      return true;
      // -------------------------------------------------
   }
   return false;
}

function DeployedStationInventory::onDestroyed(%data, %obj, %prevState)
{
   // when a station is destroyed, we don't need its trigger any more
   %obj.trigger.delete();
   // decrement team deployed count for this item
   $TeamDeployedCount[%obj.team, InventoryDeployable]--;

   // z0dd - ZOD, 6/01/03. Delete the beacon too
   if(isObject(%obj.beacon))
      %obj.beacon.schedule(500, delete);

   %obj.schedule(700, "delete");
   Parent::onDestroyed(%data, %obj, %prevState);
}

/// -Deployable Inventory- //////////////////////////////////////////////////////////////
//Function -- getSound(%data, %forward)
//                %data = Station Data Block 
//                %forward = direction the animation is playing
//Decription -- This sound will be played at the same time as the activate 
//              animation. 
////////////////////////////////////////////////////////////////////////////////
function DeployedStationInventory::getSound(%data, %forward)
{
   if(%forward)
      return "DepInvActivateSound";
   else
      return false;
}


function rpgHumanPlayerUseInventory(%client)
{
   if ($Host::RPG_Active)
   {
      %clSim = %client.rpgDataSimset;
      %clPlayer = %client.player;

      %clSim.weapon_ammo_from_consumable_vis = 0;
      %clSim.engr_recovery_from_consumable_vis = 0;
      %clSim.extra_grenades_from_consumable_vis = 0;
      %clSim.extra_mines_from_consumable_vis = 0;
      %clSim.extra_healthkits_from_consumable_vis = 0;

      if (%clSim.weapon_ammo_from_consumable > 0 || %clSim.weapon_ammo_from_equip > 0)
      {
         %consumableBonusPercent = 0;

         //---INCREASED AMMO---
         if (%clPlayer.getInventory("Disc") > 0)
         {
            %ammoMultiplier = 1 + %clSim.weapon_ammo_from_consumable + %clSim.weapon_ammo_from_equip;
            %newAmmo = ( mfloor(%clPlayer.getInventory("DiscAmmo") * %ammoMultiplier) );

            if (%clSim.weapon_ammo_from_consumable > 0)
            {
               //this is so low ammo count weapons still get something
               if (%newAmmo <= 15)
               {
                  %newAmmo += 1; 
               }
               %consumableBonusPercent = %clSim.weapon_ammo_from_consumable * 100;
            }

            %origMaxAmmo = %clPlayer.getDatablock().max[DiscAmmo];
            %clPlayer.getDatablock().max[DiscAmmo] = %newAmmo;
            %clPlayer.setInventory(DiscAmmo, %newAmmo);
            %clPlayer.getDatablock().max[DiscAmmo] = %origMaxAmmo;
         }
         if (%clPlayer.getInventory("Mortar") > 0)
         {
            %ammoMultiplier = 1 + %clSim.weapon_ammo_from_consumable + %clSim.weapon_ammo_from_equip;
            %newAmmo = ( mfloor(%clPlayer.getInventory("MortarAmmo") * %ammoMultiplier) );
            if (%clSim.weapon_ammo_from_consumable > 0)
            {
               //this is so low ammo count weapons still get something
               if (%newAmmo <= 15)
               {
                  %newAmmo += 1; 
               }
               %consumableBonusPercent = %clSim.weapon_ammo_from_consumable * 100;
            }

            %origMaxAmmo = %clPlayer.getDatablock().max[MortarAmmo];
            %clPlayer.getDatablock().max[MortarAmmo] = %newAmmo;
            %clPlayer.setInventory(MortarAmmo, %newAmmo);
            %clPlayer.getDatablock().max[MortarAmmo] = %origMaxAmmo;
         }
         if (%clPlayer.getInventory("Chaingun") > 0)
         {
            %ammoMultiplier = 1 + %clSim.weapon_ammo_from_consumable + %clSim.weapon_ammo_from_equip;
            %newAmmo = ( mFloor(%clPlayer.getInventory("ChaingunAmmo") * %ammoMultiplier) );
            if (%clSim.weapon_ammo_from_consumable > 0)
            {
               //this is so low ammo count weapons still get something
               if (%newAmmo <= 15)
               {
                  %newAmmo += 1; 
               }
               %consumableBonusPercent = %clSim.weapon_ammo_from_consumable * 100;
            }
            %origMaxAmmo = %clPlayer.getDatablock().max[ChaingunAmmo];
            %clPlayer.getDatablock().max[ChaingunAmmo] = %newAmmo;
            %clPlayer.setInventory(ChaingunAmmo, %newAmmo);
            %clPlayer.getDatablock().max[ChaingunAmmo] = %origMaxAmmo;
         }
         if (%clPlayer.getInventory("Plasma") > 0)
         {
            %ammoMultiplier = 1 + %clSim.weapon_ammo_from_consumable + %clSim.weapon_ammo_from_equip;
            %newAmmo = ( mFloor(%clPlayer.getInventory("PlasmaAmmo") * %ammoMultiplier) );
            if (%clSim.weapon_ammo_from_consumable > 0)
            {
               //this is so low ammo count weapons still get something
               if (%newAmmo <= 15)
               {
                  %newAmmo += 1; 
               }
               %consumableBonusPercent = %clSim.weapon_ammo_from_consumable * 100;
            }
            %origMaxAmmo = %clPlayer.getDatablock().max[PlasmaAmmo];
            %clPlayer.getDatablock().max[PlasmaAmmo] = %newAmmo;
            %clPlayer.setInventory(PlasmaAmmo, %newAmmo);
            %clPlayer.getDatablock().max[PlasmaAmmo] = %origMaxAmmo;
         }
         if (%clPlayer.getInventory("GrenadeLauncher") > 0)
         {
            %ammoMultiplier = 1 + %clSim.weapon_ammo_from_consumable + %clSim.weapon_ammo_from_equip;
            %newAmmo = ( mFloor(%clPlayer.getInventory("GrenadeLauncherAmmo") * %ammoMultiplier) );
            if (%clSim.weapon_ammo_from_consumable > 0)
            {
               //this is so low ammo count weapons still get something
               if (%newAmmo <= 15)
               {
                  %newAmmo += 1; 
               }
               %consumableBonusPercent = %clSim.weapon_ammo_from_consumable * 100;
            }
            %origMaxAmmo = %clPlayer.getDatablock().max[GrenadeLauncherAmmo];
            %clPlayer.getDatablock().max[GrenadeLauncherAmmo] = %newAmmo;
            %clPlayer.setInventory(GrenadeLauncherAmmo, %newAmmo);
            %clPlayer.getDatablock().max[GrenadeLauncherAmmo] = %origMaxAmmo;
         }
         if (%clPlayer.getInventory("MissileLauncher") > 0)
         {
            %ammoMultiplier = 1 + %clSim.weapon_ammo_from_consumable + %clSim.weapon_ammo_from_equip;
            %newAmmo = ( mFloor(%clPlayer.getInventory("MissileLauncherAmmo") * %ammoMultiplier) );
            %newAmmo += 1; //missile launcher gets an additional missile from equips because of it's low ammo count
            if (%clSim.weapon_ammo_from_consumable > 0)
            {
               //this is so low ammo count weapons still get something
               if (%newAmmo <= 15)
               {
                  %newAmmo += 1; 
               }
               %consumableBonusPercent = %clSim.weapon_ammo_from_consumable * 100;
            }
            %origMaxAmmo = %clPlayer.getDatablock().max[MissileLauncherAmmo];
            %clPlayer.getDatablock().max[MissileLauncherAmmo] = %newAmmo;
            %clPlayer.setInventory(MissileLauncherAmmo, %newAmmo);
            %clPlayer.getDatablock().max[MissileLauncherAmmo] = %origMaxAmmo;
         }

         
         if (%consumableBonusPercent > 0) 
         {
         	%clSim.weapon_ammo_from_consumable_vis = %clSim.weapon_ammo_from_consumable;
            %clSim.weapon_ammo_from_consumable = 0;
            if (%clSim.unused_consumables >= 1)
            {
            	%clSim.unused_consumables--;
            }
            messageClient(%client, 'MsgClient', '~wfx/bonuses/nouns/special1.wav');
            bottomPrint(%client, "<color:FFFF00>\Consumable used: +" @ %consumableBonusPercent @ "% weapon ammo!", 6, 2);
         }

         $RPGStartSaving = 1;
      }
      //---ENERGY RECOVERY---
      if (%clSim.engr_recovery_from_consumable > 0 || %clSim.engr_recovery_from_equip > 0)
      {

         if (%clPlayer.getInventory("EnergyPack") > 0)
         {
            %finalRecharge = ( (%clPlayer.getDataBlock().rechargeRate + 0.15) * (1 + %clSim.engr_recovery_from_consumable + %clSim.engr_recovery_from_equip) );
         }
         else
         {
            %finalRecharge = ( %clPlayer.getDataBlock().rechargeRate * (1 + %clSim.engr_recovery_from_consumable + %clSim.engr_recovery_from_equip) );
         }

         %clPlayer.setRechargeRate(%finalRecharge);

         
         if (%clSim.engr_recovery_from_consumable > 0)
         {
         	%clSim.engr_recovery_from_consumable_vis = %clSim.engr_recovery_from_consumable;
            if (%clSim.unused_consumables >= 1)
            {
            	%clSim.unused_consumables--;
            }
            %consumableBonusPercent = %clSim.engr_recovery_from_consumable * 100;
            messageClient(%client, 'MsgClient', '~wfx/bonuses/nouns/special1.wav');
            bottomPrint(%client, "<color:FFFF00>\Consumable used: +" @ %consumableBonusPercent @ "% energy recovery rate!", 6, 2);
            %clSim.engr_recovery_from_consumable = 0;
         }

         $RPGStartSaving = 1;
      }
      //---INCREASED GRENADE COUNT---
      if (%clSim.extra_grenades_from_equip > 0 || %clSim.extra_grenades_from_consumable > 0)
      {
         if (%clPlayer.getInventory("Grenade") > 0)
         {
            %newAmmo = ( %clPlayer.getInventory("Grenade") + %clSim.extra_grenades_from_equip + %clSim.extra_grenades_from_consumable );
            %origMaxAmmo = %clPlayer.getDatablock().max[Grenade];
            %clPlayer.getDatablock().max[Grenade] = %newAmmo;
            %clPlayer.setInventory(Grenade, %newAmmo);
            %clPlayer.getDatablock().max[Grenade] = %origMaxAmmo;
         }
         else if (%clPlayer.getInventory("FlareGrenade") > 0)
         {
            %newAmmo = ( %clPlayer.getInventory("FlareGrenade") + %clSim.extra_grenades_from_equip + %clSim.extra_grenades_from_consumable );
            %origMaxAmmo = %clPlayer.getDatablock().max[FlareGrenade];
            %clPlayer.getDatablock().max[FlareGrenade] = %newAmmo;
            %clPlayer.setInventory(FlareGrenade, %newAmmo);
            %clPlayer.getDatablock().max[FlareGrenade] = %origMaxAmmo;
         }
         else if (%clPlayer.getInventory("CameraGrenade") > 0)
         {
            %newAmmo = ( %clPlayer.getInventory("CameraGrenade") + %clSim.extra_grenades_from_equip + %clSim.extra_grenades_from_consumable );
            %origMaxAmmo = %clPlayer.getDatablock().max[CameraGrenade];
            %clPlayer.getDatablock().max[CameraGrenade] = %newAmmo;
            %clPlayer.setInventory(CameraGrenade, %newAmmo);
            %clPlayer.getDatablock().max[CameraGrenade] = %origMaxAmmo;
         }
         else if (%clPlayer.getInventory("ConcussionGrenade") > 0)
         {
            %newAmmo = ( %clPlayer.getInventory("ConcussionGrenade") + %clSim.extra_grenades_from_equip + %clSim.extra_grenades_from_consumable );
            %origMaxAmmo = %clPlayer.getDatablock().max[ConcussionGrenade];
            %clPlayer.getDatablock().max[ConcussionGrenade] = %newAmmo;
            %clPlayer.setInventory(ConcussionGrenade, %newAmmo);
            %clPlayer.getDatablock().max[ConcussionGrenade] = %origMaxAmmo;
         }
         else if (%clPlayer.getInventory("FlashGrenade") > 0)
         {
            %newAmmo = ( %clPlayer.getInventory("FlashGrenade") + %clSim.extra_grenades_from_equip + %clSim.extra_grenades_from_consumable );
            %origMaxAmmo = %clPlayer.getDatablock().max[FlashGrenade];
            %clPlayer.getDatablock().max[FlashGrenade] = %newAmmo;
            %clPlayer.setInventory(FlashGrenade, %newAmmo);
            %clPlayer.getDatablock().max[FlashGrenade] = %origMaxAmmo;
         }


         
         if (%clSim.extra_grenades_from_consumable > 0)
         {
         	%clSim.extra_grenades_from_consumable_vis = %clSim.extra_grenades_from_consumable;
            if (%clSim.unused_consumables >= 1)
            {
            	%clSim.unused_consumables--;
            }
            messageClient(%client, 'MsgClient', '~wfx/bonuses/nouns/special1.wav');
            bottomPrint(%client, "<color:FFFF00>\Consumable used: +" @ %clSim.extra_grenades_from_consumable @ " extra Grenades!", 6, 2);
            %clSim.extra_grenades_from_consumable = 0;
         }

         $RPGStartSaving = 1;
      }
      //---INCREASED MINES COUNT---
      if (%clSim.extra_mines_from_equip > 0 || %clSim.extra_mines_from_consumable > 0)
      {
         %newAmmo = ( %clPlayer.getInventory("Mine") + %clSim.extra_mines_from_equip + %clSim.extra_mines_from_consumable );
         %origMaxAmmo = %clPlayer.getDatablock().max[Mine];
         %clPlayer.getDatablock().max[Mine] = %newAmmo;
         %clPlayer.setInventory(Mine, %newAmmo);
         %clPlayer.getDatablock().max[Mine] = %origMaxAmmo;

         
         if (%clSim.extra_mines_from_consumable > 0)
         {
         	%clSim.extra_mines_from_consumable_vis = %clSim.extra_mines_from_consumable;
	        if (%clSim.unused_consumables >= 1)
	        {
	        	%clSim.unused_consumables--;
	        }
            messageClient(%client, 'MsgClient', '~wfx/bonuses/nouns/special1.wav');
            bottomPrint(%client, "<color:FFFF00>\Consumable used: +" @ %clSim.extra_mines_from_consumable @ " extra Mines!", 6, 2);
            %clSim.extra_mines_from_consumable = 0;
         }

         $RPGStartSaving = 1;
      }
      //---INCREASED HEALTH KITS COUNT---
      
      if (%clSim.extra_healthkits_from_consumable > 0)
      {
      	%clSim.extra_healthkits_from_consumable_vis = %clSim.extra_healthkits_from_consumable;
        if (%clSim.unused_consumables >= 1)
        {
        	%clSim.unused_consumables--;
        }
         %clPlayer.getDatablock().max[RepairKit] = 2;
         %clPlayer.setInventory(RepairKit, 2);
         %clPlayer.getDatablock().max[RepairKit] = 1;
         %clSim.extra_healthkits_from_consumable = 0;
         messageClient(%client, 'MsgClient', '~wfx/bonuses/nouns/special1.wav');
         bottomPrint(%client, "<color:FFFF00>\Consumable used: +1 extra Health Kit!", 6, 2);

         $RPGStartSaving = 1;
      }
   }
}

////////////////////////////////////////////////////////////////////////////////
/// z0dd - ZOD: Execute the MPB Teleporter code - //////////////////////////////
////////////////////////////////////////////////////////////////////////////////


exec("scripts/mpbTeleporter.cs");
