using System.Collections.Generic;
using UnityEngine;

public class Piece : MonoBehaviour {
    public Team team;
    public PieceData data;
    public TileSide currentSide;
    public bool isOnSideA; // corresponds to occupantA vs occupantB
    public float currentHealth;
    public int movesRemaining; // The amount of moves remaining for this piece for this turn
    public Tile currentTile;
    [SerializeReference, SubclassSelector]
    public List<CardInstance> imbuedCards = new List<CardInstance>();

    public void Initialize(PieceData data, Team team) {
        this.data = data;
        movesRemaining = data.moveRange;
        setTeam(team);
    }

    public void TickDownNormalImbuedCards() {
        for (int i = imbuedCards.Count - 1; i >= 0; i--) {
            CardInstance card = imbuedCards[i];
            // Only tick down imbued card if it ticks, duh...
            if (card.data.doesTicks && TickType.Normal == card.data.tickType) {
                card.TickDownNormal();
                if (card.turnDuration <= 0) {
                    if (card.data.doesDurationEndAction) {
                        card.data.OnImbueEndAction(card);
                    }
                    RemoveImbuedCard(card);
                }
            }
        }
    }

    public void TickDownBattleImbuedCards() {
        for (int i = imbuedCards.Count - 1; i >= 0; i--) {
            CardInstance card = imbuedCards[i];
            if (card.data.doesTicks && TickType.Battle == card.data.tickType) {
                card.TickDownBattle();
                if (card.turnDuration <= 0) {
                    if (card.data.doesDurationEndAction) {
                        card.data.OnImbueEndAction(card);
                    }
                    RemoveImbuedCard(card);
                }
            }
        }
    }

    public Team getTeam() {
        return team;
    }

    public void setTeam(Team team) {
        this.team = team;
    }

    public void SetPosition(TileSide side, bool isA) {
        currentSide = side;
        isOnSideA = isA;
    }

    public void ResetMoves() {
        movesRemaining = data.moveRange;
    }

    public void AddImbuedCard(CardInstance card) {
        imbuedCards.Add(card);
    }

    public void RemoveImbuedCard(CardInstance card) {
        Debug.Log("REMOVED CARD " + card.data.cardName);
        imbuedCards.Remove(card);
    }

    // Get move range, plus any extra range from effects
    public int getTotalMoveRange() {
        int totalMoves = movesRemaining;

        foreach (CardInstance card in imbuedCards) {
            if (card.data.cardType == CardType.MoveRangeMod) {
                totalMoves = (int)card.data.DoMovementCalc(this);
            }
        }
        return totalMoves;
    }

    public int[] RollTheDice(IList<int> extraSides = null) {
        int extraCount = extraSides == null ? 0 : extraSides.Count;
        int[] total = new int[data.dice.Count + extraCount];
        Debug.Log($"{data.pieceName} rolls {data.dice.Count} dice + {extraCount} extra");

        for (int i = 0; i < data.dice.Count; i++) {
            total[i] = UnityEngine.Random.Range(1, data.dice[i] + 1);
        }

        for (int i = 0; i < extraCount; i++) {
            int sides = Mathf.Max(1, extraSides[i]);
            total[data.dice.Count + i] = UnityEngine.Random.Range(1, sides + 1);
        }

        return total;
    }

    // Destroy the piece and remove any reference to it
    public void DestroyPiece() {
        GameplayManager.Instance.piecesOnBoard.Remove(this);
        Destroy(this.gameObject);
    }
}