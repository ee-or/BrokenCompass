//==============================================================================
// The Tribes 2 BETA wheeled assault tank: two-seat, driver + gunner, with a
// chaingun/mortar turret on the beta's dual-weapon turret model.

datablock WheeledVehicleData(BetaAssaultVehicle) : TankDamageProfile
{
   catagory = "Vehicles";
   shapeFile = "betavehicle_land_assault.dts";
   computeCRC = false;
   icon = "CMDGroundTankIcon";
   multipassenger = true;
   renderWhenDestroyed = false;

   // A station puts a bought vehicle at pad + 4 m + spawnOffset. The pad deck is ~2.5 m up and
   // the wheels hang 0.5 m below the origin, so "0 0 0" drops the tank ~1 m onto the deck.
   // The hover tank's "0 0 4" dropped it ~5 m, which bottoms the springs and sinks the wheels.
   // BetaTankSwap's createVehicle applies this offset in place of the hover tank's.
   spawnOffset = "0 0 0";

   debrisShapeName = "vehicle_land_mpbase_debris.dts";
   debris = ShapeDebris;

   drag = 0.0;
   density = 10.0;              // beta

   mountPose[0] = sitting;
   mountPose[1] = sitting;
   numMountPoints = 2;
   isProtectedMountPoint[0] = true;
   isProtectedMountPoint[1] = true;

   cameraMaxDist = 15;
   cameraOffset = 3;
   cameraLag = 1.5;
   explosion = LargeGroundVehicleExplosion;
   explosionDamage = 0.5;
   explosionRadius = 5.0;

   maxSteeringAngle = 0.5;      // beta -- 20 deg.

   // Rigid Body -- the BETA's. mass drives ride height; see the note above.
   mass = 1500;
   bodyFriction = 0.8;
   bodyRestitution = 0.5;
   minRollSpeed = 3;
   minDrag = 10;
   minImpactSpeed = 5;
   softImpactSpeed = 13;        // Play SoftImpact Sound
   hardImpactSpeed = 20;        // Play HardImpact Sound
   speedDamageScale = 0.01;

   // Object impact damage -- from the MPB; the beta set neither
   collDamageThresholdVel = 18;
   collDamageMultiplier   = 0.070;

   // The model has SIX wheel contact points, like the MPB: the four tyres (ground0-3, under
   // the tyre centres) and two hidden ones under the belly on the centreline (ground4-5,
   // with spring4-5). Retail only finds ground in a 1.6 m strip around each point; the beta
   // had the tyre points 0.7 m inboard, which left the outer half of each tyre in the dirt.
   // The two belly points carry load and damp bouncing without adding roll leverage. With
   // four points 8.1 m apart, the damping needed to stop the bouncing made the hull shake
   // at speed. Every value below is tuned for six points; they are wrong for a 4-point model.
   //
   // Engine: a tad faster than the MPB (8 * 745 per wheel, mass 2000, maxWheelSpeed 20).
   // Torque is per contact point, so 6.33 * 745 on six equals the beta's 9.5 * 745 on four.
   // Bot-driven in retail it tops out near 20 m/s; the MPB reaches about 19.
   engineTorque = 6.33 * 745;
   breakTorque = 6.33 * 745;
   maxWheelSpeed = 22;

   // Springs (tested in retail 25034 with the 2001 and community IFC22, parked and driven):
   //  - springForce 8000 on six points parks them half-compressed (0.7 m of travel).
   //  - springDamping 1400: lower and it bounces after landings; higher and the hull starts
   //    to flip side to side every tick at speed (retail steps physics in 32 ms ticks and
   //    the damper only works on compression).
   //  - antiSwayForce and antiRockForce stay 0. antiRockForce also damps yaw; on top of the
   //    tyres' own damping it made the nose wag every tick above ~20 m/s and halved the turn
   //    rate. Retail ignores gyroForce, gyroDamping and stabilizerForce.
   springForce = 8000;          // MPB: 8000, also on six points
   springDamping = 1400;        // MPB: 1300, beta: 700
   antiSwayForce = 0;           // MPB: 6000, beta: 4000
   antiRockForce = 0;
   staticLoadScale = 2;

   // Tires. Only friction and lateral damping come from the MPB, for the stick-slip
   // described above; the rest are the beta's.
   tireRadius = 1.6;
   tireFriction = 10.0;         // MPB (beta: 4.0)
   tireRestitution = 0.5;
   tireLateralForce = 3000;
   tireLateralDamping = 400;    // MPB (beta: 600)
   tireLateralRelaxation = 1;
   tireLongitudinalForce = 12000;
   tireLongitudinalDamping = 600;
   tireLongitudinalRelaxation = 1;
   tireEmitter = TireEmitter;

   maxDamage = 2.0;
   destroyedLevel = 2.0;

   isShielded = true;
   rechargeRate = 0.5;
   energyPerDamagePoint = 160;
   maxEnergy = 280;
   jetForce = 4000;
   minJetEnergy = 30;
   jetEnergyDrain = 2;

   jetSound = AssaultVehicleThrustSound;
   engineSound = AssaultVehicleEngineSound;
   squeelSound = AssaultVehicleSkid;
   softImpactSound = SoftImpactSound;
   hardImpactSound = HardImpactSound;
   // wheelImpactSound omitted: WheelImpactSound is not defined in this install, and
   // retail's own MPB has that same line commented out for the same reason.

   softSplashSoundVelocity = 5.0;
   mediumSplashSoundVelocity = 10.0;
   hardSplashSoundVelocity = 15.0;
   exitSplashSoundVelocity = 10.0;

   exitingWater      = VehicleExitWaterMediumSound;
   impactWaterEasy   = VehicleImpactWaterSoftSound;
   impactWaterMedium = VehicleImpactWaterMediumSound;
   impactWaterHard   = VehicleImpactWaterMediumSound;
   waterWakeSound    = VehicleWakeMediumSplashSound;

   minMountDist = 3;

   damageEmitter[0] = LightDamageSmoke;
   damageEmitter[1] = HeavyDamageSmoke;
   damageEmitter[2] = DamageBubbles;
   // y moved +0.75 with the model (its origin now sits between the axles)
   damageEmitterOffset[0] = "3.0 -2.25 2.5 ";
   damageEmitterOffset[1] = "-3.0 -2.25 2.5 ";
   damageLevelTolerance[0] = 0.3;
   damageLevelTolerance[1] = 0.7;
   numDmgEmitterAreas = 2;

   splashEmitter[0] = VehicleFoamDropletsEmitter;
   splashEmitter[1] = VehicleFoamEmitter;

   shieldImpact = VehicleShieldImpact;

   cmdCategory = "Tactical";
   cmdIcon = CMDGroundTankIcon;
   cmdMiniIconName = "commander/MiniIcons/com_tank_grey";
   targetNameTag = 'Assault Tank';
   targetTypeTag = 'Vehicle';
   sensorData = VehiclePulseSensor;
   sensorRadius = VehiclePulseSensor.detectRadius;

   checkRadius = 5.5535;
   observeParameters = "1 10 10";
   shieldEffectScale = "0.9 1.0 0.6";
   showPilotInfo = 1;
};

