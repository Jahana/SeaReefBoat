// Epilogue Quests (The Voracious Resurgence Epilogue, Log ID 14, Mission ID 46), a line-for-line port of
// scripts/missions/tvr/Epilogue.lua (quest rework C3 V4): one section, the mission current, with no handler; the reward
// an empty table, as the Lua's (no next mission: TvrMission's null arm).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class Epilogue : TvrMission
    {
        public Epilogue()
            : base("EPILOGUE", null)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/Epilogue";
    }
}
