using UnityEngine;
using UnityEngine.UI;

public class CardDisplay : MonoBehaviour {
    public CardData data;
    public int id;
    public static int rollingInt = 0;

    public void Initialize(CardData data) {
        this.data = data;
        Image img = GetComponent<Image>();
        img.sprite = data.shopIcon;
        id = rollingInt;
        rollingInt++;
    }
}