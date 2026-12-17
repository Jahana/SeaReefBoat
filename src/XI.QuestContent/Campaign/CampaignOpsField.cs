// Quest rework C5 CO8 (campaign-ops-field): the one new transition a field op needs -- the battle-win completion.
//
// A field op (CampaignOpKind.FieldBattle) is accepted and reported through the CO6 ops-NPC path (CampaignOpsPort);
// unlike a supply op (Quartermaster hand-in) or an instanced op (Allied Ensign run), its middle step is "win a
// campaign battle of the op's theatre". The live battle host (XI.Zone's LiveBattleHost) calls this at a resolved,
// allied-won battle for each tagged participant to decide whether that char's current op is a field op this battle
// completes; if so it flips the op's [campaign]opStep to supplied and pays the op's EXP there (CampaignOpTable.ExpPaid,
// retail's 371 at the win), so the ops NPC report (CampaignOpsPort) pays only the notes. Pure (no XI.Zone dependency):
// the caller passes a bool for the battle's kind, not XI.Zone's enum.
//
// Theatre match only (C5-capture-20261124 F2): a Defensive field op completes on a won Defensive battle, an Offensive
// field op on a won Offensive battle. The capture shows a defensive op completing in a defensive win; it shows no
// region/nation gate, so none is imposed here -- any allied win of the matching kind, by a tagged participant, counts
// ([A]: whether retail restricts a field op to a specific region's battle). A lost battle completes nothing (the
// caller only invokes this on an allied win); the op stays accepted, a documented carry (the reduced-notes failure
// report is uncaptured).
namespace XI.QuestContent.Campaign
{
    public static class CampaignOpsField
    {
        // whether winning a campaign battle of the given theatre completes this (accepted) op. True iff `op` is a
        // playable FieldBattle op whose group matches the won battle's kind: a Defensive op <-> a defensive battle,
        // an Offensive op <-> an offensive battle. Any other op (a supply/instanced op, a FieldKill/FieldInteract op,
        // a non-playable field row) returns false, so a battle win never touches it.
        public static bool CompletesOnWin(CampaignOp op, bool defensiveBattle)
        {
            if (op == null || !op.Playable || op.Kind != CampaignOpKind.FieldBattle) return false;
            bool opDefensive = op.Group == CampaignOpGroup.Defensive;
            bool opOffensive = op.Group == CampaignOpGroup.Offensive;
            if (!opDefensive && !opOffensive) return false; // a FieldBattle op is Defensive or Offensive; nothing else matches
            return opDefensive == defensiveBattle;
        }
    }
}
