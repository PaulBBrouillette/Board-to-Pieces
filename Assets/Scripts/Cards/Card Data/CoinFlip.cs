using UnityEngine;

[CreateAssetMenu(menuName = "Cards/CoinFlip")]
public class CoinFlip : CardData {
    float min = .25f;
    float max = 2f;
    /**
    public override void Initialize() {
        cardName = "Coin Flip";
        cardType = CardType.BattleDiceEval;
        targetType = TargetType.Piece;
        rank = Rank.One;
        costMultiplier = 1.9f;
        doesTicks = true;
        tickType = TickType.Battle;
        turnDuration = 5;
        description = "Imbue a piece. Each rolled die's damage has an equal chance to be doubled or quartered.";
    }
    */

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        Imbue(targetPiece);
    }

    public override void OnBeforeRoll(CardInstance card, BattleContext ctx, Piece owner) {
        int i = UnityEngine.Random.Range(0, 2);
        if (i == 0) {
            ctx.AddDieEffect(owner, new CardEffectData {
                cardName = cardName,
                multiplier = max,
                displayColor = Color.green
            });
        }
        else {
            ctx.AddDieEffect(owner, new CardEffectData {
                cardName = cardName,
                multiplier = min,
                displayColor = Color.red
            });
        }
    }
}