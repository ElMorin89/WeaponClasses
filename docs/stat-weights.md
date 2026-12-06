# Stat weights

A card's score is the sum of its weighted effects. Buffs add points and nerfs subtract points. Each scored stat uses the same gun weight in both directions. Vanilla supplies the observed sizes for the scale. The points and weights below are rules for WeaponClasses.

## Asserted base points

### Vanilla observations

The sheet contains 67 cards: 17 common, 33 uncommon, and 17 rare. Counts below are distinct cards. `(C/U/R)` splits the total by rarity and includes both directions of change. The upside columns report buffs, with important drawbacks identified separately. The audit uses the sheet's numeric columns and card text. The installed vanilla card prefabs resolve differences between the two and identify several fields hidden from the card text. [Vanilla community sheet, pinned revision](https://github.com/bgkillas/round/blob/5a11755f494d20a6d48773229d55a21db9bc0f82/stat.csv)

| Stat | Cards (C/U/R) | Common upside | Uncommon upside | Rare upside |
| --- | --- | --- | --- | --- |
| Damage multiplier | 17 (5/10/2) | +60% Wind Up, +70% Poison, +100% Combine | +25% Bouncy and Parasite, +100% Careful Planning and Glass Cannon | None to flat damage. Trickster boosts damage after a bounce. |
| Fire rate, from attack interval | 10 (3/5/2) | None. The three intervals get 25%, 50%, or 100% longer. | Ricochet gives a ×0.75 interval, about +33% rate. Spray gives a ×1/11 interval with −75% damage. | Demonic Pact sets a ×0.025 interval and charges health per shot. |
| Magazine ammo | 7 (3/3/1) | +3 Burst. Combine and Poison take away 2 and 1, respectively. | +5 Barrage and Buckshot, +12 Spray | +9 Demonic Pact |
| Bullet launch speed | 7 (4/2/1) | +100% Steady Shot and Wind Up, +150% Quick Shot, +250% Fastball | +250% hidden on Buckshot. Homing applies −30%. | None. Remote applies −40%. |
| Reload duration | 35 (13/16/6) | −30% Fast Forward and Poison | −70% Quick Reload | None |
| Simultaneous projectiles | 2 (0/2/0) | None | +4 Barrage and Buckshot, with −70% and −60% damage modifiers, respectively | None |
| Spread | 4 (1/3/0) | None. Burst adds 0.04 spread. | None. Spray, Barrage, and Buckshot add 0.10, 0.13, and 0.50 spread. | None |
| Max health, persistent | 24 (6/12/6) | +30% to +100% | +25% to +50% | +25% to +50% |
| Block cooldown | 18 (2/11/5) | None | −30% Defender | −30% Teleport |
| Bullet bounces | 5 (0/4/1) | None | +1 Target Bounce, +2 Bouncy and Ricochet, +5 Mayhem | +2 Trickster |
| Lifesteal, on hit | 3 (1/2/0) | +75% Leech | +30% Taste of Blood, +50% Parasite | None. Lifestealer is a proximity effect. |

- **Reload and block taxes.** The 35 reload changes include 23 cards at +0.25 s and nine at +0.50 s. Of the 18 block cooldown changes, 14 add 0.25 s and two add 0.50 s. Homing's printed reload tax and Echo's printed block tax have no matching prefab modifier or numeric sheet entry.
- **Other persistent drawbacks.** Timed Detonation and Mayhem reduce damage by 15%. Target Bounce and Trickster reduce it by 20%. Toxic Cloud has a hidden 25% damage cut. Careful Planning, Explosive Bullet, and Homing lengthen the firing interval by 150%, 100%, and 50%, respectively. Toxic Cloud lengthens it by 20%. Phoenix's persistent health cost is 35%.
- **Ambiguous labels.** Burst's text describes two extra sequential shots and a 60% damage cut. Its prefab gives a three-shot burst, zero extra simultaneous pellets, and a ×0.60 damage modifier, which is a 40% cut. Demonic Pact's +9 refers to magazine ammo, and Poison's −1 is also ammo. Fast Forward's +100% applies to simulation speed. Glass Cannon prints a 100% health penalty and its prefab sets health to ×0.50. Chase advertises +30% health on a second serialized modifier. The first modifier, which the game reads for persistent stats, is neutral.

