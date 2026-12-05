using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "Inventory/List", order = 1)]
public class ItemData : ScriptableObject
{
	public enum Type
	{
		Flashlight = 0,
		Weapon = 1,
		Ammo = 2,
		Health = 3,
		Puzzle = 4
	}

	public string Name;

	public string Description;

	public Sprite Icon;

	public bool Stackable;

	public Type isType;

	public string SingleAmountPronoun = "a";

	public string PluralAmountPronoun = "some";
}
