// Not Just a Pretty Face (The Voracious Resurgence Mission 8-2, Log ID 14, Mission ID 31), a line-for-line port of
// scripts/missions/tvr/8_2_Not_Just_a_Pretty_Face.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Delkfutt the Great next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class NotJustAPrettyFace : TvrMission
    {
        public NotJustAPrettyFace()
            : base("NOT_JUST_A_PRETTY_FACE", Mission.Tvr.DelkfuttTheGreat)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/8_2_Not_Just_a_Pretty_Face";
    }
}
