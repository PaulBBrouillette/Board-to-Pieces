using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Sacrifice")]
public class Sacrifice : CardData {
    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        Imbue(targetPiece);
    }

    public override void OnImbueEndAction(CardInstance card) {
        Piece thisPiece = card.associatedPiece;
        Tile thisTile = thisPiece.currentTile;
        List<Piece> sameTilePieces = thisTile.GetAllPiecesOnTile();
        List<Tile> adjTiles = new List<Tile> { thisTile.topNeighbor, thisTile.bottomNeighbor, thisTile.leftNeighbor, thisTile.rightNeighbor };

        // Destroy pieces on the same tile
        thisPiece.DestroyPiece();
        foreach (Piece piece in sameTilePieces) {
            if (piece != null) {
                piece.DestroyPiece();
            }
        }

        // Any pieces on adjacent tiles get dealt effectAmount% max health damage
        foreach (Tile tile in adjTiles) {
            if (tile == null) continue;
            List<Piece> pieces = tile.GetAllPiecesOnTile();
            foreach (Piece piece in pieces) {
                if (piece != null) {
                    piece.currentHealth -= piece.data.initMaxHealth * effectAmount;
                    if (piece.currentHealth <= 0) {
                        piece.DestroyPiece();
                    }
                }
            }
        }
    }
}