using UnityEngine;

public class Testfresher : CardData {
    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece,
        Piece secondPiece, Tile targetTile, Tile secondTile) {
        Heal(targetPiece);
        Heal(secondPiece);
    }

    void Heal(Piece piece) {
        if (piece == null) return;
        piece.currentHealth += Mathf.CeilToInt(piece.data.initMaxHealth * effectAmount);
    }

    public override string GetDescription() {
        return $"<color={yellow}>Choose 2 pieces</color> and restore <color={green}>{effectAmount:P0} of their max health</color>. Can cause current health to become larger than max health.";
    }
}