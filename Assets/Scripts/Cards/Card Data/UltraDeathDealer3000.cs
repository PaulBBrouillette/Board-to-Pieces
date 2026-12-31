using System;
using UnityEngine;

[Serializable]
public class UltraDeathDealer3000 : CardData {
    /**
    public override void Initialize() {
        cardType = CardType.BattleDiceMod;
        cardName = "Ultra Death Dealer 3000";
        rank = Rank.One;
        costMultiplier = 1.6f;
        effectAmount = 1.1f;
        doesTicks = true;
        turnDuration = 3;
        tickType = TickType.Battle;
        description = $"<color={GameColors.GetStringColor(TextColor.Yellow)}>Choose 1 piece</color> and boost its dice rolls by <color={GameColors.GetStringColor(TextColor.Green)}>1.1</color> for <color={GameColors.GetStringColor(TextColor.Yellow)}>3 turns</color>.";
    }
    */

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        Imbue(targetPiece);
    }

    public override void ContributeDieModifiers(CardInstance card, BattleContext ctx, Piece owner) {
        ctx.AddDieEffect(owner, new CardEffectData {
            cardName = cardName,
            multiplier = effectAmount,
            displayColor = Color.green
        });
    }
}