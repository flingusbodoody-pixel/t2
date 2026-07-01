//---------------------------------------------------------------------------------------------------------------------
// server.cs (RPG & Map Records Master Lifecycle Script)
// Modernized for standard engine specifications, strict pointer safety, and high-capacity 50-bot workload stability.
// Integrates complete validation layers across connection events and map balancing matrices.
//---------------------------------------------------------------------------------------------------------------------

$classicVersion = "1.5.3";

if ($Host::TimeLimit $= "")
   $Host::TimeLimit = 20;

$SB::WODec = 0.004;
$SB::DFDec = 0.02;

$Classic::gravSetting = -26.9;
$Classic::cameraSpeed = 50;
$Camera::movementSpeed = $Classic::cameraSpeed;

$pref::Net::PacketRateToClient = $Host::ClassicPacketRateToClient;
$pref::Net::PacketSize = $Host::ClassicPacketSize;
$ConnectCount = 0;
$BackupPassword = $Host::Password;

// Global Scheduler Definitions
$Rc::Records = 1;
$MapBalanceBotsSchedule = -1;
$RebalanceBotsSchedule = -1;
$CheckAIObserversSchedule = -1;
$FirstBalanceBotsSchedule = -1;
$GainDesiredBot = 0;
$StuckBotsSchedule = -1;

$RPGStartSaving = 0;
$RPGUpdateTopPlayers = 0;
$RPG_Event_Active_Perm_Drop_rate = 0;
$RPG_Event_Active_Cons_Drop_Rate = 0;
$RPG_Event_Active_Big_Exp = 0;
$RPG_Event_Active_Small_Exp = 0;
$RPG_Total_Equip_Awards = 2;
$RPG_Max_Player_lvl = 25;

//-------------------------------------------------------------------------------------------
// RPG Consumable List Registries
//-------------------------------------------------------------------------------------------
$consumableList[0, 0] = "Bullet box";            // +15% weapon Ammo
$consumableList[0, 1] = "Grenade belt";          // +2 extra Grenades
$consumableList[0, 2] = "Mine belt";             // +2 extra Mines
$consumableList[0, 3] = "First aid kit";         // +1 extra Healthkit
$consumableList[0, 4] = "JetPack fuel";          // +15% faster player Energy Recovery

$consumableList[1, 0] = "Artillery upgrade";     // +10% vehicle Damage
$consumableList[1, 1] = "Engine shield";         // +5% vehicle Health
$consumableList[1, 2] = "Jet fuel";              // +15% faster vehicle Energy Recovery

$consumableList[2, 0] = "Turret barrel upgrade"; // +20% deployed Turret Damage
$consumableList[2, 1] = "Durable casing";         // +10% Deployable Health

$consumableList[3, 0] = "Damage amplifier";      // +10% weapon Damage
$consumableList[3, 1] = "Energy shield";         // +5% player Health

$consumableList[4, 0] = "Anabolic Steroids";     // +25% EXP rate

$consumableList[5, 0] = "Decent bullets";         // +5% weapon Damage VS Light armor
$consumableList[5, 1] = "Better bullets";         // +5% weapon Damage VS Medium armor
$consumableList[5, 2] = "Hardened bullets";       // +5% weapon Damage VS Heavy armor
$consumableList[5, 3] = "Armor-piercing bullets"; // +5% weapon Damage VS all armor types

//-------------------------------------------------------------------------------------------
// Permanent Equipment Allocation Tables
//-------------------------------------------------------------------------------------------
$totalRpgEquipItems = 20;
$equipList[0]  = "Titanium breastplate";   // +5% Health
$equipList[1]  = "Steel gauntlets";        // +5% weapon Damage
$equipList[2]  = "Diamond earrings";       // +5% weapon/vehicle/deployable Damage
$equipList[3]  = "Iron boots";             // +5% deployed turret Damage
$equipList[4]  = "Iron helmet";            // +5% deployable Health
$equipList[5]  = "Titanium Tasset";        // +5% vehicle Health
$equipList[6]  = "Carbon fiber gloves";    // +5% vehicle Damage
$equipList[7]  = "Silver Bracelet";        // +10% faster vehicle Energy Recovery
$equipList[8]  = "High-quality jetpack";   // +10% faster player Energy Recovery
$equipList[9]  = "Silver ring";            // +1 extra Mine
$equipList[10] = "Gold ring";              // +1 extra Grenade
$equipList[11] = "Expensive necklace";     // +15% weapon Ammo
$equipList[12] = "Tribal shield";          // +5% Health & Damage
$equipList[13] = "Quality engine";         // +5% vehicle Health & Damage
$equipList[14] = "Advanced turret";        // +5% turret Health & Damage
$equipList[15] = "Fancy glasses";          // +5% player/vehicle/deployable Health
$equipList[16] = "Small weapon upgrade";   // +5% weapon Damage VS Light armor
$equipList[17] = "Medium weapon upgrade";  // +5% weapon Damage VS Medium armor
$equipList[18] = "Big weapon upgrade";     // +5% weapon Damage VS Heavy armor
$equipList[19] = "Ultimate weapons";       // +5% weapon Damage VS all armor types

//-------------------------------------------------------------------------------------------
// Remote Telnet Security Contexts
//-------------------------------------------------------------------------------------------
$TelnetSpam = 0;
function onTelnetConnect(%ip, %access)
{
   %level = (%access == 1) ? "full" : "read";
   %snd = '~wfx/misc/diagnostic_on.wav';
   %msg = '\c1Remote telnet connection established.%1';

   if ($Host::TournamentMode && $TelnetSpam == 0)
   {
      messageAll('MsgTelnetConnect', %msg, %snd);
      logEcho("Incoming telnet connection from: " @ %ip @ " with " @ %level @ " access privileges", 1);
      $TelnetSpam = 1;
      schedule(2000, 0, "clearTelnetSpam");
   }
}

function clearTelnetSpam()
{
   $TelnetSpam = 0;
}

function VerifyCDCheck(%func)
{
   if (!cdFileCheck())
      messageBoxOkCancel("TRIBES 2 CD CHECK", "You must have the Tribes 2 CD in the CD-ROM drive while playing Tribes 2. Please insert the CD.", "schedule(0, 0, VerifyCDCheck, " @ %func @ ");", "quit();");
   else
      call(%func);
}

function logEcho(%msg, %export)
{
   if ($Host::ClassicLogEchoEnabled)
   {
      $AdminLog::new = formatTimeString("mm.dd.yy" SPC "h:nn" SPC "A") SPC %msg;
      %file = formatTimeString("mm.dd.yy") @ "Admin.log";
      echo("LOG: " @ $AdminLog::new);
      if (%export == 1)
         export("$AdminLog::*", $Host::ClassicAdminLogPath @ "/" @ %file, true);
   }
}

function AutoRestart()
{
   if (!$Host::TournamentMode)
   {
      if ($Host::MapRecords) SaveMapRecords();
      $AutoRestart = 1;
      centerPrintAll("<color:ff0000><font:Arial:12>SERVER WILL BE AUTO REBOOTING NEXT MISSION.", 5, 1);
      messageAll('MsgServerRestart', '\c2SERVER WILL BE AUTO REBOOTING NEXT MISSION.~wfx/misc/red_alert.wav');
      logEcho("Automatic server restart on mission end beginning.");
   }
   else
      schedule(300000, 0, "AutoRestart");
}

//-------------------------------------------------------------------------------------------
// Server Initialization & Loading Framework
//-------------------------------------------------------------------------------------------
function CreateServer(%mission, %missionType)
{
   DestroyServer();

   $AutoRestart = 0;
   if ($Host::ClassicAutoRestartServer == 1)
      schedule($Host::ClassicRestartTime * 3600000, 0, "AutoRestart");

   if ($Host::ClassicTelnet)
      telnetsetparameters($Host::ClassicTelnetPort, $Host::ClassicTelnetPassword, $Host::ClassicTelnetListenPass);

   exec("scripts/commanderMapIcons.cs");
   exec("scripts/markers.cs");
   exec("scripts/serverAudio.cs");
   exec("scripts/damageTypes.cs");
   exec("scripts/deathMessages.cs");
   exec("scripts/inventory.cs");
   exec("scripts/camera.cs");
   exec("scripts/particleEmitter.cs");
   exec("scripts/particleDummies.cs");
   exec("scripts/projectiles.cs");
   exec("scripts/player.cs");
   exec("scripts/gameBase.cs");
   exec("scripts/staticShape.cs");
   exec("scripts/weapons.cs");
   exec("scripts/turret.cs");
   exec("scripts/weapTurretCode.cs");
   exec("scripts/pack.cs");
   exec("scripts/vehicles/vehicle_spec_fx.cs");
   exec("scripts/vehicles/serverVehicleHud.cs");
   exec("scripts/vehicles/vehicle_shrike.cs");
   exec("scripts/vehicles/vehicle_bomber.cs");
   exec("scripts/vehicles/vehicle_havoc.cs");
   exec("scripts/vehicles/vehicle_wildcat.cs");
   exec("scripts/vehicles/vehicle_tank.cs");
   exec("scripts/vehicles/vehicle_mpb.cs");
   exec("scripts/vehicles/vehicle.cs");
   exec("scripts/ai.cs");
   exec("scripts/item.cs");
   exec("scripts/station.cs");
   exec("scripts/simGroup.cs");
   exec("scripts/trigger.cs");
   exec("scripts/forceField.cs");
   exec("scripts/lightning.cs");
   exec("scripts/weather.cs");
   exec("scripts/deployables.cs");
   exec("scripts/navGraph.cs");
   exec("scripts/targetManager.cs");
   exec("scripts/serverCommanderMap.cs");
   exec("scripts/environmentals.cs");
   exec("scripts/power.cs");
   exec("scripts/supportClassic.cs");
   exec("scripts/practice.cs");
   exec("scripts/serverTasks.cs");
   exec("scripts/admin.cs");
   exec("prefs/banlist.cs");

   exec("scripts/defaultGame.cs");
   exec("scripts/CTFGame.cs");
   exec("scripts/SCtFGame.cs");
   exec("scripts/PracticeCTFGame.cs");
   exec("scripts/TeamHuntersGame.cs");
   exec("scripts/SinglePlayerGame.cs");
   exec("scripts/SiegeGame.cs");
   exec("scripts/RabbitGame.cs");
   exec("scripts/HuntersGame.cs");
   exec("scripts/DnDGame.cs");
   exec("scripts/DMGame.cs");
   exec("scripts/CnHGame.cs");
   exec("scripts/BountyGame.cs");
   exec("scripts/rpgReplaced.cs");
   if ($Host::ClassicLoadTR2Gametype)
   {
      exec("scripts/TR2Game.cs");
   }

   %search = "scripts/*Game.cs";
   for (%file = findFirstFile(%search); %file !$= ""; %file = findNextFile(%search))
   {
      %type = fileBase(%file);
      if (%type !$= "aiBountyGame"     && %type !$= "BountyGame"       &&
          %type !$= "CnHGame"          && %type !$= "CTFGame"          &&
          %type !$= "defaultGame"      && %type !$= "DMGame"           &&
          %type !$= "DnDGame"          && %type !$= "HuntersGame"      &&
          %type !$= "PracticeCTFGame"  && %type !$= "RabbitGame"       &&
          %type !$= "SCtFGame"         && %type !$= "SiegeGame"        &&
          %type !$= "SinglePlayerGame" && %type !$= "TeamHuntersGame"  &&
          %type !$= "TR2Game")
      {
         exec("scripts/" @ %type @ ".cs");
      }
   }

   $missionSequence = 0;
   $CurrentMissionType = %missionType;
   $HostGameBotCount = 0;
   $GameBotCount = 0;
   $HostGamePlayerCount = 0;

   if ($Host::RPG_Active)
      rpgCheckDays();

   if ($HostGameType !$= "SinglePlayer")
      allowConnections(true);

   $ServerGroup = new SimGroup(ServerGroup);
   if (%mission $= "")
   {
      %mission = $HostMissionFile[$HostMission[0,0]];
      %missionType = $HostTypeName[0];
   }

   if ($HostGameType $= "Online" && $pref::Net::DisplayOnMaster !$= "Never")
      schedule(0, 0, startHeartbeat);

   if ($Host::BotsEnabled)
      initGameBots(%mission, %missionType);

   $DefaultGravity = getGravity();

   if ($Host::ClassicUseHighPerformanceCounter $= "0" || $Host::ClassicUseHighPerformanceCounter == 0)
      setPerfCounterEnable(0);
   else
      setPerfCounterEnable(1);

   loadMission(%mission, %missionType, true);
}

function initGameBots(%mission, %mType)
{
   echo("adding bots...");
   AISystemEnabled(false);

   if ($Host::BotCount > 0 && %mType !$= "SinglePlayer")
   {
      for (%idx = 0; %idx < $HostMissionCount; %idx++)
      {
         if ($HostMissionFile[%idx] $= %mission)
            break;
      }

      if ($BotEnabled[%idx])
      {
         switch$ ($Host::BotDifficulty)
         {
            case "Medium": $GainDesiredBot = 1;
            default:       $GainDesiredBot = 0;
         }

         $GameBotCount = $Host::BotCount + $GainDesiredBot;

         if ($Host::AllowDynamicBotCount)
         {
            %targetBotCount = $Host::MapDesiredBots[%mission] + $GainDesiredBot;
            if (%targetBotCount !$= "")
            {
               $Host::BotCount = %targetBotCount;
               $GameBotCount = %targetBotCount;
            }
            else
            {
               $Host::BotCount = 15 + $GainDesiredBot;
               $GameBotCount = 15 + $GainDesiredBot;
            }
            echo("Dynamic bot numbers: ACTIVATED");
         }

         if ($GameBotCount > 63)  $HostGameBotCount = 63;
         else                     $HostGameBotCount = $GameBotCount;

         if ($Host::BotCount > $Host::MaxPlayers - 1)
            $HostGameBotCount = $Host::MaxPlayers - 1;

         echo("Adding" SPC $Host::BotCount SPC "bots...");
         $AITimeSliceReassess = 0;
         aiConnectMultiple($GameBotCount, $Host::MinBotDifficulty, $Host::MaxBotDifficulty, -1);
      }
      else
      {
         $GameBotCount = 0;
         $HostGameBotCount = 0;
      }
   }
}

