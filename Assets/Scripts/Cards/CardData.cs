using UnityEngine;

public enum TargetType { Piece, Tile, TwoPiece, TwoTile, Player, YesNo } // After selecting a card, this will determine what targets you can choose from
public enum TickType { Normal, Battle } // Differentiates between when ticking down effects, Normal type tick down after every round, Battle tick down after they are used in battle
public enum CardType {
    Instant, // Card is played instantly, like Bear One Another's Burdens
    MoveRangeMod, // On main map, this effects the target's stats such as movement range
    BattleDiceMod, // Multiplies each die by effectAmount. The base CardRoot hook already reports that.
    BattleDiceEval, // Before each roll. Compare the two pieces, change dice, cancel sneak attack, and so on.
    BattleEnd, // A piece would be destroyed, or that destruction was not cancelled.
    BattleStart, // Once, when the battle opens.
    BattleAfterRound, // After both sides have dealt their damage for this exchange.
    MiscImbue, // Misc imbued card used for a purpose not detailed above
}

public abstract class CardData : ScriptableObject {
    [Header("Identity")]
    public string cardName;
    public string id;
    public string code;
    [TextArea] public string description = "Sample text";
    public Sprite shopIcon;

    [Header("Behavior")]
    public TargetType targetType;
    public CardType cardType;
    public TickType tickType;
    public bool doesTicks = true;
    public int baseTurnDuration = -1;
    public float effectAmount;
    public bool doesDurationEndAction; // If the card's duration runs out, it does an action

    [Header("Shop")]
    public Rank rank;
    public float costMultiplier;

    [Header("Misc")]
    protected string yellow = GameColors.GetStringColor(TextColor.Yellow);
    protected string green = GameColors.GetStringColor(TextColor.Green);
    protected string red = GameColors.GetStringColor(TextColor.Red);

    public int GetCost() => Mathf.CeilToInt(GameplayManager.Instance.basePrice * costMultiplier);

    public virtual CardInstance CreateInstance() => new CardInstance(this);

    public abstract void PlayCard(Player owner, Player targetOwner, Piece targetPiece,
    Piece secondPiece, Tile targetTile, Tile secondTile);

    protected CardInstance Imbue(Piece target) {
        CardInstance instance = CreateInstance();
        instance.associatedPiece = target;
        target.AddImbuedCard(instance);
        return instance;
    }

    public virtual string GetDescription() {
        return description;
    }

    public virtual int DoMovementCalc(Piece piece) {
        return 0;
    }

    // When this card's turn duration is done, do something. 
    // Sacrifice, for example, does an action when its duration runs out
    public virtual void OnImbueEndAction(CardInstance card) {

    }

    public virtual void OnBattleStart(CardInstance card, BattleContext ctx, Piece owner) { }
    public virtual void OnBeforeRoll(CardInstance card, BattleContext ctx, Piece owner) { }
    public virtual void OnAfterRound(CardInstance card, BattleContext ctx, Piece owner) { }
    public virtual void OnWouldBeDestroyed(CardInstance card, BattleContext ctx, Piece owner) { }
    public virtual void OnDestructionConfirmed(CardInstance card, BattleContext ctx, Piece owner) { }

    public virtual void ContributeDieModifiers(CardInstance card, BattleContext ctx, Piece owner) {
        if (cardType != CardType.BattleDiceMod || effectAmount == 0f) return;
        ctx.AddDieEffect(owner, new CardEffectData {
            cardName = cardName,
            multiplier = effectAmount,
            displayColor = Color.green
        });
    }
}

public class CardInstance {
    public readonly CardData data;
    public int turnDuration;
    public Piece associatedPiece;
    public Tile associatedTile;
    public Player associatedPlayer;
    public Team associatedTeam;

    public CardInstance(CardData data) {
        this.data = data;
        turnDuration = data.baseTurnDuration;
    }

    public void TickDownNormal() {
        if (data.doesTicks && data.tickType == TickType.Normal) {
            turnDuration--;
        }
    }

    public void TickDownBattle() {
        if (data.doesTicks && data.tickType == TickType.Battle) {
            turnDuration--;
        }
    }
}