//------------------------------------------------------------------------------
// TURRET
//
// numWeapons = 2 is what makes cycling work. serverCmdSwitchVehicleWeapon and
// serverCmdSetVehicleWeapon (controlDefaults.cs) are already generic: they clamp against
// getDataBlock().numWeapons and map weapon 1 -> image slot 2, weapon 2 -> slot 4. No
// per-vehicle code is needed for the keybinds themselves.
//------------------------------------------------------------------------------

datablock TurretData(BetaAssaultTankTurret) : TurretDamageProfile
{
   className      = VehicleTurret;
   catagory       = "Turrets";
   shapeFile      = "betaturret_assaulttank_mortar.dts";
   preload        = true;
   computeCRC     = false;

   mass           = 1.0;   // not really relevant, it is mounted

   maxEnergy               = 1;
   maxDamage               = BetaAssaultVehicle.maxDamage;
   destroyedLevel          = BetaAssaultVehicle.destroyedLevel;
   repairRate              = 0;

   maxCapacitorEnergy      = 250;
   capacitorRechargeRate   = 1.0;

   thetaMin = 0;
   thetaMax = 100;

   inheritEnergyFromMount = true;
   firstPersonOnly = true;
   useEyePoint = true;
   numWeapons = 2;

   cameraDefaultFov = 90.0;
   cameraMinFov = 5.0;
   cameraMaxFov = 120.0;

   targetNameTag = 'Assault Tank Turret';
   targetTypeTag = 'Turret';
};