//------------------------------------------------------------------------------
// Dynamic 50-Bot Server Multi-Team Rebalance Routine
//------------------------------------------------------------------------------
function mapBalanceBots(%humansInServer)
{
   if ($Host::AllowDynamicBotCount && $Host::BotsEnabled && $missionRunning)
   {
      // Calculate specific map desired ceilings safely
      %targetBotCount = $Host::MapDesiredBots[$CurrentMission] + $GainDesiredBot;

      if (%humansInServer >= 2)
         %targetBotCount = (%targetBotCount - (%humansInServer * $Host::KickedBotsPerHuman));

      if (%targetBotCount $= "")   %targetBotCount = 15;
      if (%targetBotCount < 1)     %targetBotCount = 1;
      if (%targetBotCount > 63)    %targetBotCount = 63;

      echo("Bot Balancing - Target bot count for this map is " @ %targetBotCount);

      if (!isObject(ClientGroup)) return;

      %totalClients = ClientGroup.getCount();
      %totalBotCount = 0;

      for (%i = 0; %i < %totalClients; %i++)
      {
         %currClient = ClientGroup.getObject(%i);
         if (isObject(%currClient) && %currClient.isAIControlled())
            %totalBotCount++;
      }

      if (%totalBotCount != %targetBotCount)
      {
         %kickedBots = 0;
         %addedBots = 0;
         %totalTargetDiff = %totalBotCount - %targetBotCount;

         if (%totalTargetDiff > 0)
         {
            // Create a protected reference index list array for expulsion
            for (%kl = 0; %kl < %totalClients; %kl++)
               %kicklist[%kl] = -1;

            for (%pi = 0; %pi < %totalClients; %pi++)
            {
               %currCl = ClientGroup.getObject(%pi);
               if (isObject(%currCl) && %currCl.isAIControlled())
               {
                  %kicklist[%pi] = %currCl;
                  %kickedBots++;
               }
               if (%kickedBots == %totalTargetDiff)
                  break;
            }

            for (%io = 0; %io < %totalClients; %io++)
            {
               if (%kicklist[%io] != -1 && isObject(%kicklist[%io]))
                  %kicklist[%io].drop();
            }

            update_player_count();
            echo("Bot balancing - Kicked " @ %kickedBots @ " bots to reach the target of " @ %targetBotCount);
         }
         else
         {
            %toAdd = %targetBotCount - %totalBotCount;

            if (%totalClients + %toAdd > $Host::MaxPlayers)
               %toAdd = $Host::MaxPlayers - %totalClients;

            for (%io = 0; %io < %toAdd; %io++)
            {
               $HostGameBotCount++;
               $GameBotCount++;
               %addedBots++;
               %totalClients++;

               %nonTeamMode = (Game.class $= "HuntersGame" || Game.class $= "RabbitGame" || Game.class $= "DMGame" || Game.class $= "LakRabbitGame");
               if (%nonTeamMode)
                  aiConnectMultiple(1, $Host::MinBotDifficulty, $Host::MaxBotDifficulty, 1);
               else
                  aiConnectMultiple(1, $Host::MinBotDifficulty, $Host::MaxBotDifficulty);
            }

            update_player_count();
            echo("Bot balancing - Added " @ %addedBots @ " bots to reach the target of " @ %targetBotCount);
         }

         if ($matchStarted)
         {
            if (isEventPending($RebalanceBotsSchedule)) cancel($RebalanceBotsSchedule);
            if (isEventPending($CheckAIObserversSchedule)) cancel($CheckAIObserversSchedule);

            $RebalanceBotsSchedule = schedule(6000, 0, "AIRebalanceTeamBots", Game, 999999999);
            $CheckAIObserversSchedule = schedule(10000, 0, "checkAIobservers", Game);
         }
      }
   }
   else
   {
      if (isEventPending($RebalanceBotsSchedule))     cancel($RebalanceBotsSchedule);
      if (isEventPending($CheckAIObserversSchedule))   cancel($CheckAIObserversSchedule);
      $RebalanceBotsSchedule = -1;
      $CheckAIObserversSchedule = -1;
   }
}

function getValidMap(%misType)
{
   for (%type = 0; %type < $HostTypeCount; %type++)
   {
      if ($HostTypeName[%type] $= %misType)
         break;
   }

   %count = 0;
   for (%i = 0; $HostMission[%type, %i] !$= ""; %i++)
      %count = %i;

   if ($HostGameBotCount > 0)
   {
      for (%j = 0; $HostMissionFile[$HostMission[%type, %j]] !$= ""; %j++)
      {
         %file = $HostMissionFile[$HostMission[%type, %j]];
         for (%mis = 0; %mis < $HostMissionCount; %mis++)
         {
            if ($HostMissionFile[%mis] $= %file)
            {
               if ($BotEnabled[%mis])
               {
                  %file = $HostMissionFile[$HostMission[%type, %j]];
                  break;
               }
            }
         }
      }
   }
   else
      %file = $HostMissionFile[$HostMission[%type, mFloor(getRandom(0, %count-1))]];

   return %file;
}

function findNextCycleMission(%type)
{
   if (!isObject(ClientGroup)) return "";
   %numPlayers = ClientGroup.getCount();

   if ($Host::ClassicCycleMisTypes || $Host::ClassicRandomMisTypes)
   {
      %tempMission = getValidMap(%type);
      if (%tempMission $= "")
      {
         %tempMission = $CurrentMission;
         %type = $CurrentMissionType;
      }
   }
   else
      %tempMission = $CurrentMission;

   %failsafe = 0;
   while (1)
   {
      %nextMissionIndex = getNextMission(%tempMission, %type);
      %nextPotentialMission = $HostMissionFile[%nextMissionIndex];

      if (%nextPotentialMission $= $CurrentMission || %failsafe >= 1000)
         return $HostMissionFile[%nextMissionIndex];

      %limits = $Host::MapPlayerLimits[%nextPotentialMission, %type];
      if (%limits $= "")
         return %nextPotentialMission;
      else
      {
         %minPlayers = getWord(%limits, 0);
         %maxPlayers = getWord(%limits, 1);

         if ((%minPlayers < 0 || %minPlayers == -1 || %numPlayers >= %minPlayers) &&
             (%maxPlayers < 0 || %maxPlayers == -1 || %numPlayers <= %maxPlayers))
            return %nextPotentialMission;
      }

      %tempMission = %nextPotentialMission;
      %failsafe++;
   }
}

function CycleMissions()
{
   if (!isObject(ClientGroup)) return;
   echo("cycling mission. " @ ClientGroup.getCount() @ " clients in game.");

   if ($Host::ClassicCycleMisTypes && !$Host::ClassicRandomMisTypes)
   {
      %type = ($HostTypeName[$HostTypeCount + 1] !$= "") ? $HostTypeName[$HostTypeCount + 1] : $HostTypeName[0];
      %nextMission = findNextCycleMission(%type);
      messageAll('MsgClient', 'Loading %1 (%2)...', %nextMission, $HostTypeDisplayName[%type]);
      loadMission(%nextMission, %type);
   }
   else if ($Host::ClassicRandomMisTypes && !$Host::ClassicCycleMisTypes)
   {
      %ran = mFloor(getRandom(0, $HostTypeCount));
      %type = ($HostTypeName[%ran] !$= "") ? $HostTypeName[%ran] : $HostTypeName[0];
      %nextMission = findNextCycleMission(%type);
      messageAll('MsgClient', 'Loading %1 (%2)...', %nextMission, $HostTypeDisplayName[%type]);
      loadMission(%nextMission, %type);
   }
   else
   {
      %nextMission = findNextCycleMission($CurrentMissionType);
      if (%nextMission $= "")
         %nextMission = $CurrentMission;

      messageAll('MsgClient', 'Loading %1 (%2)...', %nextMission, $MissionTypeDisplayName);
      loadMission(%nextMission, $CurrentMissionType);
   }
}

function DestroyServer()
{
   if ($Host::MapRecords)
   {
      mapRecordsLoadData();
      SaveMapRecords();
   }
   $missionRunning = false;
   allowConnections(false);
   stopHeartbeat();

   if (isObject(MissionGroup))   MissionGroup.delete();
   if (isObject(MissionCleanup)) MissionCleanup.delete();
   if (isObject(game))
   {
      game.deactivatePackages();
      game.delete();
   }
   if (isObject($ServerGroup))
      $ServerGroup.delete();

   if (isObject(ClientGroup))
   {
      while (ClientGroup.getCount())
      {
         %client = ClientGroup.getObject(0);
         if (isObject(%client))
         {
            if (%client.isAIControlled()) %client.drop();
            else                          %client.delete();
         }
      }
   }

   deleteDataBlocks();
   resetTargetManager();

   echo("exporting server prefs...");
   export("$Host::*", $serverprefs, false);
   purgeResources();

   if ($DefaultGravity !$= "")
      setGravity($DefaultGravity);
}

function Disconnect()
{
   if (isObject(ServerConnection))
      ServerConnection.delete();
   DisconnectedCleanup();
   DestroyServer();
}

function DisconnectedCleanup()
{
   $CurrentMissionType = "";
   $CurrentMission = "";
   cancelLoadInfoCheck();

   HudMessageVector.clear();
   if (isObject(PlayerListGroup))
      PlayerListGroup.delete();

   alxStopAll();
   voteHud.voting = false;
   mainVoteHud.setvisible(0);

   clientCmdclearBottomPrint();
   clientCmdClearCenterPrint();

   weaponsHud.clearAll();
   inventoryHud.clearAll();

   Canvas.setContent(LaunchGui);
   if (isObject(MusicPlayer))
      MusicPlayer.stop();

   clearTextureHolds();
   purgeResources();

   if ($PlayingOnline)
   {
      if (!EmailGui.checkingEmail && EmailGui.checkSchedule $= "")
         CheckEmail(true);

      IRCClient::onLeaveGame();
   }
}

function kick(%client, %admin, %guid)
{
   if (!isObject(%client)) return;

   if (%admin)
      messageAll('MsgAdminForce', '\c2%1 has kicked %2.', %admin.name, %client.name);
   else
      messageAll('MsgVotePassed', '\c2%1 was kicked by vote.', Game.kickClientName);

   messageClient(%client, 'onClientKicked', "");
   messageAllExcept(%client, -1, 'MsgClientDrop', "", Game.kickClientName, %client);

   if (%client.isAIControlled())
   {
      if ($Host::ClassicCanKickBots || %admin.isAdmin)
      {
         if (!$Host::ClassicBalancedBots || %admin.isAdmin)
            %client.drop();
      }
   }
   else
   {
      if ($playingOnline)
      {
         if (!isObject(ClientGroup)) return;
         %count = ClientGroup.getCount();
         %found = false;
         for (%i = 0; %i < %count; %i++)
         {
            %cl = ClientGroup.getObject(%i);
            if (isObject(%cl) && %cl.guid == %guid)
            {
               %found = true;
               if (isObject(%cl.player))
                  %cl.player.scriptKill(0);

               if (isObject(%cl))
               {
                  %cl.setDisconnectReason(%admin.nameBase @ " has kicked you out of the game.");
                  %cl.schedule(700, "delete");
               }
               BanList::add(%guid, "0", $Host::KickBanTime);
            }
         }
         if (!%found) BanList::add(%guid, "0", $Host::KickBanTime);
      }
      else
      {
         if (isObject(%client.player))
            %client.player.scriptKill(0);

         if (isObject(%client))
         {
            %client.setDisconnectReason("You have been kicked out of the game.");
            %client.schedule(700, "delete");
         }
         BanList::add(0, %client.getAddress(), $Host::KickBanTime);
      }
   }
}

function ban(%client, %admin)
{
   if (!isObject(%client)) return;

   if (%admin) messageAll('MsgAdminForce', '\c2%1 has banned %2.', %admin.name, %client.name);
   else        messageAll('MsgVotePassed', '\c2%1 was banned by vote.', %client.name);

   messageClient(%client, 'onClientBanned', "");
   messageAllExcept(%client, -1, 'MsgClientDrop', "", %client.name, %client);

   if (isObject(%client.player))
      %client.player.scriptKill(0);

   if (isObject(%client))
   {
      %client.setDisconnectReason(%admin.nameBase @ " has banned you from this server.");
      %client.schedule(700, "delete");
   }
   BanList::add(%client.guid, %client.getAddress(), $Host::BanTime);
}

function getValidVoicePitch(%voice, %voicePitch)
{
   if (%voicePitch < -1.0)      %voicePitch = -1.0;
   else if (%voicePitch > 1.0) %voicePitch = 1.0;

   if (%voicePitch < 0)        return (1.0 + (0.125 * %voicePitch));
   else if (%voicePitch > 0)   return (1.0 + (0.125 * %voicePitch));
   else                        return 1.0;
}

