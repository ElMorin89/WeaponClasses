# Roadmap

Global plan for the WeaponClasses mod. This file says what we intend to build and what still has to land in the game. It does not hold task status, acceptance criteria, or implementation notes. Those live in `.local/tasks/`.

Check an item only when that capability is actually in the mod. An empty box means it is still to come.

Agents cross-check task files against these ids with `python3 .local/scripts/crosscheck.py`.

## Direction

The first pick is a weapon, and it is required. The five entries are pistol, shotgun, SMG, sniper, and assault rifle. That card replaces the gun with a base stat block.

Each gun has its own cards for damage, attack speed, reload, ammo, projectiles, spread, bullet speed, bullet simulation speed, drag, range, autofire, recoil, bullet gravity, projectile size, and burst. The same tier is a different number on each gun, because one bullet on a sniper is not one bullet on an SMG. A sniper's ammo cards start at uncommon. An SMG can take ammo earlier, in larger flats that are still a small share of its magazine. A common card is one small bonus. An uncommon card is a stronger step, or two small ones. A rare card mixes several bonuses at different strengths. The cards follow the gun: a precision gun gets a straighter, faster, harder shot before it gets more ammo. The agent proposes those cards. Playtesting decides what is too strong. There is no card cap. Every other card drops at the rarity its score earns. The three cards required before the next base are the exception: uncommon drops with rare-level stats, so players take them and the evolution still happens during a game. That evolution card has legendary-level stats and a rare drop. An archetype is stronger than that and has a legendary drop. The rebuild then keeps every card already picked.

Health, regen, and jump height are general. Jump count, block count, and block cooldown are general and come in tiers. Move speed is general. Dash is general too: one dash on block, either forward or backward, taken once. Body size, player gravity, lifesteal, knockback, and bounces are not part of this mod.

After the gun, two more entries are optional, one of each. Shield is slit, full front, or back plate. Armor is light, medium, or heavy. Class cards on a shield change its size and how fast it follows the aim. Armor trades amount, regen, move speed, and jump. General move-speed cards can buy some of that back.

An archetype is legendary and only one can be held. It changes how the player plays, and it is not limited to the gun pool or the general pool. Most require the gun plus one shield or one armor. Parachuter requires the assault rifle and the forward dash, and it replaces that dash with a teleport to the cursor.

Borrowed ideas are retuned for this mod. The first work is the rebuild on the guns already in the mod. Cards ship on their color themes until the card list is real. Art is one later batch, from one style reference, then wired in. The stat work does not draw pictures. This paragraph is direction, not a checklist item.

## Order

1. Rebuild the gun from a base profile and the cards already picked.
2. Fill the per-gun ladders, then the sniper and the assault rifle.
3. Add the general pool: movement, dash, jumps, and blocks.
4. Add shield and armor.
5. Add the legendary archetypes.
6. Draw the card art in one batch and wire it onto the cards.

## Weapon development

- [ ] `WD-01` Balance level 1 to level 2 for pistol, shotgun, and SMG
- [ ] `WD-02` Add level 2 upgrades
- [ ] `WD-03` Add level 3 weapons
- [ ] `WD-04` Add level 3 upgrades
- [ ] `WD-05` Add an assault rifle: medium range, burst fire
- [ ] `WD-06` Add a sniper rifle: long range, high damage, slow
- [ ] `WD-07` Rebuild the gun from the current weapon base and every card already picked
- [ ] `WD-08` Per-gun cards across that gun's stat pool, including mixed-stat higher tiers, plus a special card that unlocks the next base gun

## Character development

- [ ] `CD-01` General movement cards that any gun can take
- [ ] `CD-02` Legendary archetypes, including parachuter for the assault rifle and the forward dash
- [ ] `CD-03` Three shield entries: slit, full front, and back plate, plus class cards for size and lag
- [ ] `CD-04` General health, regen, and jump height, plus tiered jump count, block count, and block cooldown
- [ ] `CD-05` Three armor entries: light, medium, and heavy
- [ ] `CD-06` One dash on block, either forward or backward, taken once
- [ ] `CD-07` Card art in one style, batched after the cards exist, then wired onto those cards