### Card-text effects outside the numeric totals

This tally covers additional effects stated in the description and stat text. The counts again use distinct cards within each group. A card can appear in several groups. Conditional damage, speed, and other modifiers are tallied here apart from the persistent totals. “Unspecified” means the sheet gives the mechanic with no printed size.

| Effect | Cards (C/U/R) | Printed size and condition |
| --- | --- | --- |
| Conditional health | 2 (0/1/1) | Brawler lists +200% HP with a 3 s timing tied to damage dealt. Pristine Perseverance gives +400% HP above 90% HP. |
| Conditional movement speed | 2 (0/2/0) | Chase gives +60% toward the opponent. Taste of Blood lists +50% with a 3 s timing tied to damage dealt. |
| Healing on block or by proximity | 2 (1/0/1) | Healing Field creates a healing area on block. Lifestealer drains nearby opponents. Amounts and rates unspecified. |
| Incoming damage delay | 1 (0/1/0) | Decay spreads damage taken over 4 s. |
| Respawn | 1 (0/0/1) | Phoenix gives one respawn. Its max-health cost is in the persistent totals. |
| Health spent per shot | 1 (0/0/1) | Demonic Pact costs 10 HP per shot. |
| Area, explosion, or splash damage | 9 (1/4/4) | Overpower deals 15% of the player's max HP as area damage on block. Demonic Pact lists +2 splash damage. Timed Detonation's bombs explode after 0.5 s, with damage unspecified. Damage sizes are also unspecified for Bombs Away (bombs on block), Explosive Bullet (impact), Static Field (block), Radiance (waves during reload, increasing in frequency), Saw (on block), and Toxic Cloud (on impact). |
| Outgoing damage over time | 2 (1/1/0) | Poison deals bullet damage over 3 s and Parasite over 5 s. These are durations. Their printed damage modifiers are in the persistent totals. |
| Next-shot damage, speed, and on-block effects | 1 (0/1/0) | Empower increases the next shot's damage and speed after blocking and applies on-block effects at the hit location. Both increases are unspecified. |
| Damage as the bullet travels | 1 (0/1/0) | Grow increases damage over flight time. Increase unspecified. |
| Speed or damage after a bounce | 2 (0/1/1) | Ricochet halves bullet speed on a bounce. Trickster gives +80% damage per bounce. |
| Slow effects | 6 (2/2/2) | Cold Bullets gives +70% bullet slow. Magnitudes are unspecified for Frost Slam (on block), EMP (ring of projectiles on block), Static Field (field on block), Chilling Presence (nearby enemies), and Toxic Cloud (on impact). |
| Stun | 2 (1/0/1) | Dazzle stuns repeatedly on bullet hits. Supernova stuns after a delay. Stun duration and frequency unspecified. |
| Silence | 1 (0/1/0) | Silence affects nearby enemies on block. Duration and radius unspecified. |
| Push and pull | 4 (0/3/1) | Implode and Supernova pull enemies. Shockwave pushes enemies on block, and Thruster pushes targets with bullet-mounted thrusters. Force unspecified. |
| Homing, bounce aiming, and manual steering | 3 (0/2/1) | Homing tracks visible targets, Target Bounce aims at visible targets after a bounce, and Remote lets the player steer the projectile. Steering strength unspecified. |
| Terrain traversal | 2 (0/1/1) | Drill Ammo gives 7 m of wall penetration. Sneaky avoids the ground, with distance unspecified. |
| Extra block triggers or block refresh | 4 (0/2/2) | Echo adds a delayed block. Shield Charge adds an automatic block after charging. Shields Up blocks on the last bullet. Refresh restores a block on damage. Each describes one block event. |
| Displacement on block | 2 (0/1/1) | Shield Charge launches the player forward and Teleport moves them forward instantly. Distances unspecified. |
| Automatic shot on block | 1 (0/1/0) | Radar Shot fires at a detected enemy after blocking. Scan distance and timing unspecified. |
| Conditional reload | 2 (0/1/1) | Scavenger reloads on dealing damage and Tactical Reload on block. Ammo amount and timing unspecified. |
| Continuous reload toggle | 1 (0/0/1) | Shields Up disables continuous reload. |
| Standing-still ability | 1 (0/0/1) | Abyssal Countdown triggers an ability while standing still. The effect and timing are unspecified in the sheet. |
| Bullet simulation speed | 1 (1/0/0) | Fast Forward prints +100% projectile speed with the original trajectory. The prefab applies it to simulation speed. |
| Projectile size | 1 (1/0/0) | Big Bullet enlarges bullets. Size unspecified. |
| Sequential shots | 1 (1/0/0) | Burst lists +2 shots in a sequence. Spacing unspecified. |