//------------------------------------------------------------------------------
// WEAPON 1 -- CHAINGUN, on turret node mount0, image slot 2
//
// turret_muzzlepoint.dts is an invisible marker: both barrels are already modelled into
// the beta turret, so the image only supplies a muzzle point and a state machine. Retail
// mounts visible barrel shapes instead, because its turret model has none of its own.
//------------------------------------------------------------------------------

datablock TurretImageData(BetaAssaultChaingunBarrel)
{
   shapeFile = "turret_muzzlepoint.dts";
   mountPoint = 0;

   projectile = AssaultChaingunBullet;
   projectileType = TracerProjectile;

   projectileSpread = 12.0 / 1000.0;

   usesEnergy = true;
   useMountEnergy = true;
   useCapacitor = true;
   fireEnergy = 7.5;
   minEnergy = 15.0;

   // Turret parameters
   activationMS      = 4000;
   deactivateDelayMS = 500;
   thinkTimeMS       = 200;
   degPerSecTheta    = 360;
   degPerSecPhi      = 360;
   attackRadius      = 1000;

   // State transitions
   stateName[0]                        = "Activate";
   stateTransitionOnNotLoaded[0]       = "Dead";
   stateTransitionOnLoaded[0]          = "ActivateReady";
   stateSound[0]                       = AssaultTurretActivateSound;

   stateName[1]                        = "ActivateReady";
   stateSequence[1]                    = "Activate";
   stateSound[1]                       = AssaultTurretActivateSound;
   stateTimeoutValue[1]                = 1;
   stateTransitionOnTimeout[1]         = "Ready";
   stateTransitionOnNotLoaded[1]       = "Deactivate";

   stateName[2]                        = "Ready";
   stateTransitionOnNotLoaded[2]       = "Deactivate";
   stateTransitionOnTriggerDown[2]     = "Fire";
   stateTransitionOnNoAmmo[2]          = "NoAmmo";

   stateName[3]                        = "Fire";
   stateSequence[3]                    = "Fire";
   stateSequenceRandomFlash[3]         = true;
   stateFire[3]                        = true;
   stateAllowImageChange[3]            = false;
   stateSound[3]                       = AssaultChaingunFireSound;
   stateScript[3]                      = "onFire";
   stateTimeoutValue[3]                = 0.1;
   stateTransitionOnTimeout[3]         = "Fire";
   stateTransitionOnTriggerUp[3]       = "Reload";
   stateTransitionOnNoAmmo[3]          = "noAmmo";

   stateName[4]                        = "Reload";
   stateSequence[4]                    = "Reload";
   stateTimeoutValue[4]                = 0.1;
   stateAllowImageChange[4]            = false;
   stateTransitionOnTimeout[4]         = "Ready";
   stateTransitionOnNoAmmo[4]          = "NoAmmo";
   stateWaitForTimeout[4]              = true;

   stateName[5]                        = "Deactivate";
   stateSequence[5]                    = "Activate";
   stateDirection[5]                   = false;
   stateTimeoutValue[5]                = 30;
   stateTransitionOnTimeout[5]         = "ActivateReady";

   stateName[6]                        = "Dead";
   stateTransitionOnLoaded[6]          = "ActivateReady";
   stateTransitionOnTriggerDown[6]     = "DryFire";

   stateName[7]                        = "DryFire";
   stateSound[7]                       = AssaultChaingunDryFireSound;
   stateTimeoutValue[7]                = 0.5;
   stateTransitionOnTimeout[7]         = "NoAmmo";

   stateName[8]                        = "NoAmmo";
   stateTransitionOnAmmo[8]            = "Reload";
   stateSequence[8]                    = "NoAmmo";
   stateTransitionOnTriggerDown[8]     = "DryFire";
};

