using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Tactics
{
    /// <summary>
    /// FEATURE 1 — the AI commander reacts to what the enemy is actually doing.
    ///
    ///   * Infantry taking missile fire     -> ArrangementOrderShieldWall
    ///   * Cavalry charge incoming          -> ArrangementOrderSquare
    ///   * Threatened from 3+ bearings      -> ArrangementOrderCircle
    ///   * Own cavalry                      -> routed around the enemy flank/rear (pincer),
    ///                                         preferring enemy archers and avoiding a frontal
    ///                                         charge into a braced shield wall
    ///
    /// SCOPE: field battles get the whole feature set. In sieges only the shield-wall reaction
    /// runs — the native siege tactics script ladder/gate/machine behaviour tightly, and
    /// overriding their movement orders there does more harm than good.
    ///
    /// COST: this runs on the tactic's own occasional beat, further throttled to one pass per
    /// team every <see cref="TwaSettings.FormationPassInterval"/> seconds. A pass is O(own
    /// formations x enemy formations) — single digits x single digits, not per-agent.
    /// </summary>
    internal static class FormationReactionController
    {
        private struct PincerState
        {
            public Vec2 Waypoint;
            public bool Committed;
        }

        private static readonly Dictionary<int, float> NextPassByTeam = new Dictionary<int, float>();
        private static readonly Dictionary<int, PincerState> PincerByFormation = new Dictionary<int, PincerState>();
        private static readonly List<Formation> EnemyFormations = new List<Formation>(16);

        public static void Reset()
        {
            NextPassByTeam.Clear();
            PincerByFormation.Clear();
            EnemyFormations.Clear();
            Holds.Clear();
            _bracedHalts = 0;
            _cavThreats = 0;
            _directedCharges = 0;
            _shockLoosened = 0;
            _skirmishHolds = 0;
        }

        public static void OnTacticTicked(TacticComponent tactic)
        {
            Mission mission = Mission.Current;
            if (mission == null || mission.IsMissionEnding || mission.MissionEnded) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;

            Team team = tactic.Team;
            if (team == null || !team.IsValid) return;

            // One pass per team per interval, no matter how many tactics tick in between.
            float now = mission.CurrentTime;
            float next;
            if (NextPassByTeam.TryGetValue(team.TeamIndex, out next) && now < next) return;
            NextPassByTeam[team.TeamIndex] = now + TwaSettings.FormationPassInterval;

            // Hand back any formation whose hold has run out, BEFORE anything decides what to do
            // this beat. Doing it here means a formation is freed on the very next tick after its
            // hold expires, rather than whenever something else happens to notice.
            ReleaseExpiredHolds(mission, team);

            CollectEnemyFormations(mission, team);
            if (EnemyFormations.Count == 0) return;

            bool fieldBattle = mission.IsFieldBattle;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;

                // IsAIControlled is false for a formation the human player is commanding.
                // Overriding a player's order would be the single most infuriating bug
                // this mod could ship, so it is the very first thing we check.
                if (!f.IsAIControlled) continue;

                FormationQuerySystem q = f.QuerySystem;
                if (q == null) continue;

                if (q.IsCavalryFormation && !q.IsRangedCavalryFormation)
                {
                    // Cavalry manoeuvre is purely feature 1.
                    if (fieldBattle && TwaSettings.EnableFormationIntelligence) UpdateCavalryManoeuvre(f, q);
                }
                // Missile formations belong to FEATURE 6, which spreads them loose and wide and
                // owns where they stand. Both controllers write ArrangementOrder, and a formation
                // that answers yes to both IsRangedFormation and IsInfantryFormation — a mixed
                // block is not forbidden — would have had feature 6 set it Loose once and this
                // controller quietly set it back to a shield wall on every beat afterwards. One
                // owner per formation, decided here, is cheaper than discovering that in a battle.
                else if ((q.IsInfantryFormation || q.IsMeleeFormation) && !q.IsRangedFormation)
                {
                    UpdateInfantryArrangement(f, q, team, fieldBattle);
                }
            }
        }

        // ------------------------------------------------------------------ infantry
        private static void UpdateInfantryArrangement(Formation f, FormationQuerySystem q, Team team, bool fieldBattle)
        {
            float contact = TwaSettings.MeleeContactDistance;
            bool inContact = f.CachedClosestEnemyFormationDistanceSquared <= contact * contact;

            // --- FEATURE 4, formation half: give men room to swing once blades are crossed.
            // Native packs everyone shoulder-to-shoulder, which is what produces the "blob".
            //
            // RUNS IN SIEGES TOO, deliberately. This used to be gated on `fieldBattle`, and a
            // storming party at a breach or the top of a ladder is the single most crushed
            // formation in the entire game — men who physically cannot raise a weapon because
            // four of their own are pressed against them. The reasons to skip a siege were about
            // manoeuvre and terrain; unit spacing is neither.
            if (TwaSettings.EnableSpacingControl)
            {
                int desiredSpacing = inContact
                    ? 2
                    : ArrangementOrder.GetUnitSpacingOf(f.ArrangementOrder.OrderEnum);
                if (f.UnitSpacing != desiredSpacing)
                {
                    f.SetPositioning(null, null, desiredSpacing);
                }
            }

            // FEATURE 21 picks WHICH enemy formation this one goes for. It has its own switch and
            // its own contact rule, so it sits ABOVE feature 1's gate rather than below it.
            //
            // Everything in this method used to sit below a single `if (!EnableFormationIntelligence)
            // return;`, which quietly made features 19, 20 and 21 stop existing whenever feature 1
            // was switched off — the very defect the comment further down was written about after
            // it happened to feature 4. Each branch now tests its own flag.
            UpdateInfantryCharge(f, q, inContact);

            // FEATURE 24 holds skirmishers at throwing distance. After 21 on purpose: 21 decides
            // where this formation is going, and 24 then decides it should stand still and empty
            // its javelins before it goes there.
            UpdateSkirmishHold(f, q, inContact);

            // Once the lines have met, arrangement changes just make men run in circles
            // instead of fighting. Leave the melee to the native charge behaviour.
            if (inContact) return;

            bool hasShields = q.HasShieldUnitRatio >= TwaSettings.ShieldWallMinShieldRatio;
            bool underFire = q.UnderRangedAttackRatio >= TwaSettings.ShieldWallUnderFireRatio || q.IsUnderRangedAttack;

            ArrangementOrder.ArrangementOrderEnum desired;

            if (fieldBattle && IsCavalryThreatened(f, q, team))
            {
                _cavThreats++;
                // Square presents spears on every face; circle is the last resort when the
                // formation is being worked from three or more bearings at once.
                desired = CountThreatBearings(f) >= 3
                    ? ArrangementOrder.ArrangementOrderEnum.Circle
                    : ArrangementOrder.ArrangementOrderEnum.Square;

                // AND IT STOPS WALKING. This was the missing half: the formation was told to
                // form square and then allowed to keep marching into the charge, which is worth
                // very little — a braced line only works braced. Infantry that met cavalry
                // standing, with the butt of the spear in the ground, broke charges; infantry
                // caught mid-stride was ridden down whatever shape it was in.
                //
                // Only worth doing while the horses are still a good way off. Ordering a halt
                // when they are already on top of the formation just freezes men who were about
                // to be hit anyway, and the native charge behaviour handles the impact better.
                //
                // FEATURE 19 has its own switch, checked inside, and runs whether or not feature
                // 1 owns the arrangement: standing still to receive a charge is worth doing even
                // if nothing is going to change the formation's shape.
                HoldAgainstCavalry(f, q);

                if (!TwaSettings.EnableFormationIntelligence) return;
            }
            else if (TwaSettings.EnableFormationIntelligence && underFire && hasShields)
            {
                desired = ArrangementOrder.ArrangementOrderEnum.ShieldWall;
            }
            else if (TwaSettings.EnableWeaponAwareArrangement && IsShockFormation(f, q))
            {
                _shockLoosened++;
                // FEATURE 20 — the arrangement follows what the men are actually carrying.
                //
                // The native commander packs every infantry formation the same way regardless of
                // weapon, and this mod only ever loosened them in response to being SHOT AT.
                // A block of two-handed axes and great polearms shoulder to shoulder is the
                // worst formation in the game: those weapons need a full arc to swing and the
                // men foul each other on every stroke. Historically, troops with weapons that
                // needed room fought in open order and were never asked to lock shields — they
                // had no shields to lock.
                desired = ArrangementOrder.ArrangementOrderEnum.Loose;
            }
            else
            {
                return; // nothing to react to; let the native tactic own the arrangement
            }

            if (f.ArrangementOrder.OrderEnum == desired) return;

            f.SetArrangementOrder(Resolve(desired));

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Formation " + f.Index + " (team " + team.TeamIndex + ") -> " + desired);
            }
        }

        // ------------------------------------------------------------------ feature 20
        // Accumulators for the shock-weapon scan. Static fields plus a cached delegate rather
        // than a closure: a lambda capturing locals allocates on every call, and this runs per
        // infantry formation per beat for a whole battle.
        private static int _shockCount;
        private static int _armedCount;
        private static readonly System.Action<Agent> CountShock = CountShockOf;

        private static void CountShockOf(Agent a)
        {
            if (a == null || !a.IsActive() || !a.IsHuman || a.HasMount) return;

            MissionWeapon w = a.WieldedWeapon;
            if (w.IsEmpty) return;

            var usage = w.CurrentUsageItem;
            if (usage == null || !usage.IsMeleeWeapon) return;

            _armedCount++;

            WeaponClass c = usage.WeaponClass;
            if (c == WeaponClass.TwoHandedAxe || c == WeaponClass.TwoHandedPolearm ||
                c == WeaponClass.TwoHandedMace || c == WeaponClass.TwoHandedSword)
            {
                _shockCount++;
            }
        }

        /// <summary>
        /// Is this formation mostly men swinging weapons that need room?
        ///
        /// Deliberately counts what is IN THEIR HANDS, not what is in their inventory: feature 8
        /// swaps weapons during a battle, so a formation can stop being a shock formation when
        /// the spears come out against cavalry, and should tighten up again when it does.
        /// </summary>
        private static bool IsShockFormation(Formation f, FormationQuerySystem q)
        {
            // CHEAP TEST FIRST. A man cannot hold a shield and a two-handed weapon at once, so a
            // formation that is mostly shields cannot be mostly two-handers — and the engine has
            // already computed that ratio for its own purposes. Without this the full scan below
            // ran for every infantry formation on every beat, to recompute a ratio that barely
            // changes, when a single float comparison rules most of them out.
            if (q != null && q.HasShieldUnitRatio > 1f - TwaSettings.ShockWeaponRatio) return false;

            _shockCount = 0;
            _armedCount = 0;

            f.ApplyActionOnEachUnit(CountShock, null);

            if (_armedCount == 0) return false;
            return (float)_shockCount / _armedCount >= TwaSettings.ShockWeaponRatio;
        }

        // ------------------------------------------------------------------ feature 24
        // Same no-allocation pattern as the shock scan above.
        private static int _throwerCount;
        private static int _armedForThrow;
        private static readonly System.Action<Agent> CountThrowers = CountThrowersOf;

        private static void CountThrowersOf(Agent a)
        {
            if (a == null || !a.IsActive() || !a.IsHuman || a.HasMount) return;

            _armedForThrow++;

            // Every weapon slot, not just the wielded one: a man with javelins on his back who
            // currently has his sword out is still a skirmisher, and telling the formation to
            // hold is what gives him the chance to switch back to them.
            for (EquipmentIndex i = EquipmentIndex.WeaponItemBeginSlot; i < EquipmentIndex.NumAllWeaponSlots; i++)
            {
                MissionWeapon w = a.Equipment[i];
                if (w.IsEmpty) continue;

                var usage = w.CurrentUsageItem;
                if (usage == null) continue;

                WeaponClass c = usage.WeaponClass;
                if (c != WeaponClass.Javelin && c != WeaponClass.ThrowingAxe &&
                    c != WeaponClass.ThrowingKnife && c != WeaponClass.Stone) continue;

                // Out of javelins is not a skirmisher any more, it is infantry that should close.
                if (w.Amount <= 0) continue;

                _throwerCount++;
                break;
            }
        }

        // ------------------------------------------------------------------ holding a formation
        /// <summary>
        /// A formation this controller has deliberately stopped, and what it was doing before.
        ///
        /// THE PREVIOUS ORDER IS THE POINT. Features 19 and 24 both halt a formation by giving it
        /// a Move order to where it already stands. Letting the halt simply expire cleared our
        /// bookkeeping and left that Move order on the formation — and the native tactic does not
        /// reissue its own order every beat, so a formation could stand there for the rest of the
        /// battle waiting for an instruction that never came. That is borrowed engine state not
        /// returned, which this project's own rules forbid, and it would have been invisible: the
        /// counters would show the halts happening exactly as designed.
        /// </summary>
        private struct Hold
        {
            public float Until;
            public MovementOrder Previous;
            public FacingOrder PreviousFacing;
        }

        private static readonly Dictionary<int, Hold> Holds = new Dictionary<int, Hold>();

        /// <summary>Stops a formation where it stands, remembering what it was told to do before.</summary>
        private static void BeginHold(Formation f, float now, float seconds)
        {
            int key = FormationKey(f);

            Hold hold;
            hold.Until = now + seconds;
            hold.Previous = f.GetReadonlyMovementOrderReference();
            hold.PreviousFacing = f.FacingOrder;
            Holds[key] = hold;

            WorldPosition here = f.CachedMedianPosition;
            f.SetMovementOrder(MovementOrder.MovementOrderMove(here));
            f.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
        }

        /// <summary>
        /// Hands back every formation whose hold has run out. Called at the top of each beat, so
        /// a formation is released on the very next tick after its hold expires rather than
        /// whenever something else happens to notice.
        /// </summary>
        private static void ReleaseExpiredHolds(Mission mission, Team team)
        {
            if (Holds.Count == 0) return;

            float now = mission.CurrentTime;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null) continue;

                int key = FormationKey(f);
                Hold hold;
                if (!Holds.TryGetValue(key, out hold)) continue;
                if (now < hold.Until) continue;

                Holds.Remove(key);

                // Only if the formation is still doing what WE told it to. If the native tactic
                // or the player has since given it something else, restoring the old order would
                // be overriding a fresher decision with a stale one.
                if (f.GetReadonlyMovementOrderReference().OrderType != OrderType.Move) continue;

                f.SetMovementOrder(hold.Previous);
                f.SetFacingOrder(hold.PreviousFacing);
            }
        }

        /// <summary>
        /// Hands every held formation back at once. For mission teardown and for the disarm path
        /// — the exit route that was missed the first time this mod borrowed engine state.
        /// </summary>
        public static void ReleaseAllHolds()
        {
            Mission mission = Mission.Current;
            if (mission == null) { Holds.Clear(); return; }

            foreach (Team team in mission.Teams)
            {
                if (team == null || !team.IsValid) continue;

                MBList<Formation> own = team.FormationsIncludingEmpty;
                for (int i = 0; i < own.Count; i++)
                {
                    Formation f = own[i];
                    if (f == null) continue;

                    Hold hold;
                    if (!Holds.TryGetValue(FormationKey(f), out hold)) continue;
                    if (f.GetReadonlyMovementOrderReference().OrderType != OrderType.Move) continue;

                    f.SetMovementOrder(hold.Previous);
                    f.SetFacingOrder(hold.PreviousFacing);
                }
            }

            Holds.Clear();
        }

        private static int _skirmishHolds;

        /// <summary>Read-and-reset for the heartbeat.</summary>
        public static int TakeSkirmishHolds()
        {
            int n = _skirmishHolds;
            _skirmishHolds = 0;
            return n;
        }

        /// <summary>
        /// FEATURE 24 — throw first, then close.
        ///
        /// Skirmishers did not charge with a bundle of javelins on their back. They closed to
        /// throwing distance, emptied what they carried into the enemy line, and only then went
        /// in — or fell back through their own infantry and let it pass through them. Bannerlord
        /// runs them straight into contact, where a javelin is dead weight and the man fights
        /// with whatever sidearm he happens to have.
        ///
        /// This holds the formation at throwing distance while it still has anything to throw.
        /// The moment the javelins run out — or the enemy closes anyway — the hold lapses and the
        /// native tactic has them back.
        /// </summary>
        private static void UpdateSkirmishHold(Formation f, FormationQuerySystem q, bool inContact)
        {
            if (!TwaSettings.EnableSkirmishHold) return;
            if (inContact) return;                          // too late; they are fighting
            if (IsBracedAgainstCavalry(f)) return;          // feature 19 owns this formation

            Mission mission = Mission.Current;
            if (mission == null) return;

            float now = mission.CurrentTime;
            if (HoldsPosition(f)) return;   // already held, by this feature or by 19

            // THE RANGE COMES FROM THE FORMATION, NOT FROM A CONSTANT, and that is the whole
            // difference between this feature working and it freezing men who then do nothing.
            //
            // The first version used a flat 40 m. Feature 7 orders a ranged formation to hold
            // fire once the enemy is beyond a fraction of ITS OWN missile range, and a javelin
            // carries roughly 25 m. So the two would have combined into: halt the skirmishers at
            // 40 m, then forbid them to throw from there. That is trap 3 in CLAUDE.md — two
            // individually correct features producing a dead one — and it is the second time in
            // this project that a fixed distance has caused it.
            //
            // Reading MissileRangeAdjusted keeps the hold inside whatever feature 7 considers
            // shootable, whatever the weapon and whatever the height difference.
            float range = q.MissileRangeAdjusted;
            if (range < 5f) range = q.MaximumMissileRange;
            if (range < 5f) return;                 // no usable reading; do not invent a halt

            range *= TwaSettings.SkirmishRangeFraction;

            float distSq = f.CachedClosestEnemyFormationDistanceSquared;
            if (distSq > range * range) return;

            // And not once they are so close that stopping only invites the charge.
            float min = TwaSettings.SkirmishMinDistance;
            if (distSq < min * min) return;

            _throwerCount = 0;
            _armedForThrow = 0;
            f.ApplyActionOnEachUnit(CountThrowers, null);

            if (_armedForThrow == 0) return;
            if ((float)_throwerCount / _armedForThrow < TwaSettings.SkirmishThrowerRatio) return;

            BeginHold(f, now, TwaSettings.SkirmishHoldSeconds);
            _skirmishHolds++;

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Formation " + f.Index + " holds to throw ("
                             + _throwerCount + "/" + _armedForThrow + " still carrying).");
            }
        }

        private static int _bracedHalts;

        /// <summary>
        /// Times a formation was judged to be under cavalry threat at all — the OPPORTUNITY for
        /// feature 19, as against the halts it actually ordered.
        ///
        /// Without this pair, `bracedHalts = 0` is ambiguous in exactly the way that had feature 7
        /// and feature 12 both declared broken on the night they were written: it reads the same
        /// whether the feature is dead or whether no cavalry ever charged. `cavThreats > 0` with
        /// `bracedHalts = 0` says the trigger fired and the distance window rejected it, which is
        /// a completely different problem from the code never running.
        /// </summary>
        private static int _cavThreats;

        /// <summary>Read-and-reset for the heartbeat.</summary>
        public static int TakeCavThreats()
        {
            int n = _cavThreats;
            _cavThreats = 0;
            return n;
        }

        /// <summary>Read-and-reset for the heartbeat.</summary>
        public static int TakeBracedHalts()
        {
            int n = _bracedHalts;
            _bracedHalts = 0;
            return n;
        }

        /// <summary>
        /// FEATURE 6 asks this before moving a formation. While a line is halted to receive a
        /// charge, its movement belongs to feature 19 alone.
        ///
        /// Without it the two would have fought on the same beat, and feature 6 would have won
        /// every time because the positioning controller runs later in the tick — the halt would
        /// have been issued and then silently overwritten by an order to go and stand on a hill,
        /// with the horses already coming. Same shape as CavalryCycleController.OwnsMovement,
        /// and it exists for the same reason.
        /// </summary>
        /// <summary>
        /// True while ANY feature in this controller is deliberately keeping the formation still
        /// — receiving a charge (19) or emptying its javelins (24).
        ///
        /// One question with one answer, so that everything which issues movement orders asks the
        /// same thing. Two separate checks would mean the next feature to hold a formation gets
        /// remembered in one place and forgotten in the other, which is how these conflicts start.
        /// </summary>
        public static bool HoldsPosition(Formation f)
        {
            if (f == null) return false;

            Mission mission = Mission.Current;
            if (mission == null) return false;

            Hold hold;
            if (!Holds.TryGetValue(FormationKey(f), out hold)) return false;

            return mission.CurrentTime < hold.Until;
        }

        /// <summary>Kept as a name for what feature 19 does; the storage is shared with 24.</summary>
        public static bool IsBracedAgainstCavalry(Formation f)
        {
            return HoldsPosition(f);
        }

        /// <summary>
        /// FEATURE 19 — stand and receive it.
        ///
        /// Orders a threatened infantry formation to stop where it is and face the horses. The
        /// arrangement change beside this one already presented spears; what was missing is that
        /// the men kept walking while they did it, and a spear wall that is advancing is not a
        /// spear wall. Every account of infantry beating cavalry has them STATIONARY: the butt
        /// of the shaft set against the ground so the horse's own momentum does the work. A line
        /// caught mid-stride was ridden down whatever shape it had been ordered into.
        ///
        /// Re-issuing a halt every beat would freeze the formation for the rest of the battle,
        /// so the halt has a life of its own and the formation is released back to its native
        /// tactic when it expires or the horses are gone.
        /// </summary>
        private static void HoldAgainstCavalry(Formation f, FormationQuerySystem q)
        {
            if (!TwaSettings.EnableBraceAgainstCavalry) return;

            Mission mission = Mission.Current;
            if (mission == null) return;

            // Too late to be useful. Men about to be hit are better left to the native charge
            // behaviour than frozen in place a second before impact.
            //
            // Squared distance throughout: the engine caches it that way and the same field is
            // already used for the contact test at the top of this file. Taking a square root to
            // compare against two constants would be paying for arithmetic nobody reads.
            float distSq = f.CachedClosestEnemyFormationDistanceSquared;
            float min = TwaSettings.BraceMinDistance;
            float max = TwaSettings.BraceMaxDistance;
            if (distSq < min * min) return;
            if (distSq > max * max) return;

            float now = mission.CurrentTime;
            if (HoldsPosition(f)) return;   // already held

            BeginHold(f, now, TwaSettings.BraceSeconds);
            _bracedHalts++;

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Formation " + f.Index + " halts to receive cavalry at "
                             + (int)System.Math.Sqrt(distSq) + " m.");
            }
        }

        private static bool IsCavalryThreatened(Formation f, FormationQuerySystem q, Team team)
        {
            if (q.IsUnderCavalryChargeFromFront) return true;

            TeamQuerySystem tq = team.QuerySystem;
            if (tq != null && tq.EnemyCavalryRatio < TwaSettings.CavalryThreatRatio) return false;

            float threat = TwaSettings.CavalryThreatDistance;
            float threatSq = threat * threat;
            Vec2 self = f.CachedAveragePosition;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                FormationQuerySystem eq = ef.QuerySystem;
                if (eq == null || !eq.IsCavalryFormation) continue;
                if (self.DistanceSquared(ef.CachedAveragePosition) <= threatSq) return true;
            }

            return false;
        }

        /// <summary>
        /// How many distinct 90-degree bearings (front / left / right / rear, relative to the
        /// formation's own facing) currently have a live enemy formation in them.
        /// </summary>
        private static int CountThreatBearings(Formation f)
        {
            Vec2 facing = f.Direction;
            if (facing.LengthSquared < 0.0001f) return 1;
            facing = facing.Normalized();

            Vec2 self = f.CachedAveragePosition;
            const float BearingRange = 90f;
            const float BearingRangeSq = BearingRange * BearingRange;

            int mask = 0;
            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                Vec2 delta = ef.CachedAveragePosition - self;
                if (delta.LengthSquared > BearingRangeSq || delta.LengthSquared < 0.0001f) continue;

                Vec2 dir = delta.Normalized();
                float forward = Vec2.DotProduct(dir, facing);
                float lateral = facing.x * dir.y - facing.y * dir.x; // 2D cross product

                int bearing;
                if (forward >= 0.5f) bearing = 0;        // front
                else if (forward <= -0.5f) bearing = 1;  // rear
                else bearing = lateral >= 0f ? 2 : 3;    // left / right

                mask |= 1 << bearing;
            }

            int count = 0;
            for (int b = 0; b < 4; b++) if ((mask & (1 << b)) != 0) count++;
            return count;
        }

        // ------------------------------------------------------------------ cavalry
        /// <summary>
        /// FEATURE 1 (pincer) + the cavalry clause of FEATURE 3.
        ///
        /// Rather than letting the native tactic run the horse straight down the throat of a
        /// braced formation, we pick a target worth killing (archers first), compute a
        /// waypoint off its flank and slightly behind it, and only convert to a charge once
        /// the formation has actually got there.
        /// </summary>
        private static void UpdateCavalryManoeuvre(Formation f, FormationQuerySystem q)
        {
            if (!TwaSettings.EnablePincer) return;

            // FEATURE 12 owns this squadron's movement while it is riding clear or re-forming.
            // Aiming a pincer at a formation that is mid-withdrawal would have two controllers
            // issuing contradictory move orders on the same beat.
            if (CavalryCycleController.OwnsMovement(f)) return;

            Formation target = ChooseCavalryTarget(f);
            if (target == null)
            {
                PincerByFormation.Remove(FormationKey(f));
                return;
            }

            Vec2 selfPos = f.CachedAveragePosition;
            Vec2 enemyPos = target.CachedAveragePosition;

            Vec2 enemyDir = target.QuerySystem != null ? target.QuerySystem.EstimatedDirection : target.Direction;
            if (enemyDir.LengthSquared < 0.0001f) enemyDir = target.Direction;
            if (enemyDir.LengthSquared < 0.0001f) return;
            enemyDir = enemyDir.Normalized();

            // Approach from whichever flank this formation is already nearer to, so that two
            // cavalry formations naturally take opposite wings and the pincer closes.
            Vec2 leftVec = enemyDir.LeftVec();
            bool useLeft = Vec2.DotProduct(selfPos - enemyPos, leftVec) >= 0f;
            Vec2 flankDir = useLeft ? leftVec : enemyDir.RightVec();

            float lateral = TwaSettings.PincerLateralOffset + target.Width * 0.5f;
            Vec2 waypoint = enemyPos + flankDir * lateral - enemyDir * TwaSettings.PincerRearOffset;

            int key = FormationKey(f);
            PincerState state;
            bool hasState = PincerByFormation.TryGetValue(key, out state);

            float commit = TwaSettings.PincerCommitDistance;
            if (selfPos.DistanceSquared(waypoint) <= commit * commit)
            {
                if (!hasState || !state.Committed)
                {
                    f.SetMovementOrder(MovementOrder.MovementOrderChargeToTarget(target));
                    state.Waypoint = waypoint;
                    state.Committed = true;
                    PincerByFormation[key] = state;

                    if (TwaSettings.VerboseLogging)
                    {
                        TwaLog.Debug("Cavalry formation " + f.Index + " committed to charge on formation " + target.Index);
                    }
                }
                return;
            }

            // FEATURE 15: the flanking waypoint is computed from geometry alone, so it happily
            // routes the squadron straight through our own shield wall. Bend it round first.
            waypoint = CavalryRouting.ClearRoute(f, waypoint);

            // Re-issuing an identical move order every pass makes horses stutter. Only send a
            // new one when the flank point has actually drifted.
            if (hasState && !state.Committed && state.Waypoint.DistanceSquared(waypoint) < 25f) return;

            WorldPosition wp = target.CachedMedianPosition;
            wp.SetVec2(waypoint);
            if (!wp.IsValid) return;

            // A detour computed in flat 2D can land on the far side of a ravine.
            WorldPosition here = f.CachedMedianPosition;
            if (!CavalryRouting.IsReachable(f, here, wp)) return;

            f.SetMovementOrder(MovementOrder.MovementOrderMove(wp));
            f.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);

            state.Waypoint = waypoint;
            state.Committed = false;
            PincerByFormation[key] = state;
        }

        /// <summary>
        /// Scores enemy formations for a cavalry charge. Archers are worth the ride; a square
        /// or shield wall is not. A formation already pinned by our own infantry scores higher
        /// because its flank is genuinely exposed.
        /// </summary>
        private static Formation ChooseCavalryTarget(Formation f)
        {
            Vec2 selfPos = f.CachedAveragePosition;
            Formation best = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                FormationQuerySystem eq = ef.QuerySystem;
                if (eq == null) continue;

                float score = 0f;

                if (eq.IsRangedFormation) score += 120f;
                if (eq.IsRangedCavalryFormation) score += 50f;
                if (eq.IsInfantryFormation) score -= 25f;

                ArrangementOrder.ArrangementOrderEnum arr = ef.ArrangementOrder.OrderEnum;
                if (arr == ArrangementOrder.ArrangementOrderEnum.Square ||
                    arr == ArrangementOrder.ArrangementOrderEnum.ShieldWall ||
                    arr == ArrangementOrder.ArrangementOrderEnum.Circle)
                {
                    score -= 70f;
                }

                // Already fighting somebody else -> its flank and rear are open.
                if (eq.LocalEnemyPower > eq.LocalAllyPower * 0.8f) score += 40f;

                score -= selfPos.Distance(ef.CachedAveragePosition) * 0.8f;

                if (score > bestScore)
                {
                    bestScore = score;
                    best = ef;
                }
            }

            return best;
        }

        // ------------------------------------------------------------------ feature 21
        private static int _directedCharges;
        private static int _shockLoosened;

        /// <summary>Read-and-reset for the heartbeat.</summary>
        public static int TakeDirectedCharges()
        {
            int n = _directedCharges;
            _directedCharges = 0;
            return n;
        }

        /// <summary>Read-and-reset for the heartbeat: formations feature 20 wanted in open order.</summary>
        public static int TakeShockLoosened()
        {
            int n = _shockLoosened;
            _shockLoosened = 0;
            return n;
        }

        /// <summary>
        /// FEATURE 21 — the line is aimed, not merely released.
        ///
        /// Native infantry charges whatever happens to be nearest. Only this mod's cavalry ever
        /// CHOSE a target (ChooseCavalryTarget, just above), which left the strange situation of
        /// horsemen picking the enemy archers with care while the whole infantry line walked into
        /// whichever block was closest, however badly that suited it.
        ///
        /// Commanders aimed their line: at the weaker wing, at the formation already engaged, at
        /// the one whose flank was open. That is what this scores for. Deliberately a DIFFERENT
        /// scorer from the cavalry one — horse wants soft targets in the open, foot wants a
        /// fight it can win and win quickly, and a braced spear wall is a disaster for cavalry
        /// but merely hard work for infantry.
        ///
        /// Only fires while the formation is still free to choose. Once the lines have met, a
        /// man cannot walk away from the enemy in front of him and being told to try is how a
        /// line unravels.
        /// </summary>
        private static void UpdateInfantryCharge(Formation f, FormationQuerySystem q, bool inContact)
        {
            if (!TwaSettings.EnableDirectedCharge) return;
            if (inContact) return;

            // Features 19 and 24 own a formation's movement while they are deliberately keeping
            // it still. Sending it off after a chosen target would undo the brace with horses
            // committed, or march the skirmishers away mid-volley.
            if (HoldsPosition(f)) return;

            // A formation too small to matter is better left following the native tactic than
            // sent across the field on its own errand.
            if (f.CountOfUnits < TwaSettings.DirectedChargeMinUnits) return;

            // Only take over once the native commander has actually committed to a charge. While
            // it is still advancing or holding, its plan is likely better than ours and stealing
            // the order would fight the tactic rather than sharpen it.
            //
            // ChargeToTarget IS ALSO ACCEPTED, and leaving it out was a bug. Issuing a directed
            // charge changes the order from Charge to ChargeToTarget, so on the next beat the
            // old guard bailed out — meaning this feature looked at a formation exactly once and
            // never again. When the formation it was sent after was destroyed or routed, nothing
            // here ever noticed, and the men kept charging a target that no longer existed.
            MovementOrder.MovementOrderEnum order = f.GetReadonlyMovementOrderReference().OrderEnum;
            bool freeToChoose = order == MovementOrder.MovementOrderEnum.Charge;

            Formation current = f.TargetFormation;
            bool targetGone = order == MovementOrder.MovementOrderEnum.ChargeToTarget &&
                              (current == null || current.CountOfUnits <= 0);

            if (!freeToChoose && !targetGone) return;

            Formation target = ChooseInfantryTarget(f);
            if (target == null) return;

            // Already going where we would send it.
            if (ReferenceEquals(current, target)) return;

            f.SetMovementOrder(MovementOrder.MovementOrderChargeToTarget(target));
            _directedCharges++;

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Infantry " + f.Index + " directed at formation " + target.Index);
            }
        }

        private static Formation ChooseInfantryTarget(Formation f)
        {
            Vec2 selfPos = f.CachedAveragePosition;
            Formation best = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                if (ef == null || ef.CountOfUnits <= 0) continue;

                FormationQuerySystem eq = ef.QuerySystem;
                if (eq == null) continue;

                float score = 0f;

                // Archers caught by infantry are finished, and they are what is killing the line
                // while it walks. Worth crossing ground for — but not at any price, hence a
                // smaller bonus than the cavalry scorer gives.
                if (eq.IsRangedFormation && !eq.IsRangedCavalryFormation) score += 70f;

                // Chasing horsemen on foot is how infantry spends a battle achieving nothing.
                if (eq.IsCavalryFormation) score -= 90f;

                // A formation already fighting someone else can be taken in the flank.
                if (eq.LocalEnemyPower > eq.LocalAllyPower * 0.8f) score += 45f;

                // Weight of numbers. Falling on a formation that is already losing finishes it;
                // walking into the biggest block on the field just adds to the grind.
                score += (f.CountOfUnits - ef.CountOfUnits) * 0.5f;

                // Distance matters much less than for cavalry — infantry is slow either way, so
                // the choice should be about what is worth reaching, not what is nearest.
                score -= selfPos.Distance(ef.CachedAveragePosition) * 0.35f;

                if (score <= bestScore) continue;

                bestScore = score;
                best = ef;
            }

            return best;
        }

        // ------------------------------------------------------------------ helpers
        private static void CollectEnemyFormations(Mission mission, Team team)
        {
            EnemyFormations.Clear();

            foreach (Team other in mission.Teams)
            {
                if (other == null || !other.IsValid || !team.IsEnemyOf(other)) continue;

                MBList<Formation> formations = other.FormationsIncludingEmpty;
                for (int i = 0; i < formations.Count; i++)
                {
                    Formation ef = formations[i];
                    if (ef != null && ef.CountOfUnits > 0) EnemyFormations.Add(ef);
                }
            }
        }

        /// <summary>Formation.Index is only unique inside a team, so fold the team index in.</summary>
        private static int FormationKey(Formation f)
        {
            int teamIndex = f.Team != null ? f.Team.TeamIndex : 0;
            return (teamIndex << 8) | (f.Index & 0xFF);
        }

        private static ArrangementOrder Resolve(ArrangementOrder.ArrangementOrderEnum e)
        {
            switch (e)
            {
                case ArrangementOrder.ArrangementOrderEnum.Circle:     return ArrangementOrder.ArrangementOrderCircle;
                case ArrangementOrder.ArrangementOrderEnum.Column:     return ArrangementOrder.ArrangementOrderColumn;
                case ArrangementOrder.ArrangementOrderEnum.Loose:      return ArrangementOrder.ArrangementOrderLoose;
                case ArrangementOrder.ArrangementOrderEnum.Scatter:    return ArrangementOrder.ArrangementOrderScatter;
                case ArrangementOrder.ArrangementOrderEnum.ShieldWall: return ArrangementOrder.ArrangementOrderShieldWall;
                case ArrangementOrder.ArrangementOrderEnum.Skein:      return ArrangementOrder.ArrangementOrderSkein;
                case ArrangementOrder.ArrangementOrderEnum.Square:     return ArrangementOrder.ArrangementOrderSquare;
                default:                                               return ArrangementOrder.ArrangementOrderLine;
            }
        }
    }
}