The prefabs supply additional values absent from the printed text. Big Bullet adds 0.50 to bullet size, and Burst uses 0.025 s between shots. Homing and Buckshot (two uncommon) set bullet gravity to ×0.50 and ×0. Buckshot (one uncommon) adds 10 drag, sets a 0.20 s bullet lifetime, and has ×2.50 knockback. Spray (one uncommon) has a ×0.25 body-recoil modifier. Demonic Pact (one rare) disables autofire. Overheat fields vary on four uncommon and two rare cards, with effects unspecified in the sheet.

### Signed scoring units

Divide the effect size by the relevant unit, then apply its sign. Fractions count. Put a flat time change in the same units as a relative change by dividing seconds by the applicable starting duration. Keep temporary effects and special procs out of this scale until their rules are set.

| Stat | Pure buff worth +1 | Nerf worth −1 | Vanilla anchor and choice |
| --- | --- | --- | --- |
| Damage | +25% damage | −25% damage | Bouncy and Parasite give +25%. Homing's numeric stat and text both show −25%. |
| Firing interval | 25% shorter | 25% longer | Ricochet's ×0.75 and Tank's ×1.25 give the two anchors. A ×0.75 interval means about +33% shots per second. Convert any rate claim to an interval before scoring. |
| Magazine ammo | +1 round | −1 round | Poison shows the smallest discrete cost. Burst's +3 is a package, so one round is the smaller unit for a repeatable buff. |
| Bullet launch speed | +50% launch speed | −50% launch speed | This is half the smallest common upside in the launch-speed column, seen on Steady Shot and Wind Up. Homing's −30% and Remote's −40% are fractional costs on that same scale. |
| Reload duration | 15% shorter | 15% longer | This is half the common 30% duration cut on Fast Forward and Poison. The additive vanilla taxes convert to fractions of the applicable starting duration. |
| Simultaneous projectiles | +1 projectile | −1 projectile, where the base permits it | One projectile is the smallest repeatable step in the +4 Barrage and Buckshot packages. The negative step mirrors the unit. Vanilla has no matching numeric pellet reduction in the sheet. |
| Recoil | −15 `Gun.recoil` | +15 `Gun.recoil` | One step is a tenth of the stock held gun's recoil coefficient of 150. It changes the impulse on the gun's Rigidbody2D each time it fires. |
| Projectile size | +0.10 `Gun.size` | −0.10 `Gun.size` | One step is a fifth of Big Bullet's +0.50. It changes the radius of the shot's sweep against players. |

Score magazine ammo using the effective change at the point the card applies in pick order. Subtract the starting magazine capacity from the resulting capacity after applying the game's clamp of 1 to 90 rounds. Multiply that difference by the gun's ammo weight. From a four-round Glock, a nominal −4 leaves one round and scores −3. At the upper limit, a nominal +4 from 89 rounds adds one round and scores +1 before the gun weight.