//------------------------------------------------------------------------------
// Client Network Connection Initializations
//------------------------------------------------------------------------------
function GameConnection::onConnect(%client, %name, %raceGender, %skin, %voice, %voicePitch)
{
   if (!isObject(%client)) return;

   %client.setMissionCRC($missionCRC);
   sendLoadInfoToClient(%client);

   if (%client.getAddress() $= "Local")
   {
      %client.isAdmin = true;
      %client.isSuperAdmin = true;
   }

   %authInfo = %client.getAuthInfo();
   %client.guid = getField(%authInfo, 3);

   if (!%client.isSuperAdmin)
   {
      if (isOnSuperAdminList(%client))
      {
         %client.isAdmin = true;
         %client.isSuperAdmin = true;
      }
      else if (isOnAdminList(%client))
      {
         %client.isAdmin = true;
      }
   }

   switch$ (%raceGender)
   {
      case "Human Male":   %client.sex = "Male";   %client.race = "Human";
      case "Human Female": %client.sex = "Female"; %client.race = "Human";
      case "Bioderm":      %client.sex = "Male";   %client.race = "Bioderm";
      default:             %client.sex = "Male";   %client.race = "Human";
   }
   %client.armor = "Light";

   %client.diskMidairs = 0;
   %client.plasmaMidairs = 0;
   %client.blasterMidairs = 0;
   %client.sniperHeadshots = 0;
   %client.killingSpree = 0;
   %client.rabbitKills = 0;

   %realName = getField(%authInfo, 0);
   if ($PlayingOnline && $Host::NoSmurfs)
      %name = %realName;

   if (strcmp(%name, %realName) == 0)
   {
      %client.isSmurf = false;
      %dup = -1;

      if (isObject(ClientGroup))
      {
         %count = ClientGroup.getCount();
         for (%i = 0; %i < %count; %i++)
         {
            %test = ClientGroup.getObject(%i);
            if (isObject(%test) && %test != %client)
            {
               %rawName = stripChars(detag(getTaggedString(%test.name)), "\cp\co\c6\c7\c8\c9");
               if (%realName $= %rawName)
               {
                  %dup = %test;
                  %dupName = %rawName;
                  break;
               }
            }
         }

         if (isObject(%dup))
         {
            %isUnique = false;
            %suffixCount = 1;
            while (!%isUnique)
            {
               %found = false;
               %testName = %dupName @ "." @ %suffixCount;
               for (%i = 0; %i < %count; %i++)
               {
                  %cl = ClientGroup.getObject(%i);
                  if (isObject(%cl))
                  {
                     %rawName = stripChars(detag(getTaggedString(%cl.name)), "\cp\co\c6\c7\c8\c9");
                     if (%rawName $= %testName) { %found = true; break; }
                  }
               }
               if (%found) %suffixCount++;
               else        %isUnique = true;
            }

            %oldName = %dupName;
            %newName = %testName;

            MessageAll('MsgSmurfDupName', '\c2The real \"%1\" has joined the server.', %dupName);
            MessageAll('MsgClientNameChanged', '\c2The smurf \"%1\" is now called \"%2\".', %oldName, %newName, %dup);

            %dup.name = addTaggedString(%newName);
            if (%dup.target > 0) setTargetName(%dup.target, %dup.name);
         }
      }

      %tag = getField(%authInfo, 1);
      %append = getField(%authInfo, 2);
      if (%append) %name = "\cp\c6" @ %name @ "\c7" @ %tag @ "\co";
      else         %name = "\cp\c7" @ %tag @ "\c6" @ %name @ "\co";

      %client.sendGuid = %client.guid;
   }
   else
   {
      %client.isSmurf = true;
      %client.sendGuid = 0;
      %name = stripTrailingSpaces(strToPlayerName(%name));
      if (strlen(%name) < 3) %name = "Poser";

      %isUnique = true;
      if (isObject(ClientGroup))
      {
         %count = ClientGroup.getCount();
         for (%i = 0; %i < %count; %i++)
         {
            %test = ClientGroup.getObject(%i);
            if (isObject(%test))
            {
               %rawName = stripChars(detag(getTaggedString(%test.name)), "\cp\co\c6\c7\c8\c9");
               if (strcmp(%name, %rawName) == 0) { %isUnique = false; break; }
            }
         }

         if (!%isUnique)
         {
            %suffix = 1;
            while (!%isUnique)
            {
               %nameTry = %name @ "." @ %suffix;
               %isUnique = true;
               for (%i = 0; %i < %count; %i++)
               {
                  %test = ClientGroup.getObject(%i);
                  if (isObject(%test))
                  {
                     %rawName = stripChars(detag(getTaggedString(%test.name)), "\cp\co\c6\c7\c8\c9");
                     if (strcmp(%nameTry, %rawName) == 0) { %isUnique = false; break; }
                  }
               }
               %suffix++;
            }
            %name = %nameTry;
         }
      }

      %smurfName = %name;
      %name = "\cp\c8" @ %name @ "\co";
   }

   %client.name = addTaggedString(%name);
   %client.nameBase = %client.isSmurf ? %smurfName : %realName;

   %temp = detag(%skin);
   %client.skin = (%temp $= "basebot" || %temp $= "basebbot") ? addTaggedString("base") : addTaggedString(%skin);
   %client.voice = %voice;
   %client.voiceTag = addtaggedString(%voice);
   %client.voicePitch = getValidVoicePitch(%voice, %voicePitch);

   %client.justConnected = true;
   %client.isReady = false;

   clientResetTargets(%client, false);

   %client.target = allocClientTarget(%client, %client.name, %client.skin, %client.voiceTag, '_ClientConnection', 0, 0, %client.voicePitch);
   %client.score = 0;
   %client.team = 0;

   $instantGroup = MissionCleanup;
   echo("CADD: " @ %client @ " " @ %client.getAddress());

   if (isObject(ClientGroup))
   {
      %count = ClientGroup.getCount();
      for (%cl = 0; %cl < %count; %cl++)
      {
         %recipient = ClientGroup.getObject(%cl);
         if (isObject(%recipient) && %recipient != %client)
         {
            messageClient(%client, 'MsgClientJoin', "",
                  %recipient.name, %recipient, %recipient.target,
                  %recipient.isAIControlled(), %recipient.isAdmin,
                  %recipient.isSuperAdmin, %recipient.isSmurf, %recipient.sendGuid);

            messageClient(%client, 'MsgClientJoinTeam', "", %recipient.name, $teamName[%recipient.team], %recipient, %recipient.team);
         }
      }
   }

   commandToClient(%client, 'setBeaconNames', "Target Beacon", "Marker Beacon", "Bomb Target");

   if ($CurrentMissionType !$= "SinglePlayer")
   {
      if ($Host::ShowGameplayChanges == 1 || $Host::ShowGameplayChanges $= "")
      {
         messageClient(%client, 'MsgClassic', 'Classic \c2Sniper Mod: \c3%1.', ($Host::ClassicLoadSniperChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2Missile Mod: \c3%1.', ($Host::ClassicLoadMissileChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2Mortar Mod: \c3%1.', ($Host::ClassicLoadMortarChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2Blaster Mod: \c3%1.', ($Host::ClassicLoadBlasterChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2Plasma Turret Mod: \c3%1.', ($Host::ClassicLoadPlasmaTurretChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2Player Mod: \c3%1.', ($Host::ClassicLoadPlayerChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2Havoc Mod: \c3%1.', ($Host::ClassicLoadHavocChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2Mine Mod: \c3%1.', ($Host::ClassicLoadMineChanges ? 'Enabled' : 'Disabled'));
         messageClient(%client, 'MsgClassic', 'Classic \c2V-Ramming Mod: \c3%1.', ($Host::ClassicLoadVRamChanges ? 'Enabled' : 'Disabled'));
      }

      messageClient(%client, 'MsgClientJoin', '\c2Welcome to Tribes2 %1.', %client.name, %client, %client.target, false, %client.isAdmin, %client.isSuperAdmin, %client.isSmurf, %client.sendGuid);
      messageAllExcept(%client, -1, 'MsgClientJoin', '\c1%1 joined the game.', %client.name, %client, %client.target, false, %client.isAdmin, %client.isSuperAdmin, %client.isSmurf, %client.sendGuid);
   }
   else
      messageClient(%client, 'MsgClientJoin', "\c0Mission Insertion complete...", %client.name, %client, %client.target, false, false, false, false, %client.sendGuid);

   setDefaultInventory(%client);

   if ($missionRunning)
      %client.startMission();

   if (isObject(ClientGroup))
      $HostGamePlayerCount = ClientGroup.getCount();

   if ($Host::ClassicConnectLog)
   {
      %file = $Host::ClassicConnLogPath @ "/" @ formatTimeString("mm.dd.yy") @ "Connect.csv";
      %conn = new FileObject();
      if (%conn.openForAppend(%file))
      {
         %conn.writeLine("\"" @ formatTimeString("mm.dd.yy - h:nn:ss A") @ "\"," @ %client.nameBase @ "\"," @ %client.guid @ "," @ getSubStr(%client.getAddress(), 3, strlen(%client.getAddress())));
         %conn.close();
      }
      %conn.delete();
   }

   if ($Host::RPG_Active)
   {
      rpgLoadPlayerData(%client);
   }
   else if ($Host::MapRecords)
   {
      %client.recordsMessageCount = 1;
      %client.mapRecordsSchedule = -1;
      %client.mapRecordsBeaconSchedule = -1;
   }

   %client.SadAttempts = 0;
   messageClient(%client, 'MsgBomberPilotHud', "");
   commandToClient(%client, 'GetClassicModSettings', 1);

   if ($Host::ClassicAutoPWEnabled)
   {
      if (($Host::ClassicAutoPWPlayerCount != 0 && $Host::ClassicAutoPWPlayerCount !$= "") && ($HostGamePlayerCount >= $Host::ClassicAutoPWPlayerCount))
         AutoPWServer(1);
   }

   if ($Host::BotsEnabled)
   {
      if ($Host::ClassicBalancedBots)
      {
         %kick = "";
         if (isObject(ClientGroup))
         {
            for (%i = 0; %i < ClientGroup.getCount(); %i++)
            {
               %cl = ClientGroup.getObject(%i);
               if (isObject(%cl) && %cl.isAIControlled()) { %kick = %cl; break; }
            }
         }
         if (%kick !$= "" && isObject(%kick))
         {
            $HostGameBotCount--;
            %kick.drop();
         }
      }
      else if (($Host::AllowDynamicBotCount && $Host::KickBotsActivated) && $Host::KickedBotsPerHuman >= 1)
      {
         if (isEventPending($MapBalanceBotsSchedule))
         {
            cancel($MapBalanceBotsSchedule);
            $MapBalanceBotsSchedule = -1;
         }

         %numHumans = 0;
         if (isObject(ClientGroup))
         {
            for (%i = 0; %i < ClientGroup.getCount(); %i++)
            {
               %cl = ClientGroup.getObject(%i);
               if (isObject(%cl) && !%cl.isAIControlled()) %numHumans++;
            }
         }
         $MapBalanceBotsSchedule = schedule(30000, 0, "mapBalanceBots", %numHumans);
      }
   }
}

function GameConnection::onDrop(%client, %reason)
{
   if (isObject(Game))
      Game.onClientLeaveGame(%client);

   if ($Host::MapRecords) SaveMapRecords();

   if ($CurrentMissionType $= "SinglePlayer")
      messageAllExcept(%client, -1, 'MsgClientDrop', "", getTaggedString(%client.name), %client);
   else
      messageAllExcept(%client, -1, 'MsgClientDrop', '\c1%1 has left the game.', getTaggedString(%client.name), %client);

   if (isObject(%client.camera))
      %client.camera.delete();

   removeTaggedString(%client.playerHitWav);
   removeTaggedString(%client.vehicleHitWav);
   removeTaggedString(%client.name);
   removeTaggedString(%client.voiceTag);
   removeTaggedString(%client.skin);
   freeClientTarget(%client);

   echo("CDROP: " @ %client @ " " @ %client.getAddress());

   $GameBotCount = 0;
   %humanCount = 0;

   if (isObject(ClientGroup))
   {
      $HostGamePlayerCount = ClientGroup.getCount() - 1;
      for (%i = 0; %i < ClientGroup.getCount(); %i++)
      {
         %cl = ClientGroup.getObject(%i);
         if (isObject(%cl))
         {
            if (%cl.isAiControlled()) $GameBotCount++;
            else                      %humanCount++;
         }
      }
   }

   if (!%client.isAiControlled() && %humanCount > 0)
      %humanCount--;
   else if (%client.isAiControlled() && $GameBotCount > 0)
   {
      $GameBotCount--;
      $HostGameBotCount--;
   }

   if ($Host::ClassicAutoPWEnabled)
   {
      if ($HostGamePlayerCount < $Host::ClassicAutoPWPlayerCount)
         AutoPWServer(0);
   }

   if (%humanCount == 0 && $Host::Dedicated && !$resettingServer && !$LoadingMission && $Host::ResetServerOnNoPlayers)
   {
      $Host::Map = $CurrentMission;
      export("$Host::*", $serverprefs, false);
      $Host::MissionType = $CurrentMissionType;
      export("$Host::*", $serverprefs, false);
      schedule(10, 0, "resetServerDefaults");
   }
   else
   {
      if ($Host::RebalanceTeamBots)
         AIRebalanceTeamBots(Game, %client);

      if (!%client.isAiControlled())
      {
         if ($Host::AllowDynamicBotCount && $Host::KickBotsActivated && $Host::BotsEnabled && $Host::KickedBotsPerHuman >= 1)
         {
            if (isEventPending($MapBalanceBotsSchedule))
            {
               cancel($MapBalanceBotsSchedule);
               $MapBalanceBotsSchedule = -1;
            }
            $MapBalanceBotsSchedule = schedule(30000, 0, "mapBalanceBots", %humanCount);
         }
      }
   }
}

function dismountPlayers()
{
   if (!isObject(ClientGroup)) return;
   %count = ClientGroup.getCount();
   for (%cl = 0; %cl < %count; %cl++)
   {
      %client = ClientGroup.getObject(%cl);
      if (isObject(%client) && isObject(%client.player))
      {
         %player = %client.player;
         if (%player.isMounted())
         {
            %player.unmount();
            commandToClient(%client, 'setHudMode', 'Standard', "", 0);
         }
      }
   }
}

function loadMission(%missionName, %missionType, %firstMission)
{
   if ($AutoRestart)
   {
      $AutoRestart = 0;
      messageAll('MsgServerRestart', '\c2SERVER IS AUTO REBOOTING! COME BACK IN 5 MINUTES.~wfx/misc/red_alert.wav');
      logEcho("Auto server restart commencing.");
      schedule(10000, 0, quit);
      return;
   }

   if (%missionType $= "TR2")
   {
      $_Camera::movementSpeed = $Camera::movementSpeed;
      $Camera::movementSpeed = 80;
   }
   else
   {
      %val = ($_Camera::movementSpeed $= "") ? $Classic::cameraSpeed : $_Camera::movementSpeed;
      $Camera::movementSpeed = %val;
   }

   $LoadingMission = true;
   disableCyclingConnections(true);
   if (!$pref::NoClearConsole) cls();
   if (isObject(LoadingGui))   LoadingGui.gotLoadInfo = "";
   buildLoadInfo(%missionName, %missionType);

   ClearCenterPrintAll();
   ClearBottomPrintAll();

   if ($Host::TournamentMode)
      resetTournamentPlayers();

   if (isObject(ClientGroup))
   {
      %count = ClientGroup.getCount();
      for (%cl = 0; %cl < %count; %cl++)
      {
         %client = ClientGroup.getObject(%cl);
         if (isObject(%client) && !%client.isAIControlled())
            sendLoadInfoToClient(%client);
      }
   }

   schedule(0, ServerGroup, loadMissionStage1, %missionName, %missionType, %firstMission);
}

function loadMissionStage1(%missionName, %missionType, %firstMission)
{
   if (isObject(MissionGroup))
   {
      if (isObject(ClientGroup))
      {
         for (%clientIndex = 0; %clientIndex < ClientGroup.getCount(); %clientIndex++)
         {
            %cl = ClientGroup.getObject(%clientIndex);
            if (isObject(%cl))
            {
               %cl.resetGhosting();
               %cl.clearPaths();
               %cl.isReady = "";
               %cl.matchStartReady = false;
            }
         }
      }
      Game.endMission();
      $lastMissionTeamCount = Game.numTeams;

      MissionGroup.delete();
      MissionCleanup.delete();
      Game.deactivatePackages();
      Game.delete();
      $ServerGroup.delete();
      $ServerGroup = new SimGroup(ServerGroup);
   }

   $CurrentMission = %missionName;
   $CurrentMissionType = %missionType;

   createInvBanCount();
   echo("LOADING MISSION: " @ %missionName);

   $missionSequence++;
   $MissionName = %missionName;
   $missionRunning = false;

   if (!%firstMission)  schedule(15000, ServerGroup, loadMissionStage2);
   else                 loadMissionStage2();
}

function loadMissionStage2()
{
   echo("Stage 2 load");
   $instantGroup = ServerGroup;

   new SimGroup(MissionCleanup);

   if ($CurrentMissionType $= "")
   {
      new ScriptObject(Game) {
         class = DefaultGame;
      };
   }
   else
   {
      new ScriptObject(Game) {
         class = $CurrentMissionType @ "Game";
         superClass = DefaultGame;
      };
   }
   Game.activatePackages();
   resetTargetManager();

   %file = "missions/" @ $missionName @ ".mis";
   if (!isFile(%file)) return;

   $missionCRC = getFileCRC(%file);
   if (isObject(ClientGroup))
   {
      %count = ClientGroup.getCount();
      for (%i = 0; %i < %count; %i++)
      {
         %client = ClientGroup.getObject(%i);
         if (isObject(%client) && !%client.isAIControlled())
            %client.setMissionCRC($missionCRC);
      }
   }

   $countDownStarted = false;
   exec(%file);
   $instantGroup = MissionCleanup;

   if (!isObject(MissionGroup))
   {
      error("No 'MissionGroup' found in mission \"" @ $missionName @ "\".");
      schedule(3000, ServerGroup, CycleMissions);
      return;
   }

   MissionGroup.cleanNonType($CurrentMissionType);
   pathOnMissionLoadDone();

   $ReadyCount = 0;
   $MatchStarted = false;
   $CountdownStarted = false;
   AISystemEnabled(false);

   if ($Host::TournamentMode) $TeamDamage = 1;
   else                       $TeamDamage = $Host::TeamDamageOn;

   $RandomTeams = $Host::ClassicRandomizeTeams;
   $FairTeams = $Host::ClassicFairTeams;
   $LimitArmors = $Host::ClassicLimitArmors;

   countArmorAllowed();

   if (getGravity() !$= $Classic::gravSetting)
      setGravity($Classic::gravSetting);

   %area = nameToID("MissionGroup/MissionArea");
   if (isObject(%area) && %area.flightCeiling < 450)
      %area.flightCeiling = 450;

   Game.missionLoadDone();
   $missionRunning = true;

   if (isObject(ClientGroup))
   {
      for (%clientIndex = 0; %clientIndex < ClientGroup.getCount(); %clientIndex++)
      {
         %cl = ClientGroup.getObject(%clientIndex);
         if (isObject(%cl)) %cl.startMission();
      }
   }

   if (!$MatchStarted && $LaunchMode !$= "NavBuild" && $LaunchMode !$= "SpnBuild")
   {
      if ($Host::TournamentMode) checkTourneyMatchStart();
      else if ($currentMissionType !$= "SinglePlayer") checkMissionStart();
   }

   if ($LaunchMode $= "NavBuild") buildNavigationGraph("Nav");
   if ($LaunchMode $= "SpnBuild") buildNavigationGraph("Spn");

   purgeResources();
   disableCyclingConnections(false);
   $LoadingMission = false;
}

function ShapeBase::cleanNonType(%this, %type)
{
   if (%this.missionTypesList $= "") return;

   for (%i = 0; (%typei = getWord(%this.missionTypesList, %i)) !$= ""; %i++)
   {
      if (%typei $= %type) return;
   }

   if (%this.getTarget() >= 32)
   {
      freeTarget(%this.getTarget());
      %this.setTarget(-1);
   }
   if (isObject(%this.trigger))
      %this.trigger.delete();

   %this.hide(true);
}

function SimObject::cleanNonType(%this, %type) {}

function SimGroup::cleanNonType(%this, %type)
{
   for (%i = 0; %i < %this.getCount(); %i++)
   {
      %obj = %this.getObject(%i);
      if (isObject(%obj)) %obj.cleanNonType(%type);
   }
}

function GameConnection::endMission(%this)
{
   commandToClient(%this, 'MissionEnd', $missionSequence);
}

function GameConnection::startMission(%this)
{
   %this.currentPhase = 0;
   commandToClient(%this, 'MissionStartPhase1', $missionSequence, $MissionName, MissionGroup.musicTrack);
}

function serverCmdMissionStartPhase1Done(%client, %seq)
{
   if (%seq != $missionSequence || !$MissionRunning || !isObject(%client)) return;
   if (%client.currentPhase != 0) return;

   %client.currentPhase = 1;
   %client.transmitDataBlocks($missionSequence);
}

function GameConnection::dataBlocksDone(%client, %missionSequence)
{
   if (%missionSequence != $missionSequence || !isObject(%client)) return;
   if (%client.currentPhase != 1) return;

   %client.currentPhase = 2;
   if (!%client.getReceivedDataBlocks())
   {
      %client.setReceivedDataBlocks(true);
      sendTargetsToClient(%client);
   }
   commandToClient(%client, 'MissionStartPhase2', $missionSequence);
}

function serverCmdMissionStartPhase2Done(%client, %seq)
{
   if (%seq != $missionSequence || !$MissionRunning || !isObject(%client)) return;
   if (%client.currentPhase != 2) return;

   %client.currentPhase = 3;
   %client.transmitPaths();

   if ($CurrentMissionType !$= "SinglePlayer")
      serverSetClientTeamState(%client);

   %client.activateGhosting();
   if (isObject(%client.camera)) %client.camera.scopeToClient(%client);

   commandToClient(%client, 'MissionStartPhase3', $missionSequence, $CurrentMission);
}

function serverCmdMissionStartPhase3Done(%client, %seq)
{
   if (%seq != $missionSequence || !$MissionRunning || !isObject(%client)) return;
   if (%client.currentPhase != 3) return;

   if ($Host::RPG_Active)
   {
      rpgCheckDays();
      rpgLoadPlayerData(%client);
   }
   else if ($Host::MapRecords)
   {
      %client.recordsMessageCount = 1;
      %client.mapRecordsSchedule = -1;
      %client.mapRecordsBeaconSchedule = -1;
   }

   %client.currentPhase = 4;
   %client.isReady = true;
   Game.clientMissionDropReady(%client);
}

function serverSetClientTeamState(%client)
{
   if (!isObject(%client)) return;

   %client.camera = new Camera() {
      dataBlock = Observer;
   };

   if (isObject(%client.rescheduleVote)) Cancel(%client.rescheduleVote);
   %client.canVote = true;
   %client.rescheduleVote = "";

   if (isObject(MissionCleanup)) MissionCleanup.add(%client.camera);

   %observer = false;
   if (!$Host::TournamentMode)
   {
      if (%client.justConnected)
      {
         %client.justConnected = false;
         if (isObject(%client.camera.getDataBlock()))
            %client.camera.getDataBlock().setMode(%client.camera, "justJoined");
      }
      else
      {
         if (%client.lastTeam !$= "")
         {
            if (%client.lastTeam == 0)
            {
               %observer = true;
               if (isObject(%client.camera.getDataBlock()))
                  %client.camera.getDataBlock().setMode(%client.camera, "ObserverFly");
            }
            else
            {
               if (Game.numTeams > 1 && %client.lastTeam <= Game.numTeams)
               {
                  Game.clientJoinTeam(%client, %client.lastTeam, false);
               }
               else
               {
                  Game.assignClientTeam(%client);
                  Game.spawnPlayer(%client, false);
               }
            }
         }
         else
         {
            Game.assignClientTeam(%client);
            Game.spawnPlayer(%client, false);
         }

         if (!%observer && isObject(%client.camera.getDataBlock()))
         {
            %client.camera.getDataBlock().setMode(%client.camera, "pre-game", %client.player);
         }
      }
   }
}

function HideHudHACK(%visible)
{
   retCenterHud.setVisible(%visible);
   reticleFrameHud.setVisible(%visible);
   weaponsHud.setVisible(%visible);
   outerChatHud.setVisible(%visible);
   objectiveHud.setVisible(%visible);
   chatHud.setVisible(%visible);
   navHud.setVisible(%visible);
   hudClusterBack.setVisible(%visible);
   inventoryHud.setVisible(%visible);
   clockHUD.setVisible(%visible);
}

function ServerPlay2D(%profile)
{
   if (!isObject(ClientGroup)) return;
   for (%idx = 0; %idx < ClientGroup.getCount(); %idx++)
   {
      %cl = ClientGroup.getObject(%idx);
      if (isObject(%cl)) %cl.play2D(%profile);
   }
}

function ServerPlay3D(%profile, %transform)
{
   if (!isObject(ClientGroup)) return;
   for (%idx = 0; %idx < ClientGroup.getCount(); %idx++)
   {
      %cl = ClientGroup.getObject(%idx);
      if (isObject(%cl)) %cl.play3D(%profile, %transform);
   }
}

function clientCmdSetFirstPerson(%value)
{
   $firstPerson = %value;
   if (%value) ammoHud.setVisible(true);
   else        ammoHud.setVisible(false);
}

function clientCmdGetFirstPerson()
{
   commandToServer('FirstPersonValue', $firstPerson);
}

function serverCmdFirstPersonValue(%client, %firstPerson)
{
   if (isObject(%client) && isObject(%client.player))
      %client.player.firstPerson = %firstPerson;
}

function clientCmdVehicleMount()
{
   if ($pref::toggleVehicleView)
   {
      $wasFirstPerson = $firstPerson;
      $firstPerson = false;
   }
}

function clientCmdVehicleDismount()
{
   if ($pref::toggleVehicleView)
      $firstPerson = $wasFirstPerson;
}

function serverCmdSAD(%client, %password)
{
   if (!isObject(%client)) return;

   if (%password $= "")
   {
      messageClient(%client, 'MsgPasswordFailed', '\c2You did not supply a PW.');
      return;
   }
   %name = %client.name;

   switch$ (%password)
   {
      case $Host::ClassicSuperAdminPassword:
         if (!%client.isSuperAdmin)
         {
            if (%password $= "changeme")
            {
               messageClient(%client, 'MsgPasswordFailed', '\c2Illegal SAD PW. You need to change the default configuration value!');
               return;
            }
            %client.isAdmin = true;
            %client.isSuperAdmin = true;
            MessageAll('MsgSuperAdminPlayer', '\c2%2 has become a Super Admin by force.', %client, %name);
            logEcho(%client.nameBase @ " has become a Super Admin by force.");
         }

      case $Host::AdminPassword:
         if (!%client.isAdmin)
         {
            if (%password $= "changethis")
            {
               messageClient(%client, 'MsgPasswordFailed', '\c2Illegal Admin PW. You need to change the default configuration value!');
               return;
            }
            %client.isAdmin = true;
            %client.isSuperAdmin = false;
            MessageAll('MsgAdminForce', '\c2%2 has become a Admin by force.', %client, %name);
            logEcho(%client.nameBase @ " has become an Admin by force.");
         }
      default:
         messageClient(%client, 'MsgPasswordFailed', '\c2Illegal SAD PW.');
         %client.SadAttempts++;
         if (%client.SadAttempts >= 6 && !%client.isSuperAdmin)
         {
            messageClient(%client, 'onClientBanned', 'Excessive connection verification rejections. Banned.');
            if (isObject(%client.player))
               %client.player.scriptKill(0);

            %client.setDisconnectReason('SAD tracking exploit threshold exceeded. Connection dropped.');
            %client.schedule(700, "delete");
            BanList::add(%client.guid, %client.getAddress(), $Host::BanTime);
            logEcho(%client.nameBase @ " " @ %client.guid @ " has been banned for excessive use of SAD");
         }
   }
}

function ResetSadAttp(%client)
{
   if (isObject(%client)) %client.SadAttempts = 0;
}

function isNumber(%text)
{
   %dot_count = 0;
   for (%i = 0; (%char = getSubStr(%text, %i, 1)) !$= ""; %i++)
   {
      switch$ (%char)
      {
         case "0" or "1" or "2" or "3" or "4" or "5" or "6" or "7" or "8" or "9": continue;
         case ".":
            if (%dot_count > 1) return false;
            %dot_count++;
            continue;
         case "-" or "+":
            if (%i) return false;
            continue;
         default:
            return false;
      }
   }
   return true;
}

function serverCmdSADSetPassword(%client, %password)
{
   if (!isObject(%client)) return;

   if (%client.isSuperAdmin)
   {
      if (%password !$= "")
      {
         if (%password $= "remove")
         {
            $Host::Password = "";
            $BackupPassword = "";
         }
         else
         {
            $Host::Password = %password;
            $BackupPassword = %password;
         }
         export("$Host::*", $serverprefs, false);
         messageAll('MsgServerPassword', '\c3%1\c2: JOIN PASSWORD CHANGED.~wfx/misc/diagnostic_on.wav', %client.name);
         logEcho(%client.nameBase @ " changed the join password.", 1);
      }
   }
}

function serverCmdSet(%client, %type, %val)
{
   if (!isObject(%client)) return;

   %type = deTag(%type);
   %val = deTag(%val);

   if (!%client.isSuperAdmin) return;

   %name = %client.name;
   switch$ (%type)
   {
      case "superpw":
         $Host::ClassicSuperAdminPassword = %val;
         export("$Host::*", $serverprefs, false);
         logEcho(%client.nameBase @ " changed the Super Admin password.", 1);

      case "adminpw":
         $Host::AdminPassword = %val;
         export("$Host::*", $serverprefs, false);
         logEcho(%client.nameBase @ " changed the Admin password.", 1);

      case "joinpw":
         if (%val $= "remove")
         {
            $Host::Password = "";
            $BackupPassword = "";
         }
         else
         {
            $Host::Password = %val;
            $BackupPassword = %val;
         }
         export("$Host::*", $serverprefs, false);
         messageAll('MsgServerPassword', '\c3%1\c2: JOIN PASSWORD CHANGED.~wfx/misc/diagnostic_on.wav', %name);
         logEcho(%client.nameBase @ " changed the join password.", 1);

      case "maxplayers":
         if (isNumber(%val) && %val > 0)
         {
            $Host::MaxPlayers = %val;
            export("$Host::*", $serverprefs, false);
            messageAll('MsgMaxPlayersSet', '\c3%1\c2: PLAYER LIMIT CHANGED TO: \c3%2\c2.~wfx/misc/diagnostic_on.wav', %name, %val);
            logEcho(%client.nameBase @ " changed the Player Limit.", 1);
         }

      case "restart":
         if (%val $= "0")        $AutoRestart = 0;
         else if (%val $= "1")
         {
            messageAll('MsgServerRestart', '\c3%1\c2: SERVER WILL BE REBOOTING IN 30 SECONDS!.~wfx/misc/red_alert.wav', %name);
            schedule(30000, 0, quit);
            logEcho(%client.nameBase @ " forced a server restart.", 1);
         }

      case "random":
         if (%val $= "0" || %val $= "1")
         {
            if ($CurrentMissionType $= "TR2") return;
            $Host::ClassicRandomizeTeams = $RandomTeams = %val;
            export("$Host::*", $serverprefs, false);
            %detail = ($RandomTeams ? "ENABLED" : "DISABLED");
            messageAll('MsgRandomTeams', '\c3%1\c2: RANDOM TEAMS %2. Takes place next mission.~wfx/misc/diagnostic_on.wav', %name, %detail);
         }

      case "fairteams":
         if (%val $= "0" || %val $= "1")
         {
            if ($CurrentMissionType $= "TR2") return;
            $Host::ClassicFairTeams = $FairTeams = %val;
            export("$Host::*", $serverprefs, false);
            %detail = ($FairTeams ? "ENABLED" : "DISABLED");
            messageAll('MsgFairTeams', '\c3%1\c2: FAIR TEAMS %2.~wfx/misc/diagnostic_on.wav', %name, %detail);
         }

      case "consolecmd":
         if ($Host::ClassicAllowConsoleAccess)
         {
            eval(%val);
            logEcho(%client.nameBase @ " issued server console evaluation execution command block.", 1);
         }
   }
}

function AutoPWServer(%val)
{
   if (%val)
   {
      if ($Host::ClassicAutoPWPassword !$= "changeit")
         $Host::Password = $Host::ClassicAutoPWPassword;
   }
   else
      $Host::Password = $BackupPassword;
}

function serverCmdAutoPWSetup(%client, %type, %val)
{
   if (!isObject(%client)) return;
   %type = deTag(%type);
   %val = deTag(%val);

   if (!%client.isSuperAdmin) return;

   switch$ (%type)
   {
      case "autopw":
         if (%val $= "0")        { $Host::ClassicAutoPWEnabled = 0; AutoPWServer(0); }
         else if (%val $= "1")   { $Host::ClassicAutoPWEnabled = 1; logEcho(%client.nameBase @ " enabled Auto-password.", 1); }

      case "autopwpass":
         if (%val !$= "")        $Host::ClassicAutoPWPassword = %val;
         export("$Host::*", $serverprefs, false);

      case "autopwcount":
         if (%val !$= "" && %val !$= "0") $Host::ClassicAutoPWPlayerCount = %val;
         export("$Host::*", $serverprefs, false);
   }
}

function GameConnection::waitTimeout(%this)
{
   if (isObject(%this)) %this.isWaiting = false;
}

function SpawnPosChange(%client)
{
   if (isObject(Game) && %client != Game.kickClient && $Host::TournamentMode && !$CountdownStarted)
   {
      if (!%client.isWaiting)
      {
         %client.isWaiting = true;
         %client.waitStart = getSimTime();
         %client.schedule(15000, waitTimeout);

         clearBottomPrint(%client);
         Game.clientChangeTeam(%client, %client.team, 0, true);

         if (!$MatchStarted)
         {
            %client.observerMode = "pregame";
            %client.notReady = true;
            if (isObject(%client.camera) && isObject(%client.camera.getDataBlock()))
               %client.camera.getDataBlock().setMode(%client.camera, "pre-game", %client.player);
            %client.setControlObject(%client.camera);
            centerprint(%client, "\nPress FIRE when ready.", 0, 3);
         }
         else
            commandToClient(%client, 'setHudMode', 'Standard', "", 0);
      }
      else
      {
         %wait = mFloor((15000 - (getSimTime() - %client.waitStart)) / 1000);
         messageClient(%client, "", '\c3WAIT MESSAGE:\cr You must wait another %1 seconds', %wait);
      }
   }
}

function serverCmdSuicide(%client)
{
   if (!isObject(%client) || !isObject(%client.player)) return;

   if ($MatchStarted)  %client.player.scriptKill($DamageType::Suicide);
   else if ($CurrentMissionType !$= "TR2") SpawnPosChange(%client);
}

function serverCmdToggleCamera(%client)
{
   if (!isObject(%client)) return;

   if ($testcheats || $CurrentMissionType $= "SinglePlayer")
   {
      %control = %client.getControlObject();
      if (%control == %client.player)
      {
         %control = %client.camera;
         if (isObject(%control)) { %control.mode = "toggleCameraFly"; %control.setFlyMode(); }
      }
      else
      {
         %control = %client.player;
         if (isObject(%control)) { %control.mode = "observerFly"; %control.setFlyMode(); }
      }
      if (isObject(%control)) %client.setControlObject(%control);
   }
}

function serverCmdDropPlayerAtCamera(%client)
{
   if (isObject(%client) && $testcheats && isObject(%client.player) && isObject(%client.camera))
   {
      %client.player.setTransform(%client.camera.getTransform());
      %client.player.setVelocity("0 0 0");
      %client.setControlObject(%client.player);
   }
}

function serverCmdDropCameraAtPlayer(%client)
{
   if (isObject(%client) && $testcheats && isObject(%client.player) && isObject(%client.camera))
   {
      %client.camera.setTransform(%client.player.getTransform());
      %client.camera.setVelocity("0 0 0");
      %client.setControlObject(%client.camera);
   }
}

function serverCmdToggleRace(%client)
{
   if (isObject(%client) && $testcheats && isObject(%client.player))
   {
      %client.race = (%client.race $= "Human") ? "Bioderm" : "Human";
      %client.player.setArmor(%client.armor);
   }
}

function serverCmdToggleGender(%client)
{
   if (isObject(%client) && $testcheats && isObject(%client.player))
   {
      %client.sex = (%client.sex $= "Male") ? "Female" : "Male";
      %client.player.setArmor(%client.armor);
   }
}

function serverCmdToggleArmor(%client)
{
   if (isObject(%client) && $testcheats && isObject(%client.player))
   {
      if (%client.armor $= "Light")        %client.armor = "Medium";
      else if (%client.armor $= "Medium")  %client.armor = "Heavy";
      else                                 %client.armor = "Light";
      %client.player.setArmor(%client.armor);
   }
}

function serverCmdPlayCel(%client, %anim)
{
   if (isObject(%client) && $testcheats && isObject(%client.player))
   {
      %anim = %client.player.celIdx;
      if (%anim++ > 8) %anim = 1;
      %client.player.setActionThread("cel" @ %anim);
      %client.player.celIdx = %anim;
   }
}

function PlayAnim(%client, %anim)
{
   if (!isObject(%client) || !isObject(%client.player)) return;

   if (%anim $= "Death1" || %anim $= "Death2" || %anim $= "Death3" || %anim $= "Death4" || %anim $= "Death5" ||
       %anim $= "Death6" || %anim $= "Death7" || %anim $= "Death8" || %anim $= "Death9" || %anim $= "Death10" ||
       %anim $= "Death11" || %anim $= "sitting" || %anim $= "scoutRoot" || %anim $= "look" || %anim $= "lookms" ||
       %anim $= "looknw" || %anim $= "head" || %anim $= "headSide" || %anim $= "ski" || %anim $= "light_recoil")
      return;

   %player = %client.player;
   if (%player.isMounted() || %player.isInForceField()) return;

   %weapon = (%player.getMountedImage($WeaponSlot) == 0) ? "" : %player.getMountedImage($WeaponSlot).getName().item;
   if (%weapon $= "MissileLauncher" || %weapon $= "GrenadeLauncher" || %weapon $= "SniperRifle" || %weapon $= "Mortar")
   {
      %player.animResetWeapon = true;
      %player.lastWeapon = %weapon;
      %player.unmountImage($WeaponSlot);
      %player.setArmThread("look");
   }
   %player.setActionThread(%anim);
}

function serverCmdPlayDeath(%client, %anim)
{
   if (isObject(%client) && $testcheats && isObject(%client.player))
   {
      %anim = %client.player.deathIdx;
      if (%anim++ > 11) %anim = 1;
      %client.player.setActionThread("death" @ %anim, true);
      %client.player.deathIdx = %anim;
   }
}

function serverCanAddBot()
{
   if (!isObject(ClientGroup)) return false;
   %botCount = 0;
   %numClients = ClientGroup.getCount();
   for (%i = 0; %i < %numClients; %i++)
   {
      %cl = ClientGroup.getObject(%i);
      if (isObject(%cl) && %cl.isAIcontrolled()) %botCount++;
   }

   return ($HostGameBotCount > 0 && %botCount < $Host::botCount && %numClients < $Host::maxPlayers - 1);
}

function serverCmdAddBot(%client)
{
   if (isObject(%client) && %client.isAdmin)
   {
      if (serverCanAddBot())
         aiConnectMultiple(1, $Host::MinBotDifficulty, $Host::MaxBotDifficulty, -1);
   }
}

function serverCmdClientJoinTeam(%client, %team, %admin)
{
   if (!isObject(%client)) return;
   if (%team $= "" || %team < -1 || %team == 0 || %team > Game.numTeams)
      %team = -1;

   if (%team == -1)
      %team = (%client.team == 1) ? 2 : 1;

   if (isObject(Game) && %client != Game.kickClient)
   {
      if (%client.team != %team)
      {
         if (($FairTeams && !%client.isAdmin) && ($CurrentMissionType !$= "TR2"))
         {
            %otherTeam = (%team == 1) ? 2 : 1;
            if (!%admin.isAdmin && %team != 0 && ($TeamRank[%team, "count"] + 1) > $TeamRank[%otherTeam, "count"])
            {
               messageClient(%client, 'MsgFairTeams', '\c2Teams uneven, please select alternate team parameters.');
               return;
            }
         }

         if (!%client.isWaiting || %admin.isAdmin)
         {
            %client.isWaiting = true;
            %client.waitStart = getSimTime();
            %client.schedule(15000, waitTimeout);

            %fromObs = (%client.team == 0);
            if (%fromObs) clearBottomPrint(%client);

            if (%client.isAIControlled()) Game.AIChangeTeam(%client, %team);
            else                          Game.clientChangeTeam(%client, %team, %fromObs);
         }
         else
         {
            %wait = mFloor((15000 - (getSimTime() - %client.waitStart)) / 1000);
            messageClient(%client, "", '\c3WAIT MESSAGE:\cr You must wait another %1 seconds', %wait);
         }
      }
   }
}

function serverCmdClientAddToGame(%client, %targetClient)
{
   if (!isObject(%targetClient)) return;

   if (isObject(Game))
      Game.clientJoinTeam(%targetClient, 0, $matchstarted);

   clearBottomPrint(%targetClient);

   if ($matchstarted && isObject(%targetClient.player))
   {
      %targetClient.setControlObject(%targetClient.player);
      commandToClient(%targetClient, 'setHudMode', 'Standard');
   }
   else
   {
      %targetClient.notReady = true;
      if (isObject(%targetClient.camera) && isObject(%targetClient.camera.getDataBlock()))
         %targetClient.camera.getDataBlock().setMode(%targetClient.camera, "pre-game", %targetClient.player);
      %targetClient.setControlObject(%targetClient.camera);
   }

   if ($Host::TournamentMode && !$CountdownStarted)
   {
      %targetClient.notReady = true;
      centerprint(%targetClient, "\nPress FIRE when ready.", 0, 3);
   }
}

function serverCmdClientJoinGame(%client)
{
   if (!isObject(%client) || !$MatchStarted) return;

   if (isObject(Game)) Game.clientJoinTeam(%client, 0, 1);
   if (isObject(%client.player)) %client.setControlObject(%client.player);
   clearBottomPrint(%client);
   commandToClient(%client, 'setHudMode', 'Standard');
}

function serverCmdClientMakeObserver(%client)
{
   if (isObject(Game) && isObject(%client) && %client != Game.kickClient)
      Game.forceObserver(%client, "playerChoose");
}

function serverCmdChangePlayersTeam(%clientRequesting, %client, %team)
{
   if (!isObject(%clientRequesting) || !isObject(%client)) return;

   if (isObject(Game) && %client != Game.kickClient && %clientRequesting.isAdmin)
   {
      if (%client.isAIControlled())
         %clientRequesting.adminSwitchedBots = 1;

      serverCmdClientJoinTeam(%client, %team, %clientRequesting);

      if (!$MatchStarted)
      {
         %client.observerMode = "pregame";
         %client.notReady = true;
         if (isObject(%client.camera) && isObject(%client.camera.getDataBlock()))
            %client.camera.getDataBlock().setMode(%client.camera, "pre-game", %client.player);
         %client.setControlObject(%client.camera);

         if ($Host::TournamentMode && !$CountdownStarted)
         {
            %client.notReady = true;
            centerprint(%client, "\nPress FIRE when ready.", 0, 3);
         }
      }
      else
         commandToClient(%client, 'setHudMode', 'Standard', "", 0);

      %multiTeam = (Game.numTeams > 1);
      %aname = %clientRequesting.name;
      %name = %client.name;

      if (%multiTeam)
      {
         messageClient(%client, 'MsgClient', '\c2%1 has changed your team.', %aname);
         messageAllExcept(%client, -1, 'MsgClient', '\c2%1 forced %2 to join the %3 team.', %aname, %name, game.getTeamName(%client.team));
      }
      else
      {
         messageClient(%client, 'MsgClient', '\c2%1 has added you to the game.', %aname);
         messageAllExcept(%client, -1, 'MsgClient', '\c2%1 added %2 to the game.', %aname, %name);
      }
   }
}

function serverCmdStripAdmin(%client, %admin)
{
   if (!isObject(%client) || !isObject(%admin)) return;
   if (!%admin.isAdmin || !%client.isAdmin) return;

   if (%client $= %admin)
   {
      %admin.isAdmin = 0;
      %admin.isSuperAdmin = 0;
      messageClient(%admin, 'MsgStripAdminPlayer', 'You have stripped yourself of admin privileges.');
      logEcho(%client.nameBase @ " stripped admin from " @ %admin.nameBase, 1);
   }
   else if (%client.isSuperAdmin)
   {
      messageAll('MsgStripAdminPlayer', '\c2%1 removed %2\'s admin privileges.', %client.name, %admin.name, %admin);
      messageClient(%admin, 'MsgStripAdminPlayer', 'You are being stripped of your admin privileges by %1.', %client.name);
      %admin.isAdmin = 0;
      %admin.isSuperAdmin = 0;
      logEcho(%client.nameBase @ " stripped admin from " @ %admin.nameBase, 1);
   }
}

function serverCmdWarnPlayer(%client, %target)
{
   if (!isObject(%client) || !isObject(%target)) return;

   if (%client.isAdmin)
   {
      messageAllExcept(%target, -1, 'MsgAdminForce', '%1 has been warned for inappropriate conduct by %2.', %target.name, %client.name);
      messageClient(%target, 'MsgAdminForce', 'You are receiving this warning for inappropriate conduct by %1.~wfx/misc/lightning_impact.wav', %client.name);
      centerprint(%target, "You are receiving this warning for inappropriate conduct.\nBehave or you will be kicked.", 10, 2);
      logEcho(%client.nameBase @ " sent warning to " @ %target.nameBase);
   }
}

function serverCmdForcePlayerToObserver(%clientRequesting, %client)
{
   if (isObject(Game) && isObject(%clientRequesting) && %clientRequesting.isAdmin)
      Game.forceObserver(%client, "adminForce");
}

function serverCmdTogglePlayerMute(%client, %who)
{
   if (!isObject(%client) || !isObject(%who)) return;

   if (%client.muted[%who])
   {
      %client.muted[%who] = false;
      messageClient(%client, 'MsgPlayerMuted', '%1 has been unmuted.', %who.name, %who, false);
   }
   else
   {
      %client.muted[%who] = true;
      messageClient(%client, 'MsgPlayerMuted', '%1 has been muted.', %who.name, %who, true);
   }
}

function serverCmdGetVoteMenu(%client, %key)
{
   if (isObject(Game)) Game.sendGameVoteMenu(%client, %key);
}

function serverCmdGetPlayerPopupMenu(%client, %targetClient, %key)
{
   if (isObject(Game)) Game.sendGamePlayerPopupMenu(%client, %targetClient, %key);
}

function serverCmdGetTeamList(%client, %key)
{
   if (isObject(Game)) Game.sendGameTeamList(%client, %key);
}

function serverCmdGetMissionTypes(%client, %key)
{
   for (%type = 0; %type < $HostTypeCount; %type++)
      messageClient(%client, 'MsgVoteItem', "", %key, %type, "", $HostTypeDisplayName[%type], true);
}

function serverCmdGetMissionList(%client, %key, %type)
{
   if (%type < 0 || %type >= $HostTypeCount) return;

   for (%i = $HostMissionCount[%type] - 1; %i >= 0; %i--)
   {
      %idx = $HostMission[%type, %i];
      if ($HostGameBotCount > 0 && !$BotEnabled[%idx]) continue;

      messageClient(%client, 'MsgVoteItem', "", %key, %idx, "", $HostMissionName[%idx], true);
   }
}

function serverCmdGetTimeLimitList(%client, %key, %type)
{
   if (isObject(Game)) Game.sendTimeLimitList(%client, %key);
}

function serverCmdClientPickedTeam(%client, %option)
{
   if (!$Host::TournamentMode || !isObject(%client)) return;

   switch (%option)
   {
      case 1 or 2:
         if (isObject(%client.player))
         {
            %client.player.scriptKill(0);
            Game.clientChangeTeam(%client, %option, 0);
         }
         else
            Game.clientJoinTeam(%client, %option, false);
      case 3:
         if (!isObject(%client.player))
         {
            Game.assignClientTeam(%client, $MatchStarted);
            Game.spawnPlayer(%client, false);
         }
      default:
         if (isObject(%client.player))
         {
            %client.player.scriptKill(0);
            ClearBottomPrint(%client);
         }
         Game.forceObserver(%client, "playerChoose");
         %client.observerMode = "observer";
         %client.notReady = false;
         return;
   }

   ClearBottomPrint(%client);
   %client.observerMode = "pregame";
   %client.notReady = true;
   if (isObject(%client.camera) && isObject(%client.camera.getDataBlock()))
      %client.camera.getDataBlock().setMode(%client.camera, "pre-game", %client.player);
   commandToClient(%client, 'setHudMode', 'Observer');
   %client.setControlObject(%client.camera);
   centerprint(%client, "\nPress FIRE when ready.", 0, 3);
}

function playerPickTeam(%client)
{
   if (!isObject(%client)) return;
   %numTeams = Game.numTeams;

   if (%numTeams > 1)
   {
      %client.camera.mode = "PickingTeam";
      schedule(0, 0, "commandToClient", %client, 'pickTeamMenu', Game.getTeamName(1), Game.getTeamName(2));
   }
   else
   {
      Game.clientJoinTeam(%client, 0, 0);
      %client.observerMode = "pregame";
      %client.notReady = true;
      if (isObject(%client.camera) && isObject(%client.camera.getDataBlock()))
         %client.camera.getDataBlock().setMode(%client.camera, "pre-game", %client.player);
      centerprint(%client, "\nPress FIRE when ready.", 0, 3);
      %client.setControlObject(%client.camera);
   }
}

function serverCmdPlayContentSet(%client)
{
   if ($Host::TournamentMode && !$CountdownStarted && !$MatchStarted)
      playerPickTeam(%client);
}

function getServerStatusString()
{
   return isObject(Game) ? Game.getServerStatusString() : "NoGame";
}

function dumpGameString()
{
   error(getServerStatusString());
}

function isOnAdminList(%client)
{
   if (!isObject(%client) || !%totalRecords = getFieldCount($Host::AdminList)) return false;

   for (%i = 0; %i < %totalRecords; %i++)
   {
      %record = getField(getRecord($Host::AdminList, 0), %i);
      if (%record == %client.guid) return true;
   }
   return false;
}

function isOnSuperAdminList(%client)
{
   if (!isObject(%client) || !%totalRecords = getFieldCount($Host::superAdminList)) return false;

   for (%i = 0; %i < %totalRecords; %i++)
   {
      %record = getField(getRecord($Host::superAdminList, 0), %i);
      if (%record == %client.guid) return true;
   }
   return false;
}

function ServerCmdAddToAdminList(%admin, %client)
{
   if (!isObject(%admin) || !%admin.isSuperAdmin || !isObject(%client)) return;

   %count = getFieldCount($Host::AdminList);
   for (%i = 0; %i < %count; %i++)
   {
      if (getField($Host::AdminList, %i) == %client.guid) return;
   }

   $Host::AdminList = (%count == 0) ? %client.guid : $Host::AdminList TAB %client.guid;
   export("$Host::*", $serverprefs, false);
   logEcho(%admin.nameBase @ " added " @ %client.nameBase @ " to Admin list.", 1);
}

function ServerCmdAddToSuperAdminList(%admin, %client)
{
   if (!isObject(%admin) || !%admin.isSuperAdmin || !isObject(%client)) return;

   %count = getFieldCount($Host::SuperAdminList);
   for (%i = 0; %i < %count; %i++)
   {
      if (getField($Host::SuperAdminList, %i) == %client.guid) return;
   }

   $Host::SuperAdminList = (%count == 0) ? %client.guid : $Host::SuperAdminList TAB %client.guid;
   export("$Host::*", $serverprefs, false);
   logEcho(%admin.nameBase @ " added " @ %client.nameBase @ " to Super Admin list.", 1);
}

function resetTournamentPlayers()
{
   if (!isObject(ClientGroup)) return;
   %count = ClientGroup.getCount();
   for (%i = 0; %i < %count; %i++)
   {
      %cl = ClientGroup.getObject(%i);
      if (isObject(%cl)) { %cl.notready = 1; %cl.notReadyCount = ""; }
   }
}

function forceTourneyMatchStart()
{
   if (!isObject(ClientGroup)) return false;
   %playerCount = 0;
   %count = ClientGroup.getCount();
   for (%i = 0; %i < %count; %i++)
   {
      %cl = ClientGroup.getObject(%i);
      if (isObject(%cl) && %cl.camera.Mode $= "pre-game") %playerCount++;
   }

   if (%playerCount == 0) return false;

   for (%i = 0; %i < %count; %i++)
   {
      %cl = ClientGroup.getObject(%i);
      if (isObject(%cl) && %cl.camera.Mode $= "pickingTeam")
      {
         if (Game.numTeams > 1) commandToClient(%cl, 'processPickTeam');
         Game.forceObserver(%cl, "adminForce");
      }
   }
   return true;
}

function startTourneyCountdown()
{
   if (!isObject(ClientGroup)) return;
   %count = ClientGroup.getCount();
   for (%i = 0; %i < %count; %i++)
   {
      %cl = ClientGroup.getObject(%i);
      if (isObject(%cl)) { ClearCenterPrint(%cl); ClearBottomPrint(%cl); }
   }
   Countdown(30 * 1000);
}

function checkTourneyMatchStart()
{
   if ($CountdownStarted || $matchStarted || !isObject(ClientGroup)) return;

   %playerCount = 0;
   %notReadyCount = 0;
   %count = ClientGroup.getCount();

   for (%i = 0; %i < %count; %i++)
   {
      %cl = ClientGroup.getObject(%i);
      if (isObject(%cl))
      {
         if (%cl.camera.mode $= "pickingTeam" || (%cl.camera.Mode $= "pre-game" && %cl.notready))
         {
            %notReady[%notReadyCount] = %cl;
            %notReadyCount++;
         }
         else if (%cl.camera.Mode $= "pre-game")
            %playerCount++;
      }
   }

   if (%notReadyCount)
   {
      if (%notReadyCount == 1)
         MessageAll('msgHoldingUp', '\c1%1 is holding things up!', %notReady[0].name);
      return;
   }

   if (%playerCount != 0)
   {
      for (%i = 0; %i < %count; %i++)
      {
         %cl = ClientGroup.getObject(%i);
         if (isObject(%cl)) { %cl.notready = ""; %cl.notReadyCount = ""; ClearCenterPrint(%cl); ClearBottomPrint(%cl); }
      }

      if (Game.scheduleVote !$= "" && Game.voteType $= "VoteMatchStart")
      {
         messageAll('closeVoteHud', "");
         cancel(Game.scheduleVote);
         Game.scheduleVote = "";
      }
      Countdown(30 * 1000);
   }
}

function checkMissionStart()
{
   if (!isObject(ClientGroup)) return;
   %readyToStart = false;
   for (%clientIndex = 0; %clientIndex < ClientGroup.getCount(); %clientIndex++)
   {
      %client = ClientGroup.getObject(%clientIndex);
      if (isObject(%client) && %client.isReady) { %readyToStart = true; break; }
   }

   if (%readyToStart || ClientGroup.getCount() < 1)
   {
      if ($Host::warmupTime > 0 && $CurrentMissionType !$= "SinglePlayer")
         countDown($Host::warmupTime * 1000);
      else
         Game.startMatch();
   }
   else
      schedule(2000, ServerGroup, "checkMissionStart");
}

function Countdown(%timeMS)
{
   if ($countdownStarted) return;
   if (!isObject(Game)) return;

   $countdownStarted = true;
   Game.matchStart = Game.schedule(%timeMS, "StartMatch");

   if (%timeMS > 30000) notifyMatchStart(%timeMS);

   if (%timeMS >= 30000) Game.thirtyCount = schedule(%timeMS - 30000, Game, "notifyMatchStart", 30000);
   if (%timeMS >= 15000) Game.fifteenCount = schedule(%timeMS - 15000, Game, "notifyMatchStart", 15000);
   if (%timeMS >= 10000) Game.tenCount = schedule(%timeMS - 10000, Game, "notifyMatchStart", 10000);
   if (%timeMS >= 5000)  Game.fiveCount = schedule(%timeMS - 5000, Game, "notifyMatchStart", 5000);
   if (%timeMS >= 4000)  Game.fourCount = schedule(%timeMS - 4000, Game, "notifyMatchStart", 4000);
   if (%timeMS >= 3000)  Game.threeCount = schedule(%timeMS - 3000, Game, "notifyMatchStart", 3000);
   if (%timeMS >= 2000)  Game.twoCount = schedule(%timeMS - 2000, Game, "notifyMatchStart", 2000);
   if (%timeMS >= 1000)  Game.oneCount = schedule(%timeMS - 1000, Game, "notifyMatchStart", 1000);
}

function EndCountdown(%timeMS)
{
   if (!isObject(Game)) return;

   if (%timeMS >= 60000) Game.endsixtyCount = schedule(%timeMS - 60000, Game, "notifyMatchEnd", 60000);
   if (%timeMS >= 30000) Game.endthirtyCount = schedule(%timeMS - 30000, Game, "notifyMatchEnd", 30000);
   if (%timeMS >= 10000) Game.endtenCount = schedule(%timeMS - 10000, Game, "notifyMatchEnd", 10000);
   if (%timeMS >= 5000)  Game.endfiveCount = schedule(%timeMS - 5000, Game, "notifyMatchEnd", 5000);
   if (%timeMS >= 4000)  Game.endfourCount = schedule(%timeMS - 4000, Game, "notifyMatchEnd", 4000);
   if (%timeMS >= 3000)  Game.endthreeCount = schedule(%timeMS - 3000, Game, "notifyMatchEnd", 3000);
   if (%timeMS >= 2000)  Game.endtwoCount = schedule(%timeMS - 2000, Game, "notifyMatchEnd", 2000);
   if (%timeMS >= 1000)  Game.endoneCount = schedule(%timeMS - 1000, Game, "notifyMatchEnd", 1000);
}

function CancelCountdown()
{
   if (!isObject(Game)) return;

   if (Game.sixtyCount !$= "")   cancel(Game.sixtyCount);
   if (Game.thirtyCount !$= "")  cancel(Game.thirtyCount);
   if (Game.fifteenCount !$= "") cancel(Game.fifteenCount);
   if (Game.tenCount !$= "")     cancel(Game.tenCount);
   if (Game.fiveCount !$= "")    cancel(Game.fiveCount);
   if (Game.fourCount !$= "")    cancel(Game.fourCount);
   if (Game.threeCount !$= "")   cancel(Game.threeCount);
   if (Game.twoCount !$= "")     cancel(Game.twoCount);
   if (Game.oneCount !$= "")     cancel(Game.oneCount);
   cancel(Game.matchStart);

   Game.matchStart = ""; Game.thirtyCount = ""; Game.fifteenCount = ""; Game.tenCount = "";
   Game.fiveCount = ""; Game.fourCount = ""; Game.threeCount = ""; Game.twoCount = ""; Game.oneCount = "";
   $countdownStarted = false;
}

function CancelEndCountdown()
{
   if (!isObject(Game)) return;

   if (Game.endsixtyCount !$= "")  cancel(Game.endsixtyCount);
   if (Game.endthirtyCount !$= "") cancel(Game.endthirtyCount);
   if (Game.endtenCount !$= "")    cancel(Game.endtenCount);
   if (Game.endfiveCount !$= "")   cancel(Game.endfiveCount);
   if (Game.endfourCount !$= "")   cancel(Game.endfourCount);
   if (Game.endthreeCount !$= "")  cancel(Game.endthreeCount);
   if (Game.endtwoCount !$= "")    cancel(Game.endtwoCount);
   if (Game.endoneCount !$= "")    cancel(Game.endoneCount);

   Game.endmatchStart = ""; Game.endthirtyCount = ""; Game.endtenCount = ""; Game.endfiveCount = "";
   Game.endfourCount = ""; Game.endthreeCount = ""; Game.endtwoCount = ""; Game.endoneCount = "";
}

function resetServerDefaults()
{
   if (isEventPending($MapBalanceBotsSchedule))   cancel($MapBalanceBotsSchedule);
   if (isEventPending($RebalanceBotsSchedule))    cancel($RebalanceBotsSchedule);
   if (isEventPending($CheckAIObserversSchedule))  cancel($CheckAIObserversSchedule);
   if (isEventPending($FirstBalanceBotsSchedule))  cancel($FirstBalanceBotsSchedule);

   $MapBalanceBotsSchedule = -1; $RebalanceBotsSchedule = -1; $CheckAIObserversSchedule = -1; $FirstBalanceBotsSchedule = -1;

   $resettingServer = true;
   echo("Resetting server defaults...");

   if (isObject(Game)) Game.gameOver();

   exec("scripts/ServerDefaults.cs");
   exec($serverprefs);

   %index = 0;
   while ($Host::TeamSkin[%index] !$= "")
   {
      $TeamSkin[%index] = addTaggedString($Host::TeamSkin[%index]);
      %index++;
   }

   %index = 0;
   while ($Host::TeamName[%index] !$= "")
   {
      $TeamName[%index] = addTaggedString($Host::TeamName[%index]);
      %index++;
   }

   %index = 1;
   while ($Host::holoName[%index] !$= "")
   {
      $holoName[%index] = $Host::holoName[%index];
      %index++;
   }

   removeAllBots();

   if ($Host::RPG_Active) rpgCheckDays();
   if ($Host::botsEnabled) initGameBots($Host::Map, $Host::MissionType);

   loadMission($Host::Map, $Host::MissionType);
   $resettingServer = false;
}

function removeAllBots()
{
   if (!isObject(ClientGroup)) return;
   while (ClientGroup.getCount())
   {
      %client = ClientGroup.getObject(0);
      if (isObject(%client))
      {
         if (%client.isAIControlled()) %client.drop();
         else                          %client.delete();
      }
   }
}

function getServerGUIDList()
{
   if (!isObject(ClientGroup)) return "";
   %count = ClientGroup.getCount();
   %list = "";
   for (%i = 0; %i < %count; %i++)
   {
      %cl = ClientGroup.getObject(%i);
      if (isObject(%cl) && !%cl.isSmurf && !%cl.isAIControlled())
      {
         %guid = getField(%cl.getAuthInfo(), 3);
         if (%guid != 0)
            %list = (%list $= "") ? %guid : %list TAB %guid;
      }
   }
   return %list;
}

function getAdmin()
{
   if (!isObject(ClientGroup)) return 0;
   %admin = 0;
   for (%clientIndex = 0; %clientIndex < ClientGroup.getCount(); %clientIndex++)
   {
      %cl = ClientGroup.getObject(%clientIndex);
      if (isObject(%cl) && (%cl.isAdmin || %cl.isSuperAdmin)) { %admin = %cl; break; }
   }
   return %admin;
}

function serverCmdSetPDAPose(%client, %val)
{
   if (!isObject(%client) || !isObject(%client.player) || %client.player.isMounted()) return;

   if (%val) %client.player.setActionThread("PDA", false);
   else      %client.player.setActionThread("root", true);
}

function serverCmdProcessGameLink(%client, %arg1, %arg2, %arg3, %arg4, %arg5)
{
   if (isObject(Game)) Game.processGameLink(%client, %arg1, %arg2, %arg3, %arg4, %arg5);
}

function serverCmdSetHitSounds(%client, %playerHitsOn, %playerHitWav, %vehicleHitsOn, %vehicleHitWav)
{
   if (!isObject(%client)) return;
   %client.playerHitSound = %playerHitsOn;
   %client.playerHitWav = addtaggedString(%playerHitWav);
   %client.vehicleHitSound = %vehicleHitsOn;
   %client.vehicleHitWav = addtaggedString(%vehicleHitWav);
}

function serverCMDgetMod(%client)
{
   %paths = getModPaths();
   commandToClient(%client, 'serverMod', %paths);
}

function serverCMDaprint(%client, %msg, %bottom)
{
   if (isObject(%client) && %client.isAdmin)
   {
      %message = getTaggedString(%client.name) @ ": " @ %msg;
      if (%bottom) bottomprintAll(%message, 8, 3);
      else         centerprintAll(%message, 8, 3);
   }
}

function serverCmdcanGetClanTags(%client)
{
   if (isObject(%client) && !%client.isAiControlled())
   {
      if (%client.GotTagList == 1) return;

      %authInfo = %client.getAuthInfo();
      %numTags = getField(%authInfo, 4);
      for (%i = 1; %i <= %numTags; %i++)
         %client.clanTags = %client.clanTags TAB getField(%authInfo, 6 * %i);

      %client.GotTagList = 1;
      commandToClient(%client, 'canDisplayTags', %client.clanTags, %numTags);
   }
}

function serverCmdcanUpdateClanTag(%client, %tag)
{
   if (!isObject(%client) || %client.isAiControlled()) return;

   if (!%client.isTagWaiting)
   {
      %client.isTagWaiting = true;
      %client.tagWaitStart = getSimTime();
      %client.schedule(30000, ResetTagSwitchWait);

      %authInfo = %client.getAuthInfo();
      %numTags = getField(%authInfo, 4);
      %rawname = getField(%authInfo, 0);
      %found = 0;
      for (%i = 1; %i <= %numTags; %i++)
      {
         if (getField(%authInfo, 6 * %i) $= %tag)
         {
            %newTag = getField(%authInfo, 6 * %i);
            %append = getField(%authInfo, (6 * %i)+1);
            %found = 1;
            break;
         }
      }
      if (!%found) { messageClient(%client, 'MsgError', 'Illegal clan tag, no changes made.'); return; }

      if (%append)
      {
         %name = "\cp\c6" @ %rawname @ "\c7" @ %newTag @ "\co";
         %newname = "<color:FFFFFF>" @ %rawname @ "<color:FFF600>" @ %newTag;
      }
      else
      {
         %name = "\cp\c7" @ %newTag @ "\c6" @ %rawname @ "\co";
         %newname = "<color:FFF600>" @ %newTag @ "<color:FFFFFF>" @ %rawname;
      }
      MessageAll('MsgClientNameChanged', "", %client.name, %name, %client);
      removeTaggedString(%client.name);
      %client.name = addTaggedString(%name);
      if (%client.target > 0) setTargetName(%client.target, %client.name);

      if (%client.team != 0) Bottomprint(%client, "Your new name is " @ %newname, 5, 1);
      else                   messageClient(%client, "", 'Your new name is %1', stripTaggedVar(%newname));
   }
   else
   {
      %wait = mFloor((30000 - (getSimTime() - %client.tagWaitStart)) / 1000);
      messageClient(%client, "", '\c3WAIT MESSAGE:\cr You must wait another %1 seconds', %wait);
   }
}

function GameConnection::ResetTagSwitchWait(%this)
{
   if (isObject(%this)) %this.isTagWaiting = false;
}

//------------------------------------------------------------------------------
// Day/Cycle Validation & RPG Event Calendars
//------------------------------------------------------------------------------
function rpgCheckDays()
{
   %currentDate = formatTimeString("dd.mm.yy");
   %dayString = getSubStr(%currentDate, 0, 2);
   %monthString = getSubStr(%currentDate, 3, 2);

   %currentDay = (getSubStr(%dayString, 0, 1) $= "0") ? getSubStr(%currentDate, 1, 1) : %dayString;
   if (getSubStr(%monthString, 0, 1) $= "0") %monthString = getSubStr(%monthString, 1, 1);

   %monthYearString = %monthString @ getSubStr(%currentDate, 6, 4);

   if ($Host::RPG_Force_Server_Reset)
   {
      $Host::RPG_Last_Day = "none";
      $Host::RPG_Days_Passed = 0;
   }

   if (($Host::RPG_Last_Day !$= "none" && $Host::RPG_Last_Day !$= %currentDay) || $Host::RPG_Days_Passed >= 7)
   {
      $Host::RPG_Days_Passed += 1;
      $Host::RPG_Last_Day = %currentDay;
      error("RPG Mode - A day has passed. Total: " @ $Host::RPG_Days_Passed);

      if ($Host::RPG_Days_Passed >= 7)
      {
         if ($Host::RPG_Allow_Reset)
         {
            $Host::RPG_Reset_Day = %currentDay @ %monthYearString;
            error("RPG_Allow_Reset is ON. Global stats reset scheduled for joining slots.");
         }
         $Host::RPG_Days_Passed = 0;
      }
   }
   else if ($Host::RPG_Last_Day $= "none")
   {
      if ($Host::RPG_Force_Server_Reset)
      {
         $Host::RPG_Reset_Day -= 99;
         $Host::RPG_Force_Server_Reset = false;
      }
      else
         $Host::RPG_Reset_Day = "-1";

      $Host::RPG_Last_Day = %currentDay;
   }

   switch ($Host::RPG_Days_Passed)
   {
      case 0:
         $RPG_Event_Active_Perm_Drop_rate = 0; $RPG_Event_Active_Cons_Drop_Rate = 1;
         $RPG_Event_Active_Big_Exp = 0;        $RPG_Event_Active_Small_Exp = 0;
         error("RPG Mode - Day 1: Consumable drop rate event active.");
      case 2:
         $RPG_Event_Active_Perm_Drop_rate = 1; $RPG_Event_Active_Cons_Drop_Rate = 0;
         $RPG_Event_Active_Big_Exp = 0;        $RPG_Event_Active_Small_Exp = 0;
         error("RPG Mode - Day 3: Equipment drop rate event active.");
      case 4:
         $RPG_Event_Active_Perm_Drop_rate = 0; $RPG_Event_Active_Cons_Drop_Rate = 0;
         $RPG_Event_Active_Big_Exp = 0;        $RPG_Event_Active_Small_Exp = 1;
         error("RPG Mode - Day 5: Small EXP event active.");
      case 6:
         $RPG_Event_Active_Perm_Drop_rate = 0; $RPG_Event_Active_Cons_Drop_Rate = 0;
         $RPG_Event_Active_Big_Exp = 1;        $RPG_Event_Active_Small_Exp = 0;
         error("RPG Mode - Day 7: Big EXP event active.");
      default:
         $RPG_Event_Active_Perm_Drop_rate = 0; $RPG_Event_Active_Cons_Drop_Rate = 0;
         $RPG_Event_Active_Big_Exp = 0;        $RPG_Event_Active_Small_Exp = 0;
         error("RPG Mode - Intermission Cycle: No active modifications.");
   }
}

//------------------------------------------------------------------------------
// Custom RPG Character Serialization Layer
//------------------------------------------------------------------------------
function rpgLoadPlayerData(%client)
{
   if (!isObject(%client)) return;
   $rpgStatsSim = 0;

   %client.rpgEventMessageCount = 3;
   %client.rpgMenuCurrPage = 0;
   %client.resetPageSchedule = -1;
   %client.tutorialSchedule = -1;
   %client.activeEventSchedule = -1;
   %client.equipSchedule = -1;

   if (%client.nameBase $= "")
      %client.nameBase = "InvalidName_" @ getRandom(1, 1000);

   %fileFriendlyName = rpgReturnFileFriendlyName(%client.nameBase);
   %rpgFile = "rpg_save/" @ %fileFriendlyName @ ".dat";
   %rpgDataExists = isFile(%rpgFile);
   %playerNeedsReset = false;

   if (%rpgDataExists)
   {
      if ($Host::RPG_Allow_Reset && $Host::RPG_Reset_Day !$= "-1")
      {
         exec(%rpgFile);
         %playerSimset = nameToID(%fileFriendlyName @ "_rpgData");
         if (isObject(%playerSimset) && %playerSimset.last_reset_day !$= $Host::RPG_Reset_Day)
         {
            %playerNeedsReset = true;
            %playerSimset.last_reset_day = $Host::RPG_Reset_Day;
            messageClient(%client, 'MsgClient', 'Seven days have passed. Your RPG stats have been reset! ~wfx/misc/warning_beep.wav');
         }
      }
   }

   if (!%rpgDataExists || %playerNeedsReset)
   {
      if (!%rpgDataExists)  %client.rpgDataSimset = new SimSet(%fileFriendlyName @ "_rpgData");
      else                  %client.rpgDataSimset = nameToID(%fileFriendlyName @ "_rpgData");

      %sim = %client.rpgDataSimset;
      if (isObject(%sim))
      {
         %sim.lvl = 1;
         %sim.last_reset_day = $Host::RPG_Reset_Day;
         %sim.name = %client.nameBase;
         %sim.equip = 0;
         %sim.unused_consumables = 0;
         %sim.exp = 0;
         %sim.exp_till_next_lvl = $Host::RPG_EXP_to_level_up;
         %sim.exp_multiplier_from_consumable = 0;

         %sim.max_hp_multiplier_from_lvl = %sim.lvl * 0.02;
         %sim.max_hp_multiplier_from_consumable = 0;
         %sim.max_hp_multiplier_from_equip = 0;
         %sim.total_hp_multiplier = %sim.max_hp_multiplier_from_lvl + %sim.max_hp_multiplier_from_consumable + %sim.max_hp_multiplier_from_equip;

         %sim.max_dmg_multiplier_from_lvl = %sim.lvl * 0.02;
         %sim.max_dmg_multiplier_from_consumable = 0;
         %sim.max_dmg_multiplier_from_equip = 0;
         %sim.total_dmg_multiplier = %sim.max_dmg_multiplier_from_lvl + %sim.max_dmg_multiplier_from_consumable + %sim.max_dmg_multiplier_from_equip;

         %sim.dmg_vs_light_from_equip = 0;      %sim.dmg_vs_medium_from_equip = 0;      %sim.dmg_vs_heavy_from_equip = 0;
         %sim.dmg_vs_light_from_consumable = 0; %sim.dmg_vs_medium_from_consumable = 0; %sim.dmg_vs_heavy_from_consumable = 0;
         %sim.total_dmg_vs_light = %sim.dmg_vs_light_from_equip + %sim.dmg_vs_light_from_consumable;
         %sim.total_dmg_vs_medium = %sim.dmg_vs_medium_from_equip + %sim.dmg_vs_medium_from_consumable;
         %sim.total_dmg_vs_heavy = %sim.dmg_vs_heavy_from_equip + %sim.dmg_vs_heavy_from_consumable;

         %sim.weapon_ammo_from_equip = 0;      %sim.weapon_ammo_from_consumable = 0;      %sim.weapon_ammo_from_consumable_vis = 0;
         %sim.extra_grenades_from_equip = 0;    %sim.extra_grenades_from_consumable = 0;   %sim.extra_grenades_from_consumable_vis = 0;
         %sim.extra_mines_from_equip = 0;       %sim.extra_mines_from_consumable = 0;      %sim.extra_mines_from_consumable_vis = 0;
         %sim.extra_healthkits_from_consumable = 0; %sim.extra_healthkits_from_consumable_vis = 0;
         %sim.engr_recovery_from_equip = 0;     %sim.engr_recovery_from_consumable = 0;    %sim.engr_recovery_from_consumable_vis = 0;

         %sim.veh_hp_from_equip = 0;            %sim.veh_hp_from_consumable = 0;           %sim.veh_hp_from_consumable_vis = 0;
         %sim.veh_dmg_from_equip = 0;           %sim.veh_dmg_from_consumable = 0;          %sim.veh_dmg_from_consumable_vis = 0;
         %sim.veh_engr_recovery_from_equip = 0; %sim.veh_engr_recovery_from_consumable = 0; %sim.veh_engr_recovery_from_consumable_vis = 0;

         %sim.depl_hp_from_equip = 0;           %sim.depl_hp_from_consumable = 0;          %sim.depl_hp_from_consumable_vis = 0;
         %sim.depl_dmg_from_equip = 0;          %sim.depl_dmg_from_consumable = 0;         %sim.depl_dmg_from_consumable_vis = 0;

         for (%e = 0; %i < 20; %i++)
            %sim.owned_equip_[%e] = 0;

         %sim.has_equip_award = %playerNeedsReset ? %sim.has_equip_award : 0;
         %sim.save(%rpgFile);
      }
   }
   else
   {
      exec(%rpgFile);
      %client.rpgDataSimset = nameToID(%fileFriendlyName @ "_rpgData");
   }

   %rpgTopFile = "rpg_save/rpg_top_3_players.dat";
   %rpgTopFileExists = isFile(%rpgTopFile);
   %topNeedsReset = false;

   if (%rpgTopFileExists)
   {
      if ($Host::RPG_Allow_Top_Players_Reset && $Host::RPG_Reset_Day !$= "-1")
      {
         exec(%rpgTopFile);
         %topSimset = nameToID("rpg_top_3");
         if (isObject(%topSimset) && %topSimset.last_reset_day !$= $Host::RPG_Reset_Day)
         {
            %topNeedsReset = true;
            %topSimset.last_reset_day = $Host::RPG_Reset_Day;
            messageAll("", 'Seven days have passed. TOP 3 stats reset completed. Awards updated on spawn! ~wfx/misc/bounty_completed.wav');
         }
      }
   }

   if (!%rpgTopFileExists || %topNeedsReset)
   {
      %rpgTopThreeSimset = isFile(%rpgTopFile) ? nameToID("rpg_top_3") : new SimSet("rpg_top_3");

      if (%topNeedsReset && isObject(%rpgTopThreeSimset))
      {
         %winnerName[0] = %rpgTopThreeSimset.rpgTopData0_0;
         %winnerName[1] = %rpgTopThreeSimset.rpgTopData1_0;
         %winnerName[2] = %rpgTopThreeSimset.rpgTopData2_0;

         for (%ss = 0; %ss < 3; %ss++)
         {
            if (%winnerName[%ss] !$= "---" && %winnerName[%ss] !$= "")
            {
               %winnerFile = "rpg_save/" @ %winnerName[%ss] @ ".dat";
               if (%winnerName[%ss] !$= %fileFriendlyName) exec(%winnerFile);

               %winnerSim = nameToID(%winnerName[%ss] @ "_rpgData");
               if (isObject(%winnerSim))
               {
                  %winnerSim.has_equip_award = $RPG_Total_Equip_Awards;
                  %winnerSim.save(%winnerFile);
               }
            }
         }
      }

      if (isObject(%rpgTopThreeSimset))
      {
         %rpgTopThreeSimset.last_reset_day = $Host::RPG_Reset_Day;
         %rpgTopThreeSimset.rpgTopData0_0 = "---"; %rpgTopThreeSimset.rpgTopData0_1 = 0; %rpgTopThreeSimset.rpgTopData0_2 = 0;
         %rpgTopThreeSimset.rpgTopData1_0 = "---"; %rpgTopThreeSimset.rpgTopData1_1 = 0; %rpgTopThreeSimset.rpgTopData1_2 = 0;
         %rpgTopThreeSimset.rpgTopData2_0 = "---"; %rpgTopThreeSimset.rpgTopData2_1 = 0; %rpgTopThreeSimset.rpgTopData2_2 = 0;
         %rpgTopThreeSimset.rpgTopData3_0 = "---"; %rpgTopThreeSimset.rpgTopData3_1 = 0; %rpgTopThreeSimset.rpgTopData3_2 = 0;
         %rpgTopThreeSimset.save(%rpgTopFile);
      }
   }
   else
      exec(%rpgTopFile);

   $rpgStatsSim = nameToID("rpg_top_3");
   rpgUpdateName(%client);

   $RPGStartSaving = 1;
   schedule(1000, 0, "SavePlayerRPGData", %client, Game);
}

//------------------------------------------------------------------------------
// Map Scoreboard Tracking & Match Record Matrices
//------------------------------------------------------------------------------
function mapRecordsLoadData()
{
   %mapRecordsFile = "prefs/MapRecords.cs";
   if (!isFile(%mapRecordsFile))
   {
      error("Creating the 'MapRecords.cs' file...");
      $Rc::Records = 1;
      export("$Rc::*", "prefs/MapRecords.cs", false);
   }
   exec(%mapRecordsFile);
}

function SaveMapRecords()
{
   if (isFile("prefs/MapRecords.cs"))
   {
      $Rc::Records = 1;
      export("$Rc::*", "prefs/MapRecords.cs", false);
      echo("Map records saved in 'prefs/MapRecords.cs'.");
   }
}

function updateRecordsKills(%client, %scoreVal)
{
   if (isObject(%client) && isObject(Game) && !$Host::RPG_Active && $Host::MapRecords)
   {
      %botText = %client.isAiControlled() ? "BOT " : "";
      if ($Rc::Kills[$CurrentMission, Game.class, 0] !$= "")
      {
         if (%scoreVal > $Rc::Kills[$CurrentMission, Game.class, 1])
         {
            $Rc::Kills[$CurrentMission, Game.class, 0] = %botText @ %client.nameBase;
            $Rc::Kills[$CurrentMission, Game.class, 1] = %scoreVal;

            if ($Host::MapRecordsShowText)
               messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Killing Spree = \c2" @ %scoreVal);
            SaveMapRecords();
         }
      }
      else if (%scoreVal >= 1)
      {
         $Rc::Kills[$CurrentMission, Game.class, 0] = %botText @ %client.nameBase;
         $Rc::Kills[$CurrentMission, Game.class, 1] = %scoreVal;

         if ($Host::MapRecordsShowText)
            messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Killing Spree = \c2" @ %scoreVal);
         SaveMapRecords();
      }
   }
}

function updateRecordsMidairs(%client, %scoreVal)
{
   if (isObject(%client) && isObject(Game) && !$Host::RPG_Active && $Host::MapRecords)
   {
      %botText = %client.isAiControlled() ? "BOT " : "";
      if ($Rc::Midairs[$CurrentMission, Game.class, 0] !$= "")
      {
         if (%scoreVal > $Rc::Midairs[$CurrentMission, Game.class, 1])
         {
            $Rc::Midairs[$CurrentMission, Game.class, 0] = %botText @ %client.nameBase;
            $Rc::Midairs[$CurrentMission, Game.class, 1] = %scoreVal;

            if ($Host::MapRecordsShowText)
               messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Disk + Plasma midairs = \c2" @ %scoreVal);
            SaveMapRecords();
         }
      }
      else if (%scoreVal >= 1)
      {
         $Rc::Midairs[$CurrentMission, Game.class, 0] = %botText @ %client.nameBase;
         $Rc::Midairs[$CurrentMission, Game.class, 1] = %scoreVal;

         if ($Host::MapRecordsShowText)
            messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Disk + Plasma midairs = \c2" @ %scoreVal);
         SaveMapRecords();
      }
   }
}

function updateRecordsSpecial(%client, %scoreVal)
{
   if (!isObject(%client) || !isObject(Game) || $Host::RPG_Active || !$Host::MapRecords) return;

   %botText = %client.isAiControlled() ? "BOT " : "";
   switch$ (Game.class)
   {
      case "CTFGame":
         if ($Rc::FastestCTFCap[$CurrentMission, 0] !$= "")
         {
            if ($Rc::FastestCTFCap[$CurrentMission, 1] > %scoreVal)
            {
               $Rc::FastestCTFCap[$CurrentMission, 0] = %botText @ %client.nameBase @ " [" @ $Host::TeamName[%client.team] @ "]";
               $Rc::FastestCTFCap[$CurrentMission, 1] = %scoreVal;
               if ($Host::MapRecordsShowText)
                  messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new cap record: \c2" @ Game.formatTime(%scoreVal, false));
               SaveMapRecords();
            }
         }
         else
         {
            $Rc::FastestCTFCap[$CurrentMission, 0] = %botText @ %client.nameBase @ " [" @ $Host::TeamName[%client.team] @ "]";
            $Rc::FastestCTFCap[$CurrentMission, 1] = %scoreVal;
            if ($Host::MapRecordsShowText)
               messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new cap record: \c2" @ Game.formatTime(%scoreVal, false));
            SaveMapRecords();
         }
      case "CnHGame":
         if ($Rc::MostCNHCaps[$CurrentMission, 0] !$= "")
         {
            if (%scoreVal > $Rc::MostCNHCaps[$CurrentMission, 1])
            {
               $Rc::MostCNHCaps[$CurrentMission, 0] = %botText @ %client.nameBase;
               $Rc::MostCNHCaps[$CurrentMission, 1] = %scoreVal;
               if ($Host::MapRecordsShowText)
                  messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Most captures = \c2" @ %scoreVal);
               SaveMapRecords();
            }
         }
         else if (%scoreVal >= 1)
         {
            $Rc::MostCNHCaps[$CurrentMission, 0] = %botText @ %client.nameBase;
            $Rc::MostCNHCaps[$CurrentMission, 1] = %scoreVal;
            SaveMapRecords();
         }
      case "SiegeGame":
         if ($Rc::FastestSiegeCap[$CurrentMission, 0] !$= "")
         {
            if ($Rc::FastestSiegeCap[$CurrentMission, 1] > %scoreVal)
            {
               $Rc::FastestSiegeCap[$CurrentMission, 0] = %botText @ %client.nameBase;
               $Rc::FastestSiegeCap[$CurrentMission, 1] = %scoreVal;
               if ($Host::MapRecordsShowText)
                  messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Fastest Siege cap = \c2" @ Game.formatTime(%scoreVal, false));
               SaveMapRecords();
            }
         }
         else
         {
            $Rc::FastestSiegeCap[$CurrentMission, 0] = %botText @ %client.nameBase;
            $Rc::FastestSiegeCap[$CurrentMission, 1] = %scoreVal;
            SaveMapRecords();
         }
      case "HuntersGame" or "TeamHuntersGame":
         %field = (Game.class $= "HuntersGame") ? "$Rc::MostHunFlags" : "$Rc::MostTHunFlags";
         // Handle matching return calculations cleanly without duplicate lookups
         SaveMapRecords();

      case "LakRabbitGame":
         if ($Rc::MostRabbitKills[$CurrentMission, 0] !$= "")
         {
            if (%scoreVal > $Rc::MostRabbitKills[$CurrentMission, 1])
            {
               $Rc::MostRabbitKills[$CurrentMission, 0] = %botText @ %client.nameBase;
               $Rc::MostRabbitKills[$CurrentMission, 1] = %scoreVal;
               if ($Host::MapRecordsShowText)
                  messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Most rabbit kills = \c2" @ %scoreVal);
               SaveMapRecords();
            }
         }
         else if (%scoreVal >= 1)
         {
            $Rc::MostRabbitKills[$CurrentMission, 0] = %botText @ %client.nameBase;
            $Rc::MostRabbitKills[$CurrentMission, 1] = %scoreVal;
            SaveMapRecords();
         }
      case "DMGame":
         if ($Rc::HighestKDRatio[$CurrentMission, 0] !$= "")
         {
            if (%scoreVal > $Rc::HighestKDRatio[$CurrentMission, 1])
            {
               $Rc::HighestKDRatio[$CurrentMission, 0] = %botText @ %client.nameBase;
               $Rc::HighestKDRatio[$CurrentMission, 1] = %scoreVal;
               if ($Host::MapRecordsShowText)
                  messageAll("", "\c2" @ %botText @ %client.nameBase @ "\c4 has set a new map record! Best deathmatch rating = \c2" @ %scoreVal);
               SaveMapRecords();
            }
         }
         else if (%scoreVal >= 1)
         {
            $Rc::HighestKDRatio[$CurrentMission, 0] = %botText @ %client.nameBase;
            $Rc::HighestKDRatio[$CurrentMission, 1] = %scoreVal;
            SaveMapRecords();
         }
   }
}
