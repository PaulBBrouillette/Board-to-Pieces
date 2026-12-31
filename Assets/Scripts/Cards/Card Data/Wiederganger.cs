using System;
using UnityEngine;

[Serializable]
public class Wiederganger : CardData {
    /**
    public override void Initialize() {
        cardName = "Wiederganger";
        cardType = CardType.BattleEnd;
        targetType = TargetType.Piece;
        rank = Rank.Three;
        costMultiplier = 3.6f;
        tickType = TickType.Battle;
        doesTicks = false;
        turnDuration = -1;
        description = "Choose 1 piece. The first time its health drops below 1, set it to 1, end the battle, and consume this card.";
    }
    */

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        Imbue(targetPiece);
    }

    public override void OnWouldBeDestroyed(CardInstance card, BattleContext ctx, Piece owner) {
        if (ctx.IsExecuted(owner) || owner.currentHealth >= 1f) return;
        owner.currentHealth = 1f;
        ctx.Spare(owner);
        ctx.EndBattle($"{owner.data.pieceName} revived with Wiederganger!");
        ctx.Announce("Wiederganger!", Color.yellow, owner);
        owner.RemoveImbuedCard(card);
    }
}