//------------------------------------------------------------------------------
// WEAPON 2 -- MORTAR, on turret node mount1, image slot 4
//
// mountPoint 1 is the node the beta's own mortar barrel used.
//------------------------------------------------------------------------------

datablock TurretImageData(BetaAssaultMortarBarrel)
{
   shapeFile = "turret_muzzlepoint.dts";
   mountPoint = 1;

   projectile = AssaultMortar;
   projectileType = GrenadeProjectile;

   usesEnergy = true;
   useMountEnergy = true;
   useCapacitor = true;
   fireEnergy = 77.0;
   minEnergy = 77.0;

   // Turret parameters
   activationMS      = 4000;
   deactivateDelayMS = 1500;
   thinkTimeMS       = 200;
   degPerSecTheta    = 360;
   degPerSecPhi      = 360;
   attackRadius      = 1000;

   stateName[0]                        = "Activate";
   stateTransitionOnNotLoaded[0]       = "Dead";
   stateTransitionOnLoaded[0]          = "ActivateReady";

   stateName[1]                        = "ActivateReady";
   stateSequence[1]                    = "Activate";
   stateSound[1]                       = AssaultTurretActivateSound;
   stateTimeoutValue[1]                = 1.0;
   stateTransitionOnTimeout[1]         = "Ready";
   stateTransitionOnNotLoaded[1]       = "Deactivate";

   stateName[2]                        = "Ready";
   stateTransitionOnNotLoaded[2]       = "Deactivate";
   stateTransitionOnNoAmmo[2]          = "NoAmmo";
   stateTransitionOnTriggerDown[2]     = "Fire";

   stateName[3]                        = "Fire";
   stateSequence[3]                    = "Fire";
   stateTransitionOnTimeout[3]         = "Reload";
   stateTimeoutValue[3]                = 1.0;
   stateFire[3]                        = true;
   stateRecoil[3]                      = LightRecoil;
   stateAllowImageChange[3]            = false;
   stateSound[3]                       = AssaultMortarFireSound;
   stateScript[3]                      = "onFire";

   stateName[4]                        = "Reload";
   stateSequence[4]                    = "Reload";
   stateTimeoutValue[4]                = 1.0;
   stateAllowImageChange[4]            = false;
   stateTransitionOnTimeout[4]         = "Ready";
   stateWaitForTimeout[4]              = true;
   stateSound[4]                       = AssaultMortarReloadSound;

   stateName[5]                        = "Deactivate";
   stateDirection[5]                   = false;
   stateSequence[5]                    = "Activate";
   stateTimeoutValue[5]                = 1.0;
   stateTransitionOnLoaded[5]          = "ActivateReady";
   stateTransitionOnTimeout[5]         = "Dead";

   stateName[6]                        = "Dead";
   stateTransitionOnLoaded[6]          = "ActivateReady";
   stateTransitionOnTriggerDown[6]     = "DryFire";

   stateName[7]                        = "DryFire";
   stateSound[7]                       = AssaultMortarDryFireSound;
   stateTimeoutValue[7]                = 1.0;
   stateTransitionOnTimeout[7]         = "NoAmmo";

   stateName[8]                        = "NoAmmo";
   stateSequence[8]                    = "NoAmmo";
   stateTransitionOnAmmo[8]            = "Reload";
   stateTransitionOnTriggerDown[8]     = "DryFire";
};

//------------------------------------------------------------------------------
// WIRING
//
// Node 10 is the turret hardpoint (mount10 in the shape). Image slots 2 and 4 are fixed
// by controlDefaults.cs's weapon-select code, which maps weapon N to slot 2*N; the
// barrel's own mountPoint field decides which SHAPE node it hangs off, so slot and node
// are independent.
//------------------------------------------------------------------------------

