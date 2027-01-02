using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotDeadAndNotForSale : CardData {
    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        throw new System.NotImplementedException();
    }
}
