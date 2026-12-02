// Remember Me in Your Dreams (A Crystalline Prophecy Mission 8, Log ID 9, Mission ID 7), a line-for-line port of
// scripts/missions/acp/08_Remember_Me_In_Your_Dreams.lua (quest rework C3 A1): one section, the mission current, with
// no handler; the reward Born of Her Nightmares next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class RememberMeInYourDreams : AcpMission
    {
        public RememberMeInYourDreams()
            : base("REMEMBER_ME_IN_YOUR_DREAMS", Mission.Acp.BornOfHerNightmares)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/08_Remember_Me_In_Your_Dreams";
    }
}