function BetaAssaultVehicle::onAdd(%this, %obj)
{
   Parent::onAdd(%this, %obj);

   %turret = TurretData::create(BetaAssaultTankTurret);
   %turret.selectedWeapon = 1;
   MissionCleanup.add(%turret);
   %turret.team = %obj.teamBought;
   %turret.setSelfPowered();
   %obj.mountObject(%turret, 10);
   %turret.mountImage(BetaAssaultChaingunBarrel, 2);
   %turret.mountImage(BetaAssaultMortarBarrel, 4);
   %turret.setCapacitorRechargeRate(%turret.getDataBlock().capacitorRechargeRate);
   %obj.turretObject = %turret;

   // vehicle turrets should not auto fire at targets
   %turret.setAutoFire(false);

   setTargetSensorGroup(%turret.getTarget(), %turret.team);
   setTargetNeverVisMask(%turret.getTarget(), 0xffffffff);

   // z0dd - ZOD, 4/10/04. ilys - Start checkSpeed schedule on MPB
   // Same safety here: a wheeled vehicle that clips through the terrain (a physics
   // glitch, not normal driving) falls forever and its velocity climbs without bound.
   // checkSpeed below watches for that and self-destructs before it can do worse.
   %this.checkSpeed(%obj);
}


function BetaAssaultVehicle::checkSpeed(%data, %obj)
{
   if(!isObject(%obj))
      return;

   if(isEventPending(%obj.speedCheck))
      cancel(%obj.speedCheck);

   if(VectorLen(%obj.getVelocity()) > 200)
   {
      // MPB only has a driver seat; this tank also has a gunner at node 1.
      if(%obj.getMountNodeObject(0)) %obj.getMountNodeObject(0).scriptKill($DamageType::Crash);
      if(%obj.getMountNodeObject(1)) %obj.getMountNodeObject(1).scriptKill($DamageType::Crash);

      %obj.setDamagelevel(4);
      return;   // already gone -- no point polling a wreck that can't move anymore
   }
   %obj.speedCheck = %data.schedule(5000, "checkSpeed", %obj);
}



function BetaAssaultVehicle::onDestroyed(%this, %obj, %prevState)
{
   Parent::onDestroyed(%this, %obj, %prevState);
   %this.schedule(500, 'onAvoidCollisions', %obj);
}



function BetaAssaultVehicle::playerMounted(%data, %obj, %player, %node)
{
   if(%node == 0)
   {
      commandToClient(%player.client, 'setHudMode', 'Pilot', "Assault", %node);
   }
   else if(%node == 1)
   {
      %turret = %obj.getMountNodeObject(10);
      %player.vehicleTurret = %turret;
      %player.setTransform("0 0 0 0 0 1 0");
      %player.lastWeapon = %player.getMountedImage($WeaponSlot);
      %player.unmountImage($WeaponSlot);
      if(!%player.client.isAIControlled())
      {
         %player.setControlObject(%turret);
         %player.client.setObjectActiveImage(%turret, 2);
      }
      %turret.turreteer = %player;

      $aWeaponActive = 0;
      commandToClient(%player.client, 'SetWeaponryVehicleKeys', true);
      %turret.selectedWeapon = 1;
      // No setVWeaponsHudActive() here on purpose: retail has that line, and its
      // 'showVehicleWeapons' partner, commented out in AssaultVehicle::playerMounted --
      // the vehicle-weapon HUD is never populated for this vehicle class, so setting an
      // active index into it at mount time has nothing to act on. serverCmdSetVehicleWeapon
      // calls it anyway once the gunner actually cycles.
      commandToClient(%player.client, 'setHudMode', 'Pilot', "Assault", %node);
   }

   // update observers who are following this guy...
   if(%player.client.observeCount > 0)
      resetObserveFollow(%player.client, false);

   %passString = buildPassengerString(%obj);
   for(%i = 0; %i < %data.numMountPoints; %i++)
      if(%obj.getMountNodeObject(%i) > 0)
         commandToClient(%obj.getMountNodeObject(%i).client, 'checkPassengers', %passString);
}