## Asserted gun weights

The opening profiles are the reference. For each row, normalize the stated base measurement to the median measurement of the three shipped entry guns, so that the median has weight one. The underlying units and ratios matter more than rounding. This is a scoring convention drawn from the bases. It leaves questions about real hit rates, projectile patterns, and other playtesting outcomes open. [Pistol base](weapons/pistol.md#base) · [Shotgun base](weapons/shotgun.md#base) · [SMG base](weapons/smg.md#base)

| Stat | What the base measures | Pistol | Shotgun | SMG | Sniper | Assault rifle |
| --- | --- | --- | --- | --- | --- | --- |
| Damage | Damage per projectile divided by 0.50. The same percent moves the high-damage single shot by a larger absolute amount. | **1.40**, damage 0.70 | **1.00**, damage 0.50 | **0.60**, damage 0.30 | Pending | Pending |
| Firing interval | 0.40 divided by the attack interval. A shorter interval gives a higher base firing cadence for the same relative change. | **1.00**, interval 0.40 | **0.50**, interval 0.80 | **1.60**, interval 0.25 | Pending | Pending |
| Magazine ammo | Four divided by magazine capacity. A bullet added or removed changes a larger share of a short magazine. | **1.00**, four rounds | **1.00**, four rounds | **2/3**, six rounds | Pending | Pending |
| Bullet launch speed | Base launch-speed multiplier divided by 1.50. The same percent moves a larger base multiplier farther in launch-speed units. | **2/3**, launch speed 1.00 | **4/3**, launch speed 2.00 | **1.00**, launch speed 1.50 | Pending | Pending |
| Reload duration | Declared profile duration divided by 1.60. The same fraction is more seconds on a longer declared reload. | **0.625**, reload 1.00 | **1.25**, reload 2.00 | **1.00**, reload 1.60 | Pending | Pending |
| Simultaneous projectiles | Base projectiles divided by one. The higher weight marks the shotgun's simultaneous pattern as central. | **1.00**, one projectile | **4.00**, four projectiles | **1.00**, one projectile | Pending | Pending |
| Recoil | `clamp(attack interval, 0, 1) / 0.40`. This is the change in velocity impulse per unit of recoil, normalized to the pistol's interval. | **1.00**, interval 0.40 | **2.00**, interval 0.80 makes every recoil step twice as large | **0.625**, interval 0.25 makes each recoil step smaller | Pending | Pending |
| Projectile size | Median opening hit radius divided by the gun's opening hit radius. A fixed size step changes a larger fraction of a narrower player-hit sweep. | **≈0.936**, opening radius 0.4458 | **≈1.144**, opening radius 0.3647 | **1.00**, median opening radius 0.4172 | Pending | Pending |

Reload weights describe the declared `Gun.reloadTime` profiles. The installed game's active reload timer reads `GunAmmo`, which is a separate calculation. Launch-speed weights price the launch-speed field. Range, drag, simulation speed, and pellet hit coverage stay outside that measurement.

Using the locked weights, a pistol's +25% damage scores `1 × 1.40 = 1.40`. A 25% shorter firing interval adds `1 × 1.00 = 1.00`. A 15% longer reload then subtracts `1 × 0.625 = 0.625`, yielding `1.775`.

### Recoil, projectile size, and autofire

- **Recoil.** `Gun.DoAttack` applies an impulse to the gun's rigidbody proportional to its mass, `Gun.recoil`, and the cooldown clamped to 0–1. `Holding.FixedUpdate` pulls the gun back toward the hand and damps its velocity. With the stock coefficient of 150 and interval of 0.30, the initial speed change is 45. The SMG uses 30 at interval 0.25 for a light kick of 7.5. The pistol uses 60 at 0.40 for a controlled kick of 24. The shotgun uses 90 at 0.80 for a stronger kick of 72 and a longer recovery interval. SIG and Benelli keep their family's coefficient and use their own intervals. The recoil price applies to this kick field. Vanilla's Spray modifier targets `bodyRecoil` through `recoilMuiltiplier`.
- **Projectile size.** The installed game's `Gun.ApplyProjectileStats` adds `Gun.size` to `RayCastTrail.extraSize`, and `RayCastTrail.Update` sweeps a circle of the resulting radius against the player mask. An offline test placed a collider off the same shot path. The pistol's 0.3557 radius with zero bonus missed it, and its 0.4458 caliber-derived radius hit it. Wall contact uses a separate ray.
- **Caliber scale.** Multiply the bullet or pellet diameter in millimeters by 0.01 to obtain the additive hit-radius bonus in ROUNDS units. This game scale keeps the 9.01 mm bonus at 0.0901, below one fifth of Big Bullet's +0.50. No. 8 birdshot at 2.29 mm gives the shotgun a smaller bonus of 0.0229. The stock projectile prefab starts with damage 55. For these opening profiles, the radius is `0.30 + (55 × profile damage)^0.85 / 400 + Gun.size`. Those opening radii determine the weights. [SAAMI shot-size reference](https://saami.org/glossary/shot-size/)
- **Autofire.** This is an on/off permission with no score. The SMG starts with autofire enabled. The pistol and shotgun profiles and their current evolutions require separate presses. An evolution can explicitly enable the flag. The vanilla firing handler also checks the effective firing interval for held-input repeat.
- **Dash.** One dash on block, either forward or backward, taken once. It is a flag with no point size.

### Power and drop rate

Every other card uses one scale. Its score is both its power and its drop rate. A common score is a common drop. An uncommon score is an uncommon drop. The same is true for rare and legendary.

Three roles are the exception. They are stronger than the drop rate suggests, so a player takes them in order to evolve, and they appear often enough that the evolution happens during a game.

| Role | Power | Drop rate |
| --- | --- | --- |
| The three cards that must be owned before the next base gun | Rare | Uncommon |
| The evolution, the card that replaces the base gun | Legendary | Rare |
| An archetype | Above the legendary band | Legendary |

The three shipped pistol upgrades and the three shipped shotgun upgrades are still common drops. SIG and Benelli are not yet rare drops. That retune is separate from scoring a new card.

### Rarity bands pending a decision

These are the existing project thresholds. Vanilla Quick Reload's 70% cut scores about 4.67 at neutral weight even though vanilla makes it uncommon. The locked shotgun projectile weight also puts the existing Common Extra Pellet at 4. Should these bands price future repeatable cards even where their scores disagree with vanilla and the shipped commons, or should the scale or bands be recalibrated for those cases?

| Score | Rarity |
| --- | --- |
| Under 1.5 | Common |
| 1.5 to under 2.5 | Uncommon |
| 2.5 to under 4 | Rare |
| 4 or more | Legendary |

## Point sizes without a gun weight

These stats have a point size and no pistol, shotgun, SMG, sniper, or assault rifle weight. A later step can weight the points against the five bases. The same change is worth the same points on every gun. A baseline is a standalone step taken from a vanilla package, or from the field itself when vanilla never ships the stat alone.

| Stat | +1 | −1 | Why this size |
| --- | --- | --- | --- |
| Spread | −0.04 `Gun.spread` | +0.04 `Gun.spread` | Baseline. Burst adds 0.04, the smallest vanilla widen, inside its burst package. |
| Bullet simulation speed | +50% `Gun.projectielSimulatonSpeed` | −50% | Baseline. Fast Forward is the only vanilla change, at ×2, and it also cuts reload to ×0.70. One point is half of that multiplier. |
| Drag | −5 `Gun.drag` | +5 `Gun.drag` | Baseline. Buckshot adds 10 inside a package. One point is half of that add. Less drag keeps the shot's speed. |
| Bullet lifetime | +1 second `Gun.destroyBulletAfter` | −1 second | Baseline. There is no separate range field. Buckshot's 0.20 s is a packaged override, not a small delta. |
| Bullet gravity | ×0.50 `Gun.gravity` | ×1.50 `Gun.gravity` | Baseline. Homing's ×0.50 is the vanilla reduction, inside a package. Less gravity is the flatter shot. |
| Burst | +1 `Gun.bursts` | −1 `Gun.bursts` | Baseline. Vanilla Burst sets 3, inside a package. The 0.025 s gap on that card is not a separate point. |
| Player body recoil | ×0.75 `Gun.bodyRecoil` | ×1.25 `Gun.bodyRecoil` | Baseline. Spray uses ×0.25 and Overcharge ×3.5, both inside packages. The field is stored and never read. |
| Health | +25% max health | −25% max health | The smallest persistent prefab buff is ×1.25. Stock max health is 100, so one point is 25 HP. |
| Regen | +1 HP per second | −1 HP per second | Baseline. No extracted card and no sheet cell set a flat rate. One point restores the stock bar in 100 seconds. |
| Jump height | +25% jump force | −25% jump force | Baseline. No extracted card changes `CharacterStatModifiers.jump`. |
| Jump count | +1 jump | −1 jump | Baseline. The stock character has one jump. No extracted card changes the count. |
| Move speed | +25% movement force | −25% movement force | Baseline. No unconditional vanilla card sets `movementSpeed`. |
| Block count | +1 additional block | −1 additional block | Baseline. Echo sets one extra pulse inside a health package. |
| Block cooldown | 30% shorter | 30% longer | Defender and Teleport set the multiplier to ×0.70. The stock timer is 4 seconds. |

- **Spread.** `Gun.getShootRotation` draws `Random.Range(-spread, spread)`, divides that offset by `(1 + projectileSpeed × 0.5) × 0.5`, and multiplies it by `multiplySpread`. The pistol's spread is 0, so the draw is 0 and the shot is already straight. A negative spread covers the same cone as the positive value of the same size, because the draw runs between `-spread` and `spread`. One point of tighter spread from the pistol does not straighten the shot. It opens the same cone as one point of wider spread. Tighter spread only narrows a cone that is already positive, and it cannot go below a zero-width shot.
- **Bullet simulation speed.** `Gun.ApplyProjectileStats` multiplies `MoveTransform.simulationSpeed` by `projectielSimulatonSpeed`. `MoveTransform.Update` then multiplies both the movement step and the drag step by that speed, so the same forces play out in less real time.
- **Drag.** The gun copies `drag` onto the projectile and clamps it to 0–45. While speed is above `dragMinSpeed` (default 1) and above 2, unless `allowStop` is set, the projectile removes `clamp(drag × dt × simulationSpeed, 0, 1)` of its velocity each update.
- **Bullet lifetime.** There is no range field. When `destroyBulletAfter` is not 0, the gun replaces `RemoveAfterSeconds.seconds`. A 0 leaves the component's 3 second default. The card copy is also a replacement, not a sum. Reach is that lifetime times the bullet's simulated velocity. Score a card that sets the timer by the difference, in seconds, from the timer it replaces.
- **Bullet gravity.** `Gun.gravity` multiplies `MoveTransform.gravity`, whose component default is 30, and it multiplies `worldForce`. Buckshot's ×0 cancels that drop inside its package. One point matches Homing's ×0.50, and the opposite point is ×1.50.
- **Burst.** `FireBurst` repeats `clamp(bursts, 1, 100)` times and waits `timeBetweenBullets` between passes. A field of 0 and a field of 1 both fire once, so the first extra shot is the step from 1 to 2. A −1 cannot remove the shot the trigger already fires at 0 or 1. Cards add to `bursts`.
- **Player body recoil.** Card application does `bodyRecoil *= recoilMuiltiplier`. No method reads `bodyRecoil`. Every gun in the extracted card assets stores 0, so Spray's ×0.25 and Overcharge's ×3.5 change nothing there. The kick the player feels is `Gun.recoil`, priced above. This point does not move the player unless some later code reads the field.
- **Health.** Card application does `maxHealth *= health`, then rebuilds the body from that total. The same percent is the same share of the stock 100 HP bar on every gun.
- **Regen.** While `regeneration` is positive, `HealthHandler.Update` heals `regeneration` HP times the frame time. Cards add to `CharacterStatModifiers.regen`. Healing Field remains a conditional effect and is not this point.
- **Jump height.** `PlayerJump` multiplies the jump impulse, and the short upward force during the first 0.2 seconds, by `stats.jump`.
- **Jump count.** Card application adds `numberOfJumps` to `CharacterData.jumps`. `PlayerJump` refills `currentJumps` from that count and spends one per jump.
- **Move speed.** `PlayerMovement.Move` multiplies the movement force by `movementSpeed`. Air control stays a separate 0.3 factor and is not part of this point.
- **Block count.** On the first block, `Block` schedules one extra pulse per `additionalBlocks`, 0.2 seconds apart, and those pulses do not reset the cooldown.
- **Block cooldown.** `Block.Cooldown` is `(cooldown + cdAdd) × cdMultiplier`, and a reset sets `cooldown` to 4. A +0.25 second `cdAdd` is `0.25 / 4` of that stock timer, which is 0.208 of this 30% point.

## Unweighted stats waiting on a decision

A pending stat or gun has no scoring weight. Decide its rule before using the effect to reach a rarity band or pay for a buff.

| Stat or gun | Decision needed |
| --- | --- |
| Sniper | Its opening base is unwritten. Damage, firing interval, magazine ammo, bullet launch speed, reload duration, simultaneous projectiles, recoil, and projectile-size weights all wait for that base. |
| Assault rifle | Its opening base is unwritten. Damage, firing interval, magazine ammo, bullet launch speed, reload duration, simultaneous projectiles, recoil, and projectile-size weights all wait for that base. |
| Block refresh | Refresh restores a block when the player takes damage. That trigger is separate from the additional-block count. |
| Bullet bounces | Vanilla pairs bounce counts with distinct aiming, speed, or damage effects. Decide whether to score bounce counts separately. |
| Bullet speed and damage after a bounce | The Ricochet and Trickster effects depend on actually bouncing. Effective value requires a bounce assumption. |
| Lifesteal | Hit-based lifesteal and proximity drain have different conditions. The gun bases give no sustain budget. |
| Knockback and push or pull force | Buckshot's modifier and block-triggered forces have different uses and no shared price. |
| Bullet slow, enemy slow, and stun | Vanilla effects alter different targets and durations. Decide the unit for control effects. |
| Silence | Silence applies on block. The sheet supplies no duration or radius to set a price. |
| Next-shot damage, speed, and inherited on-block effects | Empower alters the next shot and carries block effects to its impact. Persistent speed and damage weights leave the trigger and contingent effects unpriced. |
| Homing, steering, and wall penetration | These change projectile behavior. Drill distance and trajectory changes have no shared pure-stat unit. |
| Conditional damage, damage over time, and area damage | Travel, blocking, clouds, and detonations introduce different conditions. Flat damage weights cannot price them from the sheet. |
| Incoming damage delay | Decay spreads damage over time. That defensive effect needs a separate price. |
| Overheat | The card prefabs contain hidden values, and the sheet and weapon bases provide no scoring unit. |
| Automatic reload, ammo refill triggers, and reload-triggered effects | Shields Up, Scavenger, Tactical Reload, and Radiance alter events or behavior. Their effects need their own rules. |
| Respawn and health spent per shot | Phoenix and Demonic Pact trade health for different effects. Their life and self-damage costs need independent rules. |
| Block-triggered displacement | Shield Charge and Teleport change position on a trigger. The gun profiles supply no movement or displacement baseline. |
| Automatic shots on block | Radar Shot depends on target detection. The gun bases supply no scan or trigger budget. |
| Standing-still ability | Abyssal Countdown gives a trigger without a quantified effect. A price requires a defined effect and timing. |
