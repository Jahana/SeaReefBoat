// The Voracious Resurgence (The Voracious Resurgence Mission 1-1, Log ID 14, Mission ID 0), a line-for-line port of
// scripts/missions/tvr/1_1_The_Voracious_Resurgence.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward The Gloom Phantom's Approach next (TvrMission). Its Lua file's NOTE says this section of the
// mission menu won't appear unless the char has flagged beyond (and maybe completed?) RoV 3-34 The Orb's Radiance
// (!addmission 13 232); nothing here reads it.
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheVoraciousResurgence : TvrMission
    {
        public TheVoraciousResurgence()
            : base("THE_VORACIOUS_RESURGENCE", Mission.Tvr.TheGloomPhantomsApproach)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/1_1_The_Voracious_Resurgence";
    }
}