function BetaAssaultVehicle::deleteAllMounted(%data, %obj)
{
   if(isEventPending(%obj.speedCheck))
      cancel(%obj.speedCheck);

   %turret = %obj.getMountNodeObject(10);
   if(!isObject(%turret))
      return;

   if(%client = %turret.getControllingClient())
   {
      %client.player.setControlObject(%client.player);
      %client.player.mountImage(%client.player.lastWeapon, $WeaponSlot);
      %client.player.mountVehicle = false;
   }
   %turret.schedule(2000, "delete");
}

//------------------------------------------------------------------------------
// TURRET BEHAVIOUR
//------------------------------------------------------------------------------

// Trigger 0 fires whichever weapon is selected; trigger 2 leaves the seat. Only one image
// may be triggered at a time or both barrels fire together, so the unselected slot is
// explicitly cleared -- that is why this is not just setImageTrigger(slot, %state).
function BetaAssaultTankTurret::onTrigger(%data, %obj, %trigger, %state)
{
   switch (%trigger)
   {
      case 0:
         %obj.fireTrigger = %state;
         if(%obj.selectedWeapon == 1)
         {
            %obj.setImageTrigger(4, false);
            %obj.setImageTrigger(2, %state);
         }
         else
         {
            %obj.setImageTrigger(2, false);
            %obj.setImageTrigger(4, %state);
         }

      case 2:
         if(%state)
            %obj.getDataBlock().playerDismount(%obj);
   }
}

function BetaAssaultTankTurret::playerDismount(%data, %obj)
{
   %obj.fireTrigger = 0;
   %obj.setImageTrigger(2, false);
   %obj.setImageTrigger(4, false);

   %client = %obj.getControllingClient();
   // AI mounts report %client = -1
   if(%client > 0)
      %client.player.mountImage(%client.player.lastWeapon, $WeaponSlot);
   %client.player.mountVehicle = false;

   setTargetSensorGroup(%obj.getTarget(), 0);
   setTargetNeverVisMask(%obj.getTarget(), 0xffffffff);
}

// Damage taken by the turret belongs to the vehicle carrying it.
function BetaAssaultTankTurret::damageObject(%this, %targetObject, %sourceObject, %position,
                                             %amount, %damageType, %vec, %client, %projectile)
{
   %vehicle = %targetObject.getObjectMount();
   if(%vehicle)
      %vehicle.getDataBlock().damageObject(%vehicle, %sourceObject, %position, %amount,
                                           %damageType, %vec, %client, %projectile);
}

// Keep the vehicle's damage level in step when the turret is REPAIRED. The beta left this
// empty; retail added it, and without it a repaired turret leaves the vehicle still damaged.
function BetaAssaultTankTurret::onDamage(%data, %obj)
{
   %newDamageVal = %obj.getDamageLevel();
   if(%obj.lastDamageVal !$= "")
      if(isObject(%obj.getObjectMount()) && %obj.lastDamageVal > %newDamageVal)
         %obj.getObjectMount().setDamageLevel(%newDamageVal);
   %obj.lastDamageVal = %newDamageVal;
}




package BetaTankSwap
{
   function HoverVehicleData::create(%block, %team, %oldObj)
   {
      if(%block.getName() $= "AssaultVehicle" && isObject(betaTank))
         return WheeledVehicleData::create(BetaAssaultVehicle, %team, %oldObj);
      return Parent::create(%block, %team, %oldObj);
   }

   // The station places the vehicle with the spawnOffset of the block it was asked for, the
   // hover tank's. Swap in the beta tank's own offset.
   function createVehicle(%client, %station, %blockName, %team, %pos, %rot, %angle)
   {
      if(%blockName $= "AssaultVehicle" && isObject(betaTank))
         %pos = VectorAdd(%pos, VectorSub(BetaAssaultVehicle.spawnOffset, AssaultVehicle.spawnOffset));
      Parent::createVehicle(%client, %station, %blockName, %team, %pos, %rot, %angle);
   }

   function vehicleListRemove(%data, %obj)
   {
      if(%data.getName() $= "BetaAssaultVehicle")
         Parent::vehicleListRemove(AssaultVehicle, %obj);
      else
         Parent::vehicleListRemove(%data, %obj);
   }
};
activatePackage(BetaTankSwap